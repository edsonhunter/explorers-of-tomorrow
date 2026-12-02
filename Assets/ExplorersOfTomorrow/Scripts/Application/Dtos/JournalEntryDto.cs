using System;

namespace ExplorersOfTomorrow.Application.Dtos
{
    /// <summary>
    /// Serializable journal discovery entry stored inside <see cref="PlayerProgressDto"/>.
    /// </summary>
    [Serializable]
    public sealed class JournalEntryDto
    {
        public string ArtifactId = string.Empty;
        public int DiscoveryCount;
    }
}

