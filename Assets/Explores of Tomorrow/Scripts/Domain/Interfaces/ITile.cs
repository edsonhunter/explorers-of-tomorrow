using System.Collections.Generic;
using UnityEngine;

namespace Explores_of_Tomorrow.Domain.Interfaces
{
    public interface ITile : IBaseTile
    {
        TileType Type { get; }
        Vector2 GridPosition { get; }
        List<ITile> Neighbors { get; }
        IArtifact Artifact { get; }
        bool Impassible { get; }
        bool CanDig { get; }
        bool HasArtifact { get; }

        void AddNeighbor(ITile neighbor);
        void SetType(TileType type);
        void AddArtifact(IArtifact artifact);
        void Dig();
    }
    
    public enum TileType
    {
        None,
        Normal,
        Wall,
        Dig,
        Prize,
    }
}