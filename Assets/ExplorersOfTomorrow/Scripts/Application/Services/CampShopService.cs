using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Domain.Player;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Manages the Gem Camp Shop catalog and transactional tool upgrade purchases.
    /// </summary>
    public sealed class CampShopService
    {
        private readonly PlayerProfileService _profileService;
        private readonly ILocalizationService _localization;
        private readonly IReadOnlyList<UpgradeDefinition> _definitions;
        private readonly Dictionary<UpgradeType, UpgradeDefinition> _byType =
            new Dictionary<UpgradeType, UpgradeDefinition>();

        public CampShopService(
            PlayerProfileService profileService,
            IReadOnlyList<UpgradeDefinition> definitions = null,
            ILocalizationService localization = null)
        {
            _profileService = profileService ?? throw new ArgumentNullException(nameof(profileService));
            _localization = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            _definitions = definitions ?? CreateDefaultDefinitions(_localization);

            for (int i = 0; i < _definitions.Count; i++)
            {
                UpgradeDefinition def = _definitions[i];
                if (def != null)
                {
                    _byType[def.Type] = def;
                }
            }
        }

        public static IReadOnlyList<UpgradeDefinition> CreateDefaultDefinitions(ILocalizationService localization = null)
        {
            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            return new ReadOnlyCollection<UpgradeDefinition>(new[]
            {
                new UpgradeDefinition(
                    UpgradeType.PickaxePower,
                    loc.Get(LocalizationKeys.UpgradePickaxeName),
                    loc.Get(LocalizationKeys.UpgradePickaxeDesc),
                    new[] { 30, 75, 150 }),
                new UpgradeDefinition(
                    UpgradeType.SonarRange,
                    loc.Get(LocalizationKeys.UpgradeSonarName),
                    loc.Get(LocalizationKeys.UpgradeSonarDesc),
                    new[] { 25, 65, 130 }),
                new UpgradeDefinition(
                    UpgradeType.BootsSpeed,
                    loc.Get(LocalizationKeys.UpgradeBootsName),
                    loc.Get(LocalizationKeys.UpgradeBootsDesc),
                    new[] { 20, 55, 110 })
            });
        }

        public IReadOnlyList<UpgradeItemViewModel> GetCatalog()
        {
            PlayerState player = _profileService.Player;
            int gemsBalance = player.Inventory.GemsBalance;
            IReadOnlyList<UpgradeDefinition> defs = ResolveDefinitionsForCurrentLanguage();
            var items = new List<UpgradeItemViewModel>(defs.Count);

            for (int i = 0; i < defs.Count; i++)
            {
                UpgradeDefinition def = defs[i];
                if (def == null)
                {
                    continue;
                }

                int maxLevel = Math.Min(def.MaxLevel, ToolUpgrades.MaxLevel);
                int currentLevel = Math.Min(player.Upgrades.GetLevel(def.Type), maxLevel);
                bool isMax = currentLevel >= maxLevel;
                int nextCost = isMax ? -1 : def.GetCostForNextLevel(currentLevel);
                bool canAfford = !isMax && nextCost > 0 && gemsBalance >= nextCost;
                string currentEffect = FormatEffectText(def.Type, currentLevel, _localization);
                string nextEffect = isMax ? string.Empty : FormatEffectText(def.Type, currentLevel + 1, _localization);

                items.Add(new UpgradeItemViewModel(
                    def,
                    currentLevel,
                    maxLevel,
                    nextCost,
                    canAfford,
                    currentEffect,
                    nextEffect));
            }

            return items;
        }

        public PurchaseUpgradeOutcome TryPurchase(UpgradeType type)
        {
            PlayerState player = _profileService.Player;
            int currentLevel = player.Upgrades.GetLevel(type);
            int balance = player.Inventory.GemsBalance;

            if (!_byType.TryGetValue(type, out UpgradeDefinition def))
            {
                return PurchaseUpgradeOutcome.Failure(
                    type,
                    currentLevel,
                    balance,
                    _localization.Get(LocalizationKeys.ShopErrUnavailable));
            }

            int effectiveMax = Math.Min(def.MaxLevel, ToolUpgrades.MaxLevel);
            if (currentLevel >= effectiveMax || !player.Upgrades.CanUpgrade(type))
            {
                return PurchaseUpgradeOutcome.Failure(
                    type,
                    currentLevel,
                    balance,
                    _localization.Get(LocalizationKeys.ShopErrMaxLevel));
            }

            int cost = def.GetCostForNextLevel(currentLevel);
            if (cost <= 0)
            {
                return PurchaseUpgradeOutcome.Failure(
                    type,
                    currentLevel,
                    balance,
                    _localization.Get(LocalizationKeys.ShopErrMaxLevel));
            }

            if (!player.Inventory.TrySpendGems(cost))
            {
                return PurchaseUpgradeOutcome.Failure(
                    type,
                    currentLevel,
                    balance,
                    _localization.Get(LocalizationKeys.ShopErrInsufficientGems));
            }

            player.Upgrades.TryIncrementLevel(type);
            _profileService.Save();

            return PurchaseUpgradeOutcome.Success(
                type,
                player.Upgrades.GetLevel(type),
                cost,
                player.Inventory.GemsBalance);
        }

        public static string FormatEffectText(
            UpgradeType type,
            int level,
            ILocalizationService localization = null)
        {
            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            switch (type)
            {
                case UpgradeType.PickaxePower:
                    int power = 1 + Math.Max(0, Math.Min(ToolUpgrades.MaxLevel, level));
                    return power == 1
                        ? loc.Get(LocalizationKeys.EffectPickaxeSingle)
                        : loc.Format(LocalizationKeys.EffectPickaxePluralFormat, power);
                case UpgradeType.SonarRange:
                    return loc.Format(LocalizationKeys.EffectSonarFormat, ToolUpgrades.GetSonarRangeForLevel(level));
                case UpgradeType.BootsSpeed:
                    int percent = (int)Math.Round(100.0 / ToolUpgrades.GetMoveDurationMultiplierForLevel(level));
                    return loc.Format(LocalizationKeys.EffectBootsFormat, percent);
                default:
                    return string.Empty;
            }
        }

        private IReadOnlyList<UpgradeDefinition> ResolveDefinitionsForCurrentLanguage()
        {
            var resolved = new List<UpgradeDefinition>(_definitions.Count);
            for (int i = 0; i < _definitions.Count; i++)
            {
                UpgradeDefinition raw = _definitions[i];
                if (raw == null)
                {
                    continue;
                }

                string name = raw.Name;
                string desc = raw.Description;
                switch (raw.Type)
                {
                    case UpgradeType.PickaxePower:
                        name = _localization.Get(LocalizationKeys.UpgradePickaxeName);
                        desc = _localization.Get(LocalizationKeys.UpgradePickaxeDesc);
                        break;
                    case UpgradeType.SonarRange:
                        name = _localization.Get(LocalizationKeys.UpgradeSonarName);
                        desc = _localization.Get(LocalizationKeys.UpgradeSonarDesc);
                        break;
                    case UpgradeType.BootsSpeed:
                        name = _localization.Get(LocalizationKeys.UpgradeBootsName);
                        desc = _localization.Get(LocalizationKeys.UpgradeBootsDesc);
                        break;
                }

                resolved.Add(new UpgradeDefinition(raw.Type, name, desc, raw.LevelCosts));
            }

            return resolved;
        }
    }
}
