using System;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Domain.Board
{
    /// <summary>
    /// Mutable domain entity representing one cell of an excavation board.
    /// </summary>
    public sealed class Tile : IReadOnlyTile
    {
        private BuriedArtifact _buriedArtifact;

        public GridCoord Position { get; }
        public TileType Type { get; private set; }
        public bool IsPassable { get; private set; }
        public bool IsDug { get; private set; }
        public int RemainingDigLayers { get; private set; }

        public bool IsDiggableType => Type == TileType.Dig || Type == TileType.Prize;
        public bool CanDig => IsDiggableType && !IsDug && RemainingDigLayers > 0;
        public bool HasBuriedArtifact => _buriedArtifact != null && !_buriedArtifact.IsUnearthed;
        public bool HasUnearthedArtifact => _buriedArtifact != null && _buriedArtifact.IsUnearthed;
        public ArtifactDefinition BuriedArtifact => HasBuriedArtifact ? _buriedArtifact.Definition : null;

        public Tile(GridCoord position, TileType type = TileType.Normal, int digLayers = 1)
        {
            Position = position;
            SetType(type, digLayers);
        }

        public void SetType(TileType type, int digLayers = 1)
        {
            switch (type)
            {
                case TileType.None:
                case TileType.Wall:
                    Type = type;
                    IsPassable = false;
                    IsDug = false;
                    RemainingDigLayers = 0;
                    _buriedArtifact = null;
                    break;
                case TileType.Normal:
                    Type = type;
                    IsPassable = true;
                    IsDug = false;
                    RemainingDigLayers = 0;
                    _buriedArtifact = null;
                    break;
                case TileType.Dig:
                case TileType.Prize:
                    if (digLayers < 1)
                    {
                        throw new ArgumentOutOfRangeException(nameof(digLayers), digLayers, "Diggable tiles must have at least 1 layer.");
                    }

                    Type = type;
                    IsPassable = true;
                    IsDug = false;
                    RemainingDigLayers = digLayers;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported tile type.");
            }
        }

        public void BuryArtifact(ArtifactDefinition artifact)
        {
            if (artifact == null)
            {
                throw new ArgumentNullException(nameof(artifact));
            }

            if (!IsDiggableType)
            {
                throw new InvalidOperationException($"Cannot bury artifact on non-diggable tile type '{Type}' at {Position}.");
            }

            if (IsDug)
            {
                throw new InvalidOperationException($"Cannot bury artifact on already-dug tile at {Position}.");
            }

            if (HasBuriedArtifact)
            {
                throw new InvalidOperationException($"Tile at {Position} already contains a buried artifact.");
            }

            _buriedArtifact = new BuriedArtifact(artifact);
        }

        public void ClearArtifact()
        {
            _buriedArtifact = null;
        }

        public DigResult Dig(int digPower = 1)
        {
            if (digPower < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(digPower), digPower, "Dig power must be at least 1.");
            }

            if (!CanDig)
            {
                return DigResult.NotDiggable();
            }

            RemainingDigLayers = Math.Max(0, RemainingDigLayers - digPower);
            if (RemainingDigLayers > 0)
            {
                return DigResult.LayerDug(RemainingDigLayers);
            }

            IsDug = true;
            if (HasBuriedArtifact)
            {
                _buriedArtifact.MarkUnearthed();
                return DigResult.ArtifactFound(_buriedArtifact.Definition);
            }

            return DigResult.EmptyDug();
        }
    }
}

