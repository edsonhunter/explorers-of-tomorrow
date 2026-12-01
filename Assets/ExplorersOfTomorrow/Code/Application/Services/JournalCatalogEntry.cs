using System;
using ExplorersOfTomorrow.Domain.Artifacts;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// View model entry pairing an <see cref="ArtifactDefinition"/> with player discovery state.
    /// </summary>
    public sealed class JournalCatalogEntry
    {
        public ArtifactDefinition Definition { get; }
        public bool IsDiscovered { get; }
        public int DiscoveryCount { get; }

        public JournalCatalogEntry(ArtifactDefinition definition, bool isDiscovered, int discoveryCount)
        {
            Definition = definition ?? throw new ArgumentNullException(nameof(definition));
            IsDiscovered = isDiscovered;
            DiscoveryCount = discoveryCount;
        }
    }
}

