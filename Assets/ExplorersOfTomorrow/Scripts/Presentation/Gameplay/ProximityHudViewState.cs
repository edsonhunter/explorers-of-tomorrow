using ExplorersOfTomorrow.Domain.Board;

namespace ExplorersOfTomorrow.Presentation.Gameplay
{
    /// <summary>
    /// Pure C# formatting and signal-intensity helpers for the gameplay proximity detector HUD.
    /// </summary>
    public static class ProximityHudViewState
    {
        public static string FormatLabel(ProximityReading reading, int remainingArtifacts)
        {
            if (remainingArtifacts <= 0)
            {
                return "Tudo encontrado!";
            }

            if (reading == null || !reading.HasSignal || reading.Heat == ProximityHeat.None)
            {
                return "Radar: Sem sinal";
            }

            switch (reading.Heat)
            {
                case ProximityHeat.Cold:
                    return $"Radar: Frio ({reading.NearestDistance}m)";
                case ProximityHeat.Warm:
                    return $"Radar: Morno ({reading.NearestDistance}m)";
                case ProximityHeat.Hot:
                    return $"Radar: Quente! ({reading.NearestDistance}m)";
                case ProximityHeat.OnTarget:
                    return "Radar: AQUI! Escave!";
                default:
                    return "Radar: Sem sinal";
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

