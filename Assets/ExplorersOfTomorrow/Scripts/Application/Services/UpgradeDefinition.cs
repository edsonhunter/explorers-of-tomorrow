using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using ExplorersOfTomorrow.Domain.Player;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Immutable definition describing an upgradeable equipment track and per-level gem costs.
    /// </summary>
    public sealed class UpgradeDefinition
    {
        public UpgradeType Type { get; }
        public string Name { get; }
        public string Description { get; }
        public IReadOnlyList<int> LevelCosts { get; }
        public int MaxLevel => LevelCosts.Count;

        public UpgradeDefinition(UpgradeType type, string name, string description, IEnumerable<int> levelCosts)
        {
            if (!Enum.IsDefined(typeof(UpgradeType), type))
            {
                throw new ArgumentOutOfRangeException(nameof(type), type, "Unsupported upgrade type.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Upgrade name cannot be empty.", nameof(name));
            }

            if (levelCosts == null)
            {
                throw new ArgumentNullException(nameof(levelCosts));
            }

            var costs = new List<int>();
            foreach (int cost in levelCosts)
            {
                if (cost <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(levelCosts), cost, "Upgrade level cost must be positive.");
                }

                costs.Add(cost);
            }

            if (costs.Count == 0)
            {
                throw new ArgumentException("Upgrade definition must specify at least one level cost.", nameof(levelCosts));
            }

            Type = type;
            Name = name.Trim();
            Description = description ?? string.Empty;
            LevelCosts = new ReadOnlyCollection<int>(costs);
        }

        public int GetCostForNextLevel(int currentLevel)
        {
            if (currentLevel < 0 || currentLevel >= LevelCosts.Count)
            {
                return -1;
            }

            return LevelCosts[currentLevel];
        }
    }
}

