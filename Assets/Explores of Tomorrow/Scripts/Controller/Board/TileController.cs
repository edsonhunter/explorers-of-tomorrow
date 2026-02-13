using System;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Explores_of_Tomorrow.Controller.MapCreation;
using Explores_of_Tomorrow.Domain;
using Explores_of_Tomorrow.Domain.Interfaces;

namespace Explores_of_Tomorrow.Controller.Board
{
    public class TileController : BaseTileController
    {
        [SerializeField]
        private GameObject _bone = null;
        public GameObject Bone => _bone;

        [SerializeField]
        private Sprite _tileUsed = null;
        public Sprite TileUsed => _tileUsed;
        
        public ArtifactController ArtifactController { get; set; }

        public void Init(int i, int j, TileType t, bool editMode = true)
        {
            Tile = new Tile(new Vector2(i, j), t);
            GridPosition = Tile.GridPosition;
            EditMode = editMode;
            RefreshTile();
        }

        public void GenerateNeighbors(List<TileController> map)
        {
            //up
            if (Tile.GridPosition.y > 0)
            {
                Vector2 n = new Vector2(Tile.GridPosition.x, Tile.GridPosition.y - 1);
                Debug.Log($"Up: {n}");
                Tile.AddNeighbor(map.First(t => t.GridPosition.x == (int) Mathf.Round(n.x) && t.GridPosition.y == (int) Mathf.Round(n.y)).Tile);
            }

            //down
            if (Tile.GridPosition.y <= map.Last().GridPosition.y - 1)
            {
                Vector2 n = new Vector2(Tile.GridPosition.x, Tile.GridPosition.y + 1);
                Debug.Log($"Down: {n}");
                Tile.AddNeighbor(map.First(t => t.GridPosition.x == (int) Mathf.Round(n.x) && t.GridPosition.y == (int) Mathf.Round(n.y)).Tile);
            }

            //left
            if (Tile.GridPosition.x > 0)
            {
                Vector2 n = new Vector2(Tile.GridPosition.x - 1, Tile.GridPosition.y);
                Debug.Log($"Left: {n}");
                Tile.AddNeighbor(map.First(t => t.GridPosition.x == (int) Mathf.Round(n.x) && t.GridPosition.y == (int) Mathf.Round(n.y)).Tile);
            }

            //right
            if (Tile.GridPosition.x < map.Last().GridPosition.x - 1)
            {
                Vector2 n = new Vector2(Tile.GridPosition.x + 1, Tile.GridPosition.y);
                Debug.Log($"Right: {n}");
                Tile.AddNeighbor(map.First(t => t.GridPosition.x == (int) Mathf.Round(n.x) && t.GridPosition.y == (int) Mathf.Round(n.y)).Tile);
            }
        }

        public void AddArtifact(ArtifactController artifact)
        {
            ArtifactController = artifact;
            Tile.AddArtifact(artifact.Artifact);
        }

        public void Interact(Action<ArtifactType> action)
        {
            Sequence seq = DOTween.Sequence();
            switch (Tile.Artifact.Type)
            {
                case ArtifactType.Bone:
                    Bone.transform.localScale = Vector3.zero;
                    Bone.SetActive(true);
                    seq.Append(Bone.transform.DOScale(1, 0.5f));
                    break;
                case ArtifactType.Relic:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
            seq.AppendCallback(() => { SetSprite(TileUsed);});
            seq.AppendCallback(() => { action(Tile.Artifact.Type);});
            seq.Append(Bone.transform.DOScale(0, 0.5f));
        }
    }
}