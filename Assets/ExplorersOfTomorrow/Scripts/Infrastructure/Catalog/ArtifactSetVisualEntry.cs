using System;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Catalog
{
    /// <summary>
    /// Designer-editable display metadata and completed showcase sprite for an artifact set.
    /// </summary>
    [Serializable]
    public sealed class ArtifactSetVisualEntry
    {
        [SerializeField]
        private string _setId = string.Empty;

        [SerializeField]
        private string _displayName = string.Empty;

        [SerializeField]
        private Sprite _completedSprite = null;

        public string SetId => _setId;
        public string DisplayName => _displayName;
        public Sprite CompletedSprite => _completedSprite;
    }
}

