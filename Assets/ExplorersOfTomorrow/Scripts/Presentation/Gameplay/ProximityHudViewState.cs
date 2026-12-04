using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Domain.Board;

namespace ExplorersOfTomorrow.Presentation.Gameplay
{
    /// <summary>
    /// Pure C# localized formatting and signal-intensity helpers for the gameplay proximity detector HUD.
    /// </summary>
    public static class ProximityHudViewState
    {
        public static string FormatLabel(
            ProximityReading reading,
            int remainingArtifacts,
            ILocalizationService localization = null)
        {
            ILocalizationService loc = localization ?? InMemoryLocalizationService.DefaultPortuguese;
            if (remainingArtifacts <= 0)
            {
                return loc.Get(LocalizationKeys.ProximityAllFound);
            }

            if (reading == null || !reading.HasSignal || reading.Heat == ProximityHeat.None)
            {
                return loc.Get(LocalizationKeys.ProximityNoSignal);
            }

            switch (reading.Heat)
            {
                case ProximityHeat.Cold:
                    return loc.Format(LocalizationKeys.ProximityColdFormat, reading.NearestDistance);
                case ProximityHeat.Warm:
                    return loc.Format(LocalizationKeys.ProximityWarmFormat, reading.NearestDistance);
                case ProximityHeat.Hot:
                    return loc.Format(LocalizationKeys.ProximityHotFormat, reading.NearestDistance);
                case ProximityHeat.OnTarget:
                    return loc.Get(LocalizationKeys.ProximityOnTarget);
                default:
                    return loc.Get(LocalizationKeys.ProximityNoSignal);
            }
        }

        public static float GetPulseFrequency(ProximityHeat heat)
        {
            switch (heat)
            {
                case ProximityHeat.Cold:
                    return 0.8f;
                case ProximityHeat.Warm:
                    return 1.6f;
                case ProximityHeat.Hot:
                    return 3.0f;
                case ProximityHeat.OnTarget:
                    return 4.8f;
                default:
                    return 0f;
            }
        }

        public static float GetNormalizedStrength(ProximityHeat heat)
        {
            switch (heat)
            {
                case ProximityHeat.Cold:
                    return 0.25f;
                case ProximityHeat.Warm:
                    return 0.55f;
                case ProximityHeat.Hot:
                    return 0.85f;
                case ProximityHeat.OnTarget:
                    return 1.0f;
                default:
                    return 0f;
            }
        }
    }
}
