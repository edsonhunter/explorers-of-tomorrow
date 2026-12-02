using System;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Player;

namespace ExplorersOfTomorrow.Application.Rewards
{
    /// <summary>
    /// Handles collectible artifacts (bones, pottery, unknown) by updating the journal and displaying discovery UI.
    /// </summary>
    public sealed class CollectibleRewardHandler : IArtifactRewardHandler
    {
        public ArtifactType HandledType { get; }

        public CollectibleRewardHandler(ArtifactType handledType)
        {
            if (handledType == ArtifactType.None || !Enum.IsDefined(typeof(ArtifactType), handledType))
            {
                throw new ArgumentException($"Artifact type '{handledType}' is not valid for CollectibleRewardHandler.", nameof(handledType));
            }

            HandledType = handledType;
        }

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
            if (artifact.Type == ArtifactType.Bone)
            {
                player.Inventory.AddBones(1);
            }

            int gemsAwarded = 0;
            if (artifact.MaxGemReward > 0)
            {
                int min = Math.Max(0, artifact.MinGemReward);
                int max = Math.Max(min, artifact.MaxGemReward);
                gemsAwarded = min == max ? min : random.NextInt(min, max + 1);
                if (gemsAwarded > 0)
                {
                    player.Inventory.AddGems(gemsAwarded);
                }
            }

            return new RewardOutcome(artifact, isNew, gemsAwarded, shouldShowDiscoveryModal: true);
        }
    }
}

