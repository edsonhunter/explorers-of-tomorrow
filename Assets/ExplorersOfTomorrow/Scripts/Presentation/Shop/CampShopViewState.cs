using ExplorersOfTomorrow.Application.Services;

namespace ExplorersOfTomorrow.Presentation.Shop
{
    /// <summary>
    /// Pure C# presentation state and formatting helpers for the Gem Camp Shop modal.
    /// </summary>
    public sealed class CampShopViewState
    {
        public bool IsOpen { get; private set; }
        public string StatusMessage { get; private set; } = string.Empty;
        public bool IsStatusError { get; private set; }

        public bool Open()
        {
            if (IsOpen)
            {
                return false;
            }

            IsOpen = true;
            return true;
        }

        public bool Close()
        {
            if (!IsOpen)
            {
                return false;
            }

            IsOpen = false;
            return true;
        }

        public bool Toggle()
        {
            IsOpen = !IsOpen;
            return IsOpen;
        }

        public void SetStatus(string message, bool isError = false)
        {
            StatusMessage = message ?? string.Empty;
            IsStatusError = isError;
        }

        public void ClearStatus()
        {
            StatusMessage = string.Empty;
            IsStatusError = false;
        }

        public static string FormatTriggerLabel(int gemsBalance)
        {
            return $"Loja ({gemsBalance})";
        }

        public static string FormatBalanceLabel(int gemsBalance)
        {
            return $"Gemas: {gemsBalance}";
        }

        public static string FormatLevelLabel(UpgradeItemViewModel item)
        {
            if (item == null)
            {
                return string.Empty;
            }

            return $"Nv. {item.CurrentLevel}/{item.MaxLevel}";
        }

        public static string FormatEffectTransition(UpgradeItemViewModel item)
        {
            if (item == null)
            {
                return string.Empty;
            }

            return item.IsMaxLevel
                ? item.CurrentEffectText
                : $"{item.CurrentEffectText} \u2192 {item.NextEffectText}";
        }

        public static string FormatBuyButtonLabel(UpgradeItemViewModel item)
        {
            if (item == null)
            {
                return string.Empty;
            }

            return item.IsMaxLevel ? "M\u00e1ximo" : $"{item.NextCost} Gemas";
        }
    }
}

