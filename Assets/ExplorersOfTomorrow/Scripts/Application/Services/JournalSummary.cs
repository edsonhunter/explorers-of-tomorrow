using System;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Immutable summary of overall journal discovery progress across all catalog entries.
    /// </summary>
    public sealed class JournalSummary
    {
        public int DiscoveredCount { get; }
        public int TotalCount { get; }
        public float CompletionRatio => TotalCount > 0 ? (float)DiscoveredCount / TotalCount : 0f;
        public int CompletionPercent => TotalCount > 0 ? (int)Math.Round(100.0 * DiscoveredCount / TotalCount) : 0;
        public bool IsComplete => TotalCount > 0 && DiscoveredCount >= TotalCount;

        public JournalSummary(int discoveredCount, int totalCount)
        {
            DiscoveredCount = Math.Max(0, discoveredCount);
            TotalCount = Math.Max(0, totalCount);
        }
    }
}

