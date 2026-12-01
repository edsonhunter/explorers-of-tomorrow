namespace ExplorersOfTomorrow.Domain.Player
{
    /// <summary>
    /// Read-only view of player currency and collected fossil counters.
    /// </summary>
    public interface IReadOnlyInventory
    {
        int GemsBalance { get; }
        int BonesCount { get; }
    }
}

