using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Domain.Board
{
    /// <summary>
    /// Read-only view of a single excavation board tile.
    /// </summary>
    public interface IReadOnlyTile
    {
        GridCoord Position { get; }
        TileType Type { get; }
        bool IsPassable { get; }
        bool CanDig { get; }
        bool IsDug { get; }
        int RemainingDigLayers { get; }
        bool HasBuriedArtifact { get; }
        ArtifactDefinition BuriedArtifact { get; }
    }
}

