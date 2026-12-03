using System;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Immutable camp shop presentation model pairing an <see cref="UpgradeDefinition"/> with player state.
    /// </summary>
    public sealed class UpgradeItemViewModel
    {
        public UpgradeDefinition Definition { get; }
        public int CurrentLevel { get; }
        public int MaxLevel { get; }
        public bool IsMaxLevel => CurrentLevel >= MaxLevel;
        public int NextCost { get; }
        public bool CanAfford { get; }
        public string CurrentEffectText { get; }
        public string NextEffectText { get; }

        public UpgradeItemViewModel(
            UpgradeDefinition definition,
            int currentLevel,
            int maxLevel,
            int nextCost,
            bool canAfford,
            string currentEffectText,
            string nextEffectText)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            CurrentLevel = currentLevel;
            MaxLevel = maxLevel;
            NextCost = nextCost;
            CanAfford = canAfford;
            CurrentEffectText = currentEffectText ?? string.Empty;
            NextEffectText = nextEffectText ?? string.Empty;
        }
    }
}

