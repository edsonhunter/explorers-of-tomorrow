using System.Collections.Generic;
using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Domain.Board
{
    /// <summary>
    /// Read-only view of a rectangular excavation grid.
    /// </summary>
    public interface IReadOnlyBoardGrid
    {
        int Width { get; }
        int Height { get; }
        bool IsInBounds(GridCoord coord);
        bool CanMoveTo(GridCoord coord);
        IReadOnlyTile GetTile(GridCoord coord);
        bool TryGetTile(GridCoord coord, out IReadOnlyTile tile);
        IReadOnlyList<IReadOnlyTile> GetNeighbors(GridCoord coord);
        IEnumerable<IReadOnlyTile> AllTiles { get; }
        int TotalBuriedArtifacts { get; }
        int RemainingBuriedArtifacts { get; }
    }
}

