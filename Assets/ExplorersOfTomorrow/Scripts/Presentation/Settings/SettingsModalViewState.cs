using ExplorersOfTomorrow.Application.Localization;

namespace ExplorersOfTomorrow.Presentation.Settings
{
    /// <summary>
    /// Pure C# view state and localized formatting helpers for the Settings modal.
    /// </summary>
    public sealed class SettingsModalViewState
    {
        public bool IsOpen { get; private set; }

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

        public static int StepVolume(int currentPercent, int deltaPercent)
        {
            int next = currentPercent + deltaPercent;
            if (next < 0)
            {
                return 0;
            }

            return next > 100 ? 100 : next;
        }

        public static string FormatLanguageValue(LanguageCode language, ILocalizationService localization = null)
        {
            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            return language == LanguageCode.English
                ? loc.Get(LocalizationKeys.SettingsLanguageEn)
                : loc.Get(LocalizationKeys.SettingsLanguagePtBr);
        }

        public static string FormatMuteLabel(bool isMuted, ILocalizationService localization = null)
        {
            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            return isMuted
                ? loc.Get(LocalizationKeys.SettingsMuteOn)
                : loc.Get(LocalizationKeys.SettingsMuteOff);
        }

        public static string FormatVolumePercent(int percent)
        {
            int clamped = StepVolume(percent, 0);
            return $"{clamped}%";
        }
    }
}

