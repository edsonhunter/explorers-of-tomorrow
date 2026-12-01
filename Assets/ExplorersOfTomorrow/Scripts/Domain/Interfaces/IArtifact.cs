namespace Explores_of_Tomorrow.Domain.Interfaces
{
    public interface IArtifact
    {
        int Id { get; }
        ArtifactType Type { get; }
        string Name { get; }
        string Description { get; }
        bool Placed { get; }

        void PlaceArtifact();
    }

    public enum ArtifactType
    {
        None,
        Unknown,
        Bone,
        Pottery,
        Relic
    }
}