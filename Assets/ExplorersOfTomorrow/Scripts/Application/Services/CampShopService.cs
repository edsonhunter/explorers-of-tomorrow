using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using ExplorersOfTomorrow.Domain.Player;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Manages the Gem Camp Shop catalog and transactional tool upgrade purchases.
    /// </summary>
    public sealed class CampShopService
    {
        private readonly PlayerProfileService _profileService;
        private readonly IReadOnlyList<UpgradeDefinition> _definitions;
        private readonly Dictionary<UpgradeType, UpgradeDefinition> _byType =
            new Dictionary<UpgradeType, UpgradeDefinition>();

        public CampShopService(PlayerProfileService profileService, IReadOnlyList<UpgradeDefinition> definitions = null)
        {
            _profileService = profileService ?? throw new ArgumentNullException(nameof(profileService));
            _definitions = definitions ?? CreateDefaultDefinitions();

            for (int i = 0; i < _definitions.Count; i++)
            {
                UpgradeDefinition def = _definitions[i];
                if (def != null)
                {
                    _byType[def.Type] = def;
                }
            }
        }

        public static IReadOnlyList<UpgradeDefinition> CreateDefaultDefinitions()
        {
            return new ReadOnlyCollection<UpgradeDefinition>(new[]
            {
                new UpgradeDefinition(
                    UpgradeType.PickaxePower,
                    "Picareta Refor\u00e7ada",
                    "Escava mais camadas de solo a cada golpe.",
                    new[] { 30, 75, 150 }),
                new UpgradeDefinition(
                    UpgradeType.SonarRange,
                    "Radar Arqueol\u00f3gico",
                    "Aumenta o alcance do detector de artefatos.",
                    new[] { 25, 65, 130 }),
                new UpgradeDefinition(
                    UpgradeType.BootsSpeed,
                    "Botas de Expedi\u00e7\u00e3o",
                    "Aumenta a velocidade de explora\u00e7\u00e3o pelo mapa.",
                    new[] { 20, 55, 110 })
            });
        }

        public IReadOnlyList<UpgradeItemViewModel> GetCatalog()
        {
            PlayerState player = _profileService.Player;
            int gemsBalance = player.Inventory.GemsBalance;
            var items = new List<UpgradeItemViewModel>(_definitions.Count);

            for (int i = 0; i < _definitions.Count; i++)
            {
                UpgradeDefinition def = _definitions[i];
                if (def == null)
                {
                    continue;
                }

                int maxLevel = Math.Min(def.MaxLevel, ToolUpgrades.MaxLevel);
                int currentLevel = Math.Min(player.Upgrades.GetLevel(def.Type), maxLevel);
                bool isMax = currentLevel >= maxLevel;
                int nextCost = isMax ? -1 : def.GetCostForNextLevel(currentLevel);
                bool canAfford = !isMax && nextCost > 0 && gemsBalance >= nextCost;
                string currentEffect = FormatEffectText(def.Type, currentLevel);
                string nextEffect = isMax ? string.Empty : FormatEffectText(def.Type, currentLevel + 1);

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
                return PurchaseUpgradeOutcome.Failure(type, currentLevel, balance, "Melhoria indispon\u00edvel.");
            }

            int effectiveMax = Math.Min(def.MaxLevel, ToolUpgrades.MaxLevel);
            if (currentLevel >= effectiveMax || !player.Upgrades.CanUpgrade(type))
            {
                return PurchaseUpgradeOutcome.Failure(type, currentLevel, balance, "N\u00edvel m\u00e1ximo alcan\u00e7ado.");
            }

            int cost = def.GetCostForNextLevel(currentLevel);
            if (cost <= 0)
            {
                return PurchaseUpgradeOutcome.Failure(type, currentLevel, balance, "N\u00edvel m\u00e1ximo alcan\u00e7ado.");
            }

            if (!player.Inventory.TrySpendGems(cost))
            {
                return PurchaseUpgradeOutcome.Failure(type, currentLevel, balance, "Gemas insuficientes.");
            }

            player.Upgrades.TryIncrementLevel(type);
            _profileService.Save();

            return PurchaseUpgradeOutcome.Success(
                type,
                player.Upgrades.GetLevel(type),
                cost,
                player.Inventory.GemsBalance);
        }

        public static string FormatEffectText(UpgradeType type, int level)
        {
            switch (type)
            {
                case UpgradeType.PickaxePower:
                    int power = 1 + Math.Max(0, Math.Min(ToolUpgrades.MaxLevel, level));
                    return power == 1 ? "1 camada/golpe" : $"{power} camadas/golpe";
                case UpgradeType.SonarRange:
                    return $"Alcance: {ToolUpgrades.GetSonarRangeForLevel(level)} tiles";
                case UpgradeType.BootsSpeed:
                    int percent = (int)Math.Round(100.0 / ToolUpgrades.GetMoveDurationMultiplierForLevel(level));
                    return $"Velocidade: {percent}%";
                default:
                    return string.Empty;
            }
        }
    }
}

