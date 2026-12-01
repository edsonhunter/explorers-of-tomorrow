namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Summary of player completion progress for a collectible artifact set.
    /// </summary>
    public sealed class JournalSetProgress
    {
        public string SetId { get; }
        public int DiscoveredCount { get; }
        public int TotalCount { get; }
        public bool IsComplete => TotalCount > 0 && DiscoveredCount >= TotalCount;

        public JournalSetProgress(string setId, int discoveredCount, int totalCount)
        {
            SetId = setId ?? string.Empty;
            DiscoveredCount = discoveredCount;
            TotalCount = totalCount;
        }
    }
}

