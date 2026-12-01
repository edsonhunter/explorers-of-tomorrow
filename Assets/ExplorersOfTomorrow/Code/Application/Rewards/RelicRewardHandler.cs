using System;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Player;

namespace ExplorersOfTomorrow.Application.Rewards
{
    /// <summary>
    /// Handles gem/relic discoveries, guaranteeing at least 1 gem and updating the journal.
    /// </summary>
    public sealed class RelicRewardHandler : IArtifactRewardHandler
    {
        public ArtifactType HandledType => ArtifactType.Relic;

        public RewardOutcome Apply(ArtifactDefinition artifact, PlayerState player, IRandomProvider random)
        {
            if (artifact == null)
            {
                throw new ArgumentNullException(nameof(artifact));
            }

            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            bool isNew = player.Journal.RecordDiscovery(artifact.Id);

            int min = Math.Max(1, artifact.MinGemReward);
            int max = Math.Max(min, artifact.MaxGemReward);
            int gemsAwarded = min == max ? min : random.NextInt(min, max + 1);
            player.Inventory.AddGems(gemsAwarded);

            return new RewardOutcome(artifact, isNew, gemsAwarded, shouldShowDiscoveryModal: false);
        }
    }
}

