using System;
using Explores_of_Tomorrow.Domain;
using Explores_of_Tomorrow.Domain.Interfaces;
using Explores_of_Tomorrow.Service.MapCreation;
using UnityEngine;

namespace Explores_of_Tomorrow.Controller.MapCreation
{
    public class BaseTileController : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer _tileSprite = null;
        private SpriteRenderer TileSprite => _tileSprite;

        private MapCreator MapCreator { get; set; }
        private Sprite Sprite { get; set; }
        protected bool EditMode = true;

        public ITile Tile { get; set; }
        

        [Header("Debug")]
        public Vector2 GridPosition = Vector2.zero;

        public void Init(int i, int j, TileType t, MapCreator mapCreator, bool editMode = true)
        {
            MapCreator = mapCreator;
            Tile = new Tile(new Vector2(i, j), t);
            GridPosition = Tile.GridPosition;
            EditMode = editMode;
            RefreshTile();
        }

        protected void RefreshTile()
        {
            TileSprite.enabled = EditMode;
            if(!EditMode)
                return;
                
            Color c;
            switch (Tile.Type)
            {
                case TileType.None:
                case TileType.Normal:
                    c = Color.white;
                    break;
                case TileType.Wall:
                    c = Color.red;
                    break;
                case TileType.Dig:
                    c = Color.green;
                    break;
                case TileType.Prize:
                    c = Color.yellow;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            c.a = 0.5f;
            TileSprite.color = c;
        }

        protected void SetSprite(Sprite sprite)
        {
            _tileSprite.sprite = sprite;
            TileSprite.enabled = true;
        }

        private void OnMouseEnter()
        {
            if(!EditMode)
                return;
            if (Input.GetMouseButton(0))
            {
                Tile.SetType(MapCreator.palletSelection);
                RefreshTile();
            }
        }

        private void OnMouseDown()
        {
            if(!EditMode)
                return;
            Tile.SetType(MapCreator.palletSelection);
            RefreshTile();
        }
    }
}