using System;

namespace ExplorersOfTomorrow.Domain.Player
{
    /// <summary>
    /// Mutable player inventory tracking gems and bone tallies with invariant validation.
    /// </summary>
    public sealed class PlayerInventory : IReadOnlyInventory
    {
        public int GemsBalance { get; private set; }
        public int BonesCount { get; private set; }

        public PlayerInventory(int initialGems = 0, int initialBones = 0)
        {
            if (initialGems < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialGems), initialGems, "Initial gems cannot be negative.");
            }

            if (initialBones < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(initialBones), initialBones, "Initial bones cannot be negative.");
            }

            GemsBalance = initialGems;
            BonesCount = initialBones;
        }

        public void AddGems(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Cannot add negative gems.");
            }

            GemsBalance += amount;
        }

        public void AddBones(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Cannot add negative bones.");
            }

            BonesCount += amount;
        }

        public bool TrySpendGems(int amount)
        {
            if (amount <= 0 || amount > GemsBalance)
            {
                return false;
            }

            GemsBalance -= amount;
            return true;
        }
    }
}

