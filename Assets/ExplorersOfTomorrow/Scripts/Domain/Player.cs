using Explores_of_Tomorrow.Domain.Interfaces;
using UnityEngine;

namespace Explores_of_Tomorrow.Domain
{
    public class Player : IPlayer
    {
        public Vector2 GridPosition { get; private set; }
        public IInventory Inventory { get; private set; }
        public bool IsMovingOrInteracting { get; private set; }

        public Player()
        {
            GridPosition = Vector2.zero;
            Inventory = new Inventory();
        }

        public void SetPosition(Vector2 gridPosition)
        {
            GridPosition = gridPosition;
        }

        public void Move(Vector2 newPos)
        {
            if (IsMovingOrInteracting)
            {
                return;
            }
            
            IsMovingOrInteracting = true;
            GridPosition = newPos;
        }

        public void Dig()
        {
            if (IsMovingOrInteracting)
            {
                return;
            }

            IsMovingOrInteracting = true;
        }

        public void FinishJob()
        {
            IsMovingOrInteracting = false;
        }

        public void AddGems(int gemAmount)
        {
            Inventory.AddGems(gemAmount);
        }
    }
}