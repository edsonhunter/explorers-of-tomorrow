using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ExplorersOfTomorrow.Domain.Player
{
    /// <summary>
    /// Mutable player equipment upgrade levels and derived gameplay stats.
    /// </summary>
    public sealed class ToolUpgrades
    {
        public const int MaxLevel = 3;

        private readonly Dictionary<UpgradeType, int> _levels = new Dictionary<UpgradeType, int>();

        public int PickaxeLevel => GetLevel(UpgradeType.PickaxePower);
        public int SonarLevel => GetLevel(UpgradeType.SonarRange);
        public int BootsLevel => GetLevel(UpgradeType.BootsSpeed);

        public int DigPower => 1 + PickaxeLevel;
        public int SonarRange => GetSonarRangeForLevel(SonarLevel);
        public float MoveDurationMultiplier => GetMoveDurationMultiplierForLevel(BootsLevel);

        public ToolUpgrades(IEnumerable<KeyValuePair<UpgradeType, int>> initialLevels = null)
        {
            _levels[UpgradeType.PickaxePower] = 0;
            _levels[UpgradeType.SonarRange] = 0;
            _levels[UpgradeType.BootsSpeed] = 0;

            if (initialLevels == null)
            {
                return;
            }

            foreach (KeyValuePair<UpgradeType, int> pair in initialLevels)
            {
                if (Enum.IsDefined(typeof(UpgradeType), pair.Key))
                {
                    _levels[pair.Key] = ClampLevel(pair.Value);
                }
            }
        }

        public int GetLevel(UpgradeType type)
        {
            return _levels.TryGetValue(type, out int level) ? level : 0;
        }

        public bool CanUpgrade(UpgradeType type)
        {
            return Enum.IsDefined(typeof(UpgradeType), type) && GetLevel(type) < MaxLevel;
        }

        public bool TryIncrementLevel(UpgradeType type)
        {
            if (!CanUpgrade(type))
            {
                return false;
            }

            _levels[type] = GetLevel(type) + 1;
            return true;
        }

        public IReadOnlyDictionary<UpgradeType, int> SnapshotLevels()
        {
            return new ReadOnlyDictionary<UpgradeType, int>(new Dictionary<UpgradeType, int>(_levels));
        }

        public static int GetSonarRangeForLevel(int level)
        {
            switch (ClampLevel(level))
            {
                case 1:
                    return 5;
                case 2:
                    return 7;
                case 3:
                    return 10;
                default:
                    return 3;
            }
        }

        public static float GetMoveDurationMultiplierForLevel(int level)
        {
            switch (ClampLevel(level))
            {
                case 1:
                    return 0.85f;
                case 2:
                    return 0.72f;
                case 3:
                    return 0.60f;
                default:
                    return 1.00f;
            }
        }

        private static int ClampLevel(int level)
        {
            if (level < 0)
            {
                return 0;
            }

            return level > MaxLevel ? MaxLevel : level;
        }
    }
}

