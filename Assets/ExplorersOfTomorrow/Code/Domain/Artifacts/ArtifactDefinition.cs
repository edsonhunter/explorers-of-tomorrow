using System;

namespace ExplorersOfTomorrow.Domain.Artifacts
{
    /// <summary>
    /// Immutable catalog entry describing an artifact or fossil.
    /// </summary>
    public sealed class ArtifactDefinition
    {
        public string Id { get; }
        public ArtifactType Type { get; }
        public string Name { get; }
        public string Description { get; }
        public string SetId { get; }
        public int MinGemReward { get; }
        public int MaxGemReward { get; }

        public ArtifactDefinition(
            string id,
            ArtifactType type,
            string name,
            string description,
            string setId = "",
            int minGemReward = 0,
            int maxGemReward = 0)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("Artifact id cannot be empty.", nameof(id));
            }

            if (type == ArtifactType.None || !Enum.IsDefined(typeof(ArtifactType), type))
            {
                throw new ArgumentException($"Artifact type '{type}' is invalid.", nameof(type));
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Artifact name cannot be empty.", nameof(name));
            }

            if (minGemReward < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(minGemReward), minGemReward, "Minimum gem reward cannot be negative.");
            }

            if (maxGemReward < minGemReward)
            {
                throw new ArgumentOutOfRangeException(nameof(maxGemReward), maxGemReward, "Maximum gem reward cannot be less than minimum gem reward.");
            }

            Id = id.Trim();
            Type = type;
            Name = name.Trim();
            Description = description ?? string.Empty;
            SetId = setId ?? string.Empty;
            MinGemReward = minGemReward;
            MaxGemReward = maxGemReward;
        }
    }
}

