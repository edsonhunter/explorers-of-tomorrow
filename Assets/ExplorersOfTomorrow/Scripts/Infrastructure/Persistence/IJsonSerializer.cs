namespace ExplorersOfTomorrow.Infrastructure.Persistence
{
    /// <summary>
    /// Abstraction over JSON serialization so persistence repositories remain unit-testable outside Unity native calls.
    /// </summary>
    public interface IJsonSerializer
    {
        string ToJson<T>(T value, bool prettyPrint = false);
        T FromJson<T>(string json);
    }
}

