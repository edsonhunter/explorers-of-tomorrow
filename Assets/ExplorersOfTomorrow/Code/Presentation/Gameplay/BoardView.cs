using System.Collections.Generic;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Presentation.Common;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Gameplay
{
    /// <summary>
    /// Instantiates and indexes <see cref="GameplayTileView"/> instances for an active board.
    /// </summary>
    public sealed class BoardView
    {
        private readonly Dictionary<GridCoord, GameplayTileView> _tileViews =
            new Dictionary<GridCoord, GameplayTileView>();

        public int Width { get; private set; }
        public int Height { get; private set; }

        public void Build(IReadOnlyBoardGrid grid, GameplayTileView tilePrefab, Transform container)
        {
            _tileViews.Clear();
            Width = grid.Width;
            Height = grid.Height;

            if (container != null)
            {
                for (int i = container.childCount - 1; i >= 0; i--)
                {
                    Object.Destroy(container.GetChild(i).gameObject);
                }
            }

            if (tilePrefab == null)
            {
                return;
            }

            foreach (IReadOnlyTile tile in grid.AllTiles)
            {
                Vector3 worldPos = GridCoordConverter.GridToWorld(tile.Position, Width, Height);
                GameplayTileView view = Object.Instantiate(tilePrefab, worldPos, Quaternion.identity, container);
                view.Init(tile);
                _tileViews[tile.Position] = view;
            }
        }

        public bool TryGetTileView(GridCoord coord, out GameplayTileView view)
        {
            return _tileViews.TryGetValue(coord, out view);
        }

        public Vector3 GetWorldPosition(GridCoord coord)
        {
            return GridCoordConverter.GridToWorld(coord, Width, Height);
        }
    }
}

