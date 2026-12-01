
using UnityEngine;

namespace Explores_of_Tomorrow.Domain.Interfaces
{
    public interface IBaseTile
    {
        TileType Type { get; }
        Vector2 GridPosition { get; }
    }
}