using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Domain.Board
{
    /// <summary>
    /// O(1)-indexed rectangular excavation board supporting movement checks and BFS validation.
    /// </summary>
    public sealed class BoardGrid : IReadOnlyBoardGrid
    {
        private static readonly GridDirection[] CardinalDirections =
        {
            GridDirection.Up,
            GridDirection.Down,
            GridDirection.Left,
            GridDirection.Right
        };

        private readonly Tile[,] _tiles;

        public int Width { get; }
        public int Height { get; }

        public BoardGrid(int width, int height, TileType defaultType = TileType.Normal)
        {
            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width), width, "Board width must be positive.");
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height), height, "Board height must be positive.");
            }

            Width = width;
            Height = height;
            _tiles = new Tile[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    _tiles[x, y] = new Tile(new GridCoord(x, y), defaultType);
                }
            }
        }

        public bool IsInBounds(GridCoord coord)
        {
            return coord.X >= 0 && coord.X < Width && coord.Y >= 0 && coord.Y < Height;
        }

        public Tile GetTile(GridCoord coord)
        {
            if (!IsInBounds(coord))
            {
                throw new ArgumentOutOfRangeException(nameof(coord), coord, $"Coordinate {coord} is outside board bounds ({Width}x{Height}).");
            }

            return _tiles[coord.X, coord.Y];
        }

        public bool TryGetTile(GridCoord coord, out Tile tile)
        {
            if (!IsInBounds(coord))
            {
                tile = null;
                return false;
            }

            tile = _tiles[coord.X, coord.Y];
            return true;
        }

        IReadOnlyTile IReadOnlyBoardGrid.GetTile(GridCoord coord)
        {
            return GetTile(coord);
        }

        bool IReadOnlyBoardGrid.TryGetTile(GridCoord coord, out IReadOnlyTile tile)
        {
            if (TryGetTile(coord, out Tile mutableTile))
            {
                tile = mutableTile;
                return true;
            }

            tile = null;
            return false;
        }

        public bool CanMoveTo(GridCoord coord)
        {
            return TryGetTile(coord, out Tile tile) && tile.IsPassable;
        }

        public IReadOnlyList<IReadOnlyTile> GetNeighbors(GridCoord coord)
        {
            var neighbors = new List<IReadOnlyTile>(4);
            for (int i = 0; i < CardinalDirections.Length; i++)
            {
                GridCoord next = coord.Step(CardinalDirections[i]);
                if (TryGetTile(next, out Tile neighbor))
                {
                    neighbors.Add(neighbor);
                }
            }

            return neighbors;
        }

        public IEnumerable<IReadOnlyTile> AllTiles
        {
            get
            {
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 0; y < Height; y++)
                    {
                        yield return _tiles[x, y];
                    }
                }
            }
        }

        public IEnumerable<Tile> GetMutableTiles()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    yield return _tiles[x, y];
                }
            }
        }

        public int TotalBuriedArtifacts
        {
            get
            {
                int count = 0;
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 0; y < Height; y++)
                    {
                        Tile tile = _tiles[x, y];
                        if (tile.HasBuriedArtifact || tile.HasUnearthedArtifact)
                        {
                            count++;
                        }
                    }
                }

                return count;
            }
        }

        public int RemainingBuriedArtifacts
        {
            get
            {
                int count = 0;
                for (int x = 0; x < Width; x++)
                {
                    for (int y = 0; y < Height; y++)
                    {
                        if (_tiles[x, y].HasBuriedArtifact)
                        {
                            count++;
                        }
                    }
                }

                return count;
            }
        }

        public bool TryFindDefaultSpawn(out GridCoord spawnCoord)
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Tile tile = _tiles[x, y];
                    if (tile.IsPassable && (tile.Type == TileType.Dig || tile.Type == TileType.Prize))
                    {
                        spawnCoord = tile.Position;
                        return true;
                    }
                }
            }

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Tile tile = _tiles[x, y];
                    if (tile.IsPassable)
                    {
                        spawnCoord = tile.Position;
                        return true;
                    }
                }
            }

            spawnCoord = default(GridCoord);
            return false;
        }

        public MapValidationResult Validate(GridCoord? explicitSpawn = null)
        {
            var issues = new List<MapValidationIssue>();

            bool hasValidSpawn = false;
            GridCoord spawn = default(GridCoord);

            if (explicitSpawn.HasValue)
            {
                if (CanMoveTo(explicitSpawn.Value))
                {
                    spawn = explicitSpawn.Value;
                    hasValidSpawn = true;
                }
                else
                {
                    issues.Add(new MapValidationIssue(
                        MapValidationIssueType.InvalidSpawnPoint,
                        explicitSpawn.Value,
                        $"Spawn position {explicitSpawn.Value} is out of bounds or impassable."));
                }
            }
            else if (TryFindDefaultSpawn(out GridCoord defaultSpawn))
            {
                spawn = defaultSpawn;
                hasValidSpawn = true;
            }
            else
            {
                issues.Add(new MapValidationIssue(
                    MapValidationIssueType.NoWalkableTiles,
                    null,
                    "Map contains no walkable tiles for spawning the player."));
            }

            var targetTiles = new List<Tile>();
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    Tile tile = _tiles[x, y];
                    if (tile.Type == TileType.Prize || tile.HasBuriedArtifact)
                    {
                        targetTiles.Add(tile);
                    }
                }
            }

            if (targetTiles.Count == 0)
            {
                issues.Add(new MapValidationIssue(
                    MapValidationIssueType.NoPrizeOrArtifactTiles,
                    null,
                    "Map must contain at least one prize or buried artifact tile."));
            }

            if (hasValidSpawn && targetTiles.Count > 0)
            {
                HashSet<GridCoord> reachable = CollectReachableCoords(spawn);
                for (int i = 0; i < targetTiles.Count; i++)
                {
                    GridCoord targetCoord = targetTiles[i].Position;
                    if (!reachable.Contains(targetCoord))
                    {
                        issues.Add(new MapValidationIssue(
                            MapValidationIssueType.UnreachablePrizeTile,
                            targetCoord,
                            $"Prize or artifact tile at {targetCoord} is unreachable from spawn {spawn}."));
                    }
                }
            }

            return new MapValidationResult(issues);
        }

        private HashSet<GridCoord> CollectReachableCoords(GridCoord origin)
        {
            var visited = new HashSet<GridCoord>();
            var queue = new Queue<GridCoord>();

            visited.Add(origin);
            queue.Enqueue(origin);

            while (queue.Count > 0)
            {
                GridCoord current = queue.Dequeue();
                for (int i = 0; i < CardinalDirections.Length; i++)
                {
                    GridCoord next = current.Step(CardinalDirections[i]);
                    if (!visited.Contains(next) && CanMoveTo(next))
                    {
                        visited.Add(next);
                        queue.Enqueue(next);
                    }
                }
            }

            return visited;
        }
    }
}

