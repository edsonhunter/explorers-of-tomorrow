using ExplorersOfTomorrow.Domain.Artifacts;

namespace ExplorersOfTomorrow.Domain.Board
{
    /// <summary>
    /// Immutable outcome produced when digging a tile.
    /// </summary>
    public sealed class DigResult
    {
        public bool WasDug { get; }
        public bool IsTileCompleted => WasDug && RemainingDigLayers == 0;
        public int RemainingDigLayers { get; }
        public ArtifactDefinition UnearthedArtifact { get; }
        public bool FoundArtifact => UnearthedArtifact != null;

        private DigResult(bool wasDug, int remainingDigLayers, ArtifactDefinition unearthedArtifact)
        {
            WasDug = wasDug;
            RemainingDigLayers = remainingDigLayers;
            UnearthedArtifact = unearthedArtifact;
        }

        public static DigResult NotDiggable()
        {
            return new DigResult(false, 0, null);
        }

        public static DigResult LayerDug(int remainingLayers)
        {
            return new DigResult(true, remainingLayers, null);
        }

        public static DigResult EmptyDug()
        {
            return new DigResult(true, 0, null);
        }

        public static DigResult ArtifactFound(ArtifactDefinition artifact)
        {
            return new DigResult(true, 0, artifact);
        }
    }
}

