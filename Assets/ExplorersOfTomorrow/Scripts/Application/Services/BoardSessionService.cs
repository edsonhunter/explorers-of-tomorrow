using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Application.Rewards;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Domain.Player;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Orchestrates an active gameplay excavation session: map population, spawn selection, movement, and digging.
    /// </summary>
    public sealed class BoardSessionService
    {
        private readonly IArtifactCatalog _catalog;
        private readonly ArtifactRewardDispatcher _rewardDispatcher;
        private readonly PlayerProfileService _profileService;
        private readonly IRandomProvider _random;

        public string CurrentMapId { get; private set; } = string.Empty;
        public BoardGrid Grid { get; private set; }
        public PlayerState Player { get; private set; }
        public bool HasActiveSession => Grid != null && Player != null;
        public int TotalArtifacts => Grid != null ? Grid.TotalBuriedArtifacts : 0;
        public int FoundArtifacts => Grid != null ? Grid.TotalBuriedArtifacts - Grid.RemainingBuriedArtifacts : 0;
        public bool IsMapCompleted => HasActiveSession && TotalArtifacts > 0 && Grid.RemainingBuriedArtifacts == 0;

        public BoardSessionService(
            IArtifactCatalog catalog,
            ArtifactRewardDispatcher rewardDispatcher,
            PlayerProfileService profileService,
            IRandomProvider random)
        {
            _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            _rewardDispatcher = rewardDispatcher ?? throw new ArgumentNullException(nameof(rewardDispatcher));
            _profileService = profileService ?? throw new ArgumentNullException(nameof(profileService));
            _random = random ?? throw new ArgumentNullException(nameof(random));
        }

        public bool StartSession(MapDataDto mapData)
        {
            if (mapData == null || mapData.Width <= 0 || mapData.Height <= 0)
            {
                return false;
            }

            BoardGrid grid = MapMapper.ToBoardGrid(mapData, _catalog);
            PopulateUnassignedPrizes(grid);

            if (!TryResolveSpawn(grid, mapData, out GridCoord spawnCoord))
            {
                return false;
            }

            Grid = grid;
            Player = _profileService.Player;
            Player.SetSpawn(spawnCoord);
            CurrentMapId = mapData.MapId ?? string.Empty;
            return true;
        }

        public MoveOutcome TryMove(GridDirection direction)
        {
            if (!HasActiveSession || Player.IsBusy)
            {
                return MoveOutcome.Blocked(HasActiveSession ? Player.Position : GridCoord.Zero, direction);
            }

            GridCoord target = Player.Position.Step(direction);
            if (!Grid.CanMoveTo(target))
            {
                return MoveOutcome.Blocked(Player.Position, direction);
            }

            Player.TryBeginMove(target, direction);
            return new MoveOutcome(true, target, direction);
        }

        public ExcavationOutcome TryDigCurrentTile()
        {
            if (!HasActiveSession || Player.IsBusy)
            {
                return ExcavationOutcome.NotStarted(HasActiveSession ? Player.Position : GridCoord.Zero);
            }

            GridCoord currentPos = Player.Position;
            if (!Grid.TryGetTile(currentPos, out Tile tile) || !tile.CanDig)
            {
                return ExcavationOutcome.NotStarted(currentPos);
            }

            if (!Player.TryBeginDig())
            {
                return ExcavationOutcome.NotStarted(currentPos);
            }

            DigResult digResult = tile.Dig(Player.Upgrades.DigPower);
            RewardOutcome reward = null;
            if (digResult.FoundArtifact)
            {
                reward = _rewardDispatcher.Dispatch(digResult.UnearthedArtifact, Player);
                if (IsMapCompleted && !string.IsNullOrWhiteSpace(CurrentMapId))
                {
                    _profileService.MarkMapCompleted(CurrentMapId);
                }

                _profileService.Save();
            }

            return new ExcavationOutcome(true, currentPos, digResult, reward, IsMapCompleted);
        }

        public void CompletePlayerAction()
        {
            if (HasActiveSession)
            {
                Player.CompleteAction();
            }
        }

        public ProximityReading GetProximityReading()
        {
            if (!HasActiveSession)
            {
                return ProximityReading.NoSignal();
            }

            return ProximityReading.Evaluate(Grid, Player.Position, Player.Upgrades.SonarRange);
        }

        public float GetPlayerMoveDurationMultiplier()
        {
            return HasActiveSession ? Player.Upgrades.MoveDurationMultiplier : 1f;
        }

        private void PopulateUnassignedPrizes(BoardGrid grid)
        {
            IReadOnlyList<ArtifactDefinition> allArtifacts = _catalog.GetAll();
            if (allArtifacts == null || allArtifacts.Count == 0)
            {
                return;
            }

            var pool = new List<ArtifactDefinition>(allArtifacts.Count);
            foreach (Tile tile in grid.GetMutableTiles())
            {
                if (tile.Type != TileType.Prize || tile.HasBuriedArtifact)
                {
                    continue;
                }

                if (pool.Count == 0)
                {
                    RefillShuffledPool(pool, allArtifacts);
                }

                int lastIndex = pool.Count - 1;
                ArtifactDefinition chosen = pool[lastIndex];
                pool.RemoveAt(lastIndex);
                tile.BuryArtifact(chosen);
            }
        }

        private void RefillShuffledPool(List<ArtifactDefinition> pool, IReadOnlyList<ArtifactDefinition> source)
        {
            pool.Clear();
            for (int i = 0; i < source.Count; i++)
            {
                if (source[i] != null)
                {
                    pool.Add(source[i]);
                }
            }

            for (int i = pool.Count - 1; i > 0; i--)
            {
                int swapIndex = _random.NextInt(0, i + 1);
                ArtifactDefinition temp = pool[i];
                pool[i] = pool[swapIndex];
                pool[swapIndex] = temp;
            }
        }

        private bool TryResolveSpawn(BoardGrid grid, MapDataDto mapData, out GridCoord spawnCoord)
        {
            if (mapData.HasExplicitSpawn)
            {
                var explicitCoord = new GridCoord(mapData.SpawnX, mapData.SpawnY);
                if (grid.CanMoveTo(explicitCoord))
                {
                    spawnCoord = explicitCoord;
                    return true;
                }
            }

            var preferredTiles = new List<GridCoord>();
            foreach (Tile tile in grid.GetMutableTiles())
            {
                if (tile.IsPassable && (tile.Type == TileType.Dig || tile.Type == TileType.Prize))
                {
                    preferredTiles.Add(tile.Position);
                }
            }

            if (preferredTiles.Count > 0)
            {
                int index = preferredTiles.Count == 1 ? 0 : _random.NextInt(0, preferredTiles.Count);
                spawnCoord = preferredTiles[index];
                return true;
            }

            return grid.TryFindDefaultSpawn(out spawnCoord);
        }
    }
}

