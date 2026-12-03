namespace ExplorersOfTomorrow.Domain.Board
{
    /// <summary>
    /// Signal intensity bands reported by the archaeological proximity detector.
    /// </summary>
    public enum ProximityHeat
    {
        None = 0,
        Cold = 1,
        Warm = 2,
        Hot = 3,
        OnTarget = 4
    }
}

