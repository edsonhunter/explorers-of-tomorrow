using System.Collections.Generic;
using ExplorersOfTomorrow.Domain.Artifacts;

namespace ExplorersOfTomorrow.Application.Ports
{
    /// <summary>
    /// Read-only catalog port providing immutable artifact and fossil definitions.
    /// </summary>
    public interface IArtifactCatalog
    {
        IReadOnlyList<ArtifactDefinition> GetAll();
        bool TryGetById(string artifactId, out ArtifactDefinition definition);
        IReadOnlyList<ArtifactDefinition> GetBySet(string setId);
    }
}

