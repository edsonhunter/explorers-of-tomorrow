using System;

namespace ExplorersOfTomorrow.Domain.Artifacts
{
    /// <summary>
    /// Per-map runtime instance of an artifact buried beneath a tile.
    /// </summary>
    public sealed class BuriedArtifact
    {
        public ArtifactDefinition Definition { get; }
        public bool IsUnearthed { get; private set; }

        public BuriedArtifact(ArtifactDefinition definition)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            IsUnearthed = false;
        }

        public void MarkUnearthed()
        {
            if (IsUnearthed)
            {
                throw new InvalidOperationException($"Artifact '{Definition.Id}' has already been unearthed.");
            }

            IsUnearthed = true;
        }
    }
}

