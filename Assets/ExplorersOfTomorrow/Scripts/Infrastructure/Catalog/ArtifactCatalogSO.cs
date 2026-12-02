using System.Collections.Generic;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Catalog
{
    /// <summary>
    /// Collection asset grouping all discoverable <see cref="ArtifactDefinitionSO"/> entries.
    /// </summary>
    [CreateAssetMenu(fileName = "ArtifactCatalog", menuName = "Explorers of Tomorrow/Artifacts/Artifact Catalog")]
    public sealed class ArtifactCatalogSO : ScriptableObject
    {
        [SerializeField]
        private List<ArtifactDefinitionSO> _entries = new List<ArtifactDefinitionSO>();

        [SerializeField]
        private List<ArtifactSetVisualEntry> _setVisuals = new List<ArtifactSetVisualEntry>();

        public IReadOnlyList<ArtifactDefinitionSO> Entries => _entries;
        public IReadOnlyList<ArtifactSetVisualEntry> SetVisuals => _setVisuals;
    }
}

