using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Domain.Player
{
    /// <summary>
    /// Pure domain representation of the player's grid state, action lock, inventory, and journal.
    /// </summary>
    public sealed class PlayerState
    {
        public GridCoord Position { get; private set; }
        public GridDirection Facing { get; private set; }
        public PlayerActionState ActionState { get; private set; }
        public bool IsBusy => ActionState != PlayerActionState.Idle;
        public PlayerInventory Inventory { get; }
        public JournalProgress Journal { get; }
        public ToolUpgrades Upgrades { get; }

        public PlayerState(
            PlayerInventory inventory = null,
            JournalProgress journal = null,
            ToolUpgrades upgrades = null)
        {
            Position = GridCoord.Zero;
            Facing = GridDirection.Down;
            ActionState = PlayerActionState.Idle;
            Inventory = inventory ?? new PlayerInventory();
            Journal = journal ?? new JournalProgress();
            Upgrades = upgrades ?? new ToolUpgrades();
        }

        public void SetSpawn(GridCoord position, GridDirection facing = GridDirection.Down)
        {
            Position = position;
            Facing = facing;
            ActionState = PlayerActionState.Idle;
        }

        public bool TryBeginMove(GridCoord target, GridDirection direction)
        {
            if (IsBusy)
            {
                return false;
            }

            ActionState = PlayerActionState.Moving;
            Facing = direction;
            Position = target;
            return true;
        }

        public bool TryBeginDig()
        {
            if (IsBusy)
            {
                return false;
            }

            ActionState = PlayerActionState.Digging;
            return true;
        }

        public void CompleteAction()
        {
            ActionState = PlayerActionState.Idle;
        }
    }
}

