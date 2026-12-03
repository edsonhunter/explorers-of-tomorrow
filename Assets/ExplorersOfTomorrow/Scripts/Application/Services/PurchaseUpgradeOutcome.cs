using ExplorersOfTomorrow.Domain.Player;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Result returned by <see cref="CampShopService.TryPurchase"/>.
    /// </summary>
    public sealed class PurchaseUpgradeOutcome
    {
        public bool Succeeded { get; }
        public UpgradeType Type { get; }
        public int NewLevel { get; }
        public int GemsSpent { get; }
        public int RemainingGems { get; }
        public string FailureReason { get; }

        private PurchaseUpgradeOutcome(
            bool succeeded,
            UpgradeType type,
            int newLevel,
            int gemsSpent,
            int remainingGems,
            string failureReason)
        {
            Succeeded = succeeded;
            Type = type;
            NewLevel = newLevel;
            GemsSpent = gemsSpent;
            RemainingGems = remainingGems;
            FailureReason = failureReason ?? string.Empty;
        }

        public static PurchaseUpgradeOutcome Success(UpgradeType type, int newLevel, int gemsSpent, int remainingGems)
        {
            return new PurchaseUpgradeOutcome(true, type, newLevel, gemsSpent, remainingGems, string.Empty);
        }

        public static PurchaseUpgradeOutcome Failure(UpgradeType type, int currentLevel, int remainingGems, string reason)
        {
            return new PurchaseUpgradeOutcome(false, type, currentLevel, 0, remainingGems, reason);
        }
    }
}

