using System;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ExplorersOfTomorrow.Presentation.MapEditor
{
    /// <summary>
    /// Interactive tile cell view in the map editor scene, isolated from gameplay tiles and blocked behind UI.
    /// </summary>
    public class MapEditorTileView : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer _tileSprite = null;

        private Action<GridCoord> _onPaintRequested;

        public GridCoord Coord { get; private set; }

        public void Init(IReadOnlyTile tile, bool isExplicitSpawn, Action<GridCoord> onPaintRequested)
        {
            if (tile == null)
            {
                throw new ArgumentNullException(nameof(tile));
            }

            Coord = tile.Position;
            _onPaintRequested = onPaintRequested;
            Refresh(tile, isExplicitSpawn);
        }

        public void Refresh(IReadOnlyTile tile, bool isExplicitSpawn)
        {
            if (_tileSprite == null || tile == null)
            {
                return;
            }

            _tileSprite.enabled = true;

            Color color;
            if (isExplicitSpawn)
            {
                color = Color.cyan;
            }
            else
            {
                switch (tile.Type)
                {
                    case TileType.None:
                    case TileType.Normal:
                        color = Color.white;
                        break;
                    case TileType.Wall:
                        color = Color.red;
                        break;
                    case TileType.Dig:
                        color = Color.green;
                        break;
                    case TileType.Prize:
                        color = tile.HasBuriedArtifact ? new Color(1f, 0.65f, 0f) : Color.yellow;
                        break;
                    default:
                        color = Color.white;
                        break;
                }
            }

            color.a = 0.55f;
            _tileSprite.color = color;
        }

        private void OnMouseDown()
        {
            if (IsPointerOverUi())
            {
                return;
            }

            _onPaintRequested?.Invoke(Coord);
        }

        private void OnMouseEnter()
        {
            if (!UnityEngine.Input.GetMouseButton(0) || IsPointerOverUi())
            {
                return;
            }

            _onPaintRequested?.Invoke(Coord);
        }

        private static bool IsPointerOverUi()
        {
            if (EventSystem.current == null)
            {
                return false;
            }

            if (EventSystem.current.IsPointerOverGameObject())
            {
                return true;
            }

            return UnityEngine.Input.touchCount > 0 &&
                   EventSystem.current.IsPointerOverGameObject(UnityEngine.Input.GetTouch(0).fingerId);
        }
    }
}
