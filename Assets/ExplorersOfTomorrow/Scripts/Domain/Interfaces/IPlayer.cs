using UnityEngine;

namespace Explores_of_Tomorrow.Domain.Interfaces
{
    public interface IPlayer
    {
        Vector2 GridPosition { get; }
        IInventory Inventory { get; }
        bool IsMovingOrInteracting { get; }

        void SetPosition(Vector2 gridPosition);
        void Move(Vector2 newPos);
        void Dig();
        void FinishJob();
        void AddGems(int gemAmount);
    }
}