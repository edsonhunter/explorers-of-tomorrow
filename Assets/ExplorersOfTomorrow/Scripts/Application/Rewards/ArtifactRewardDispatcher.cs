using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Player;

namespace ExplorersOfTomorrow.Application.Rewards
{
    /// <summary>
    /// Routes unearthed artifacts to registered <see cref="IArtifactRewardHandler"/> strategies.
    /// </summary>
    public sealed class ArtifactRewardDispatcher
    {
        private readonly Dictionary<ArtifactType, IArtifactRewardHandler> _handlers =
            new Dictionary<ArtifactType, IArtifactRewardHandler>();

        private readonly IRandomProvider _random;

        public ArtifactRewardDispatcher(IEnumerable<IArtifactRewardHandler> handlers, IRandomProvider random)
        {
            if (handlers == null)
            {
                throw new ArgumentNullException(nameof(handlers));
            }

            _random = random ?? throw new ArgumentNullException(nameof(random));

            foreach (IArtifactRewardHandler handler in handlers)
            {
                if (handler == null)
                {
                    throw new ArgumentException("Reward handler collection cannot contain null entries.", nameof(handlers));
                }

                if (_handlers.ContainsKey(handler.HandledType))
                {
                    throw new ArgumentException($"Duplicate reward handler registered for '{handler.HandledType}'.", nameof(handlers));
                }

                _handlers.Add(handler.HandledType, handler);
            }
        }

        public static ArtifactRewardDispatcher CreateDefault(IRandomProvider random)
        {
            return new ArtifactRewardDispatcher(
                new IArtifactRewardHandler[]
                {
                    new CollectibleRewardHandler(ArtifactType.Bone),
                    new CollectibleRewardHandler(ArtifactType.Pottery),
                    new CollectibleRewardHandler(ArtifactType.Unknown),
                    new RelicRewardHandler()
                },
                random);
        }

        public RewardOutcome Dispatch(ArtifactDefinition artifact, PlayerState player)
        {
            if (artifact == null)
            {
                throw new ArgumentNullException(nameof(artifact));
            }

            if (player == null)
            {
                throw new ArgumentNullException(nameof(player));
            }

            if (!_handlers.TryGetValue(artifact.Type, out IArtifactRewardHandler handler))
            {
                throw new InvalidOperationException($"No reward handler registered for artifact type '{artifact.Type}'.");
            }

            return handler.Apply(artifact, player, _random);
        }
    }
}

