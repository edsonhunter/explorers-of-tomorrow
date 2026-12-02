using System;
using ExplorersOfTomorrow.Domain.Artifacts;

namespace ExplorersOfTomorrow.Application.Rewards
{
    /// <summary>
    /// Immutable summary returned after applying an artifact reward strategy.
    /// </summary>
    public sealed class RewardOutcome
    {
        public ArtifactDefinition Artifact { get; }
        public bool IsNewJournalDiscovery { get; }
        public int GemsAwarded { get; }
        public bool ShouldShowDiscoveryModal { get; }

        public RewardOutcome(
            ArtifactDefinition artifact,
            bool isNewJournalDiscovery,
            int gemsAwarded,
            bool shouldShowDiscoveryModal)
        {
            Artifact = artifact ?? throw new ArgumentNullException(nameof(artifact));
            IsNewJournalDiscovery = isNewJournalDiscovery;
            GemsAwarded = gemsAwarded;
            ShouldShowDiscoveryModal = shouldShowDiscoveryModal;
        }
    }
}

