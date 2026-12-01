namespace ExplorersOfTomorrow.Application.Ports
{
    /// <summary>
    /// Deterministic/testable random integer source.
    /// </summary>
    public interface IRandomProvider
    {
        int NextInt(int minInclusive, int maxExclusive);
    }
}

