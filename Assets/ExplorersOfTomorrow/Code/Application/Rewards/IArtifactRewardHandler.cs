using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Player;

namespace ExplorersOfTomorrow.Application.Rewards
{
    /// <summary>
    /// Strategy contract for handling rewards of a specific <see cref="ArtifactType"/>.
    /// </summary>
    public interface IArtifactRewardHandler
    {
        ArtifactType HandledType { get; }
        RewardOutcome Apply(ArtifactDefinition artifact, PlayerState player, IRandomProvider random);
    }
}

