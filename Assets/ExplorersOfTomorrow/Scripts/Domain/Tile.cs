using System;
using System.Collections.Generic;
using Explores_of_Tomorrow.Domain.Interfaces;
using UnityEngine;

namespace Explores_of_Tomorrow.Domain
{
    public class Tile : ITile
    {
        public TileType Type { get; private set; }
        public Vector2 GridPosition { get; private set; }
        public List<ITile> Neighbors { get; private set; }
        public IArtifact Artifact { get; private set; }
        public bool Impassible { get; private set; }
        public bool CanDig { get; private set; }
        public bool HasArtifact { get; private set; }

        private Tile()
        {
            Type = TileType.None;
            GridPosition = Vector2.zero;
            Neighbors = new List<ITile>();
            Artifact = null;
            Impassible = true;
            CanDig = false;
            HasArtifact = false;
        }

        public Tile(Vector2 gridPosition, TileType type) : this()
        {
            GridPosition = gridPosition;
            SetType(type);
        }

        public void AddNeighbor(ITile neighbor)
        {
            Neighbors.Add(neighbor);
        }
        
        public void SetType(TileType t)
        {
            Type = t;
            switch (t)
            {
                case TileType.Normal:
                    Impassible = false;
                    break;
                case TileType.Dig:
                    Impassible = false;
                    CanDig = true;
                    break;
                case TileType.Wall:
                    Impassible = true;
                    break;
                case TileType.Prize:
                    Impassible = false;
                    CanDig = true;
                    break;
                default:
                    Impassible = false;
                    break;
            }
        }

        public void AddArtifact(IArtifact artifact)
        {
            if (HasArtifact)
            {
                throw new InvalidOperationException();
            }

            Artifact = artifact;
            HasArtifact = true;
        }

        public void Dig()
        {
            if (!HasArtifact)
            {
                return;
            }

            HasArtifact = false;
        }
    }
}