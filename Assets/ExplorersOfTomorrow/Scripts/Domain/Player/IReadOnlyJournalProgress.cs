using System.Collections.Generic;

namespace ExplorersOfTomorrow.Domain.Player
{
    /// <summary>
    /// Read-only view of discovered artifacts recorded in the player's field journal.
    /// </summary>
    public interface IReadOnlyJournalProgress
    {
        IReadOnlyCollection<string> DiscoveredArtifactIds { get; }
        int DiscoveredCount { get; }
        bool HasDiscovered(string artifactId);
        int GetDiscoveryCount(string artifactId);
    }
}

