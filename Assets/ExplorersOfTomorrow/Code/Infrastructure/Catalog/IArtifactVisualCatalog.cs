using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Catalog
{
    /// <summary>
    /// Presentation-facing lookup for artifact sprites and optional world prefabs.
    /// </summary>
    public interface IArtifactVisualCatalog
    {
        bool TryGetSprite(string artifactId, out Sprite sprite);
        bool TryGetWorldPrefab(string artifactId, out GameObject prefab);
    }
}

