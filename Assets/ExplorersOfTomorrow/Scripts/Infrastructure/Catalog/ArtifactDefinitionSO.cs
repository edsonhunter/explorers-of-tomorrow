using ExplorersOfTomorrow.Domain.Artifacts;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Catalog
{
    /// <summary>
    /// Designer-editable ScriptableObject defining one artifact or fossil entry.
    /// </summary>
    [CreateAssetMenu(fileName = "ArtifactDefinition", menuName = "Explorers of Tomorrow/Artifacts/Artifact Definition")]
    public sealed class ArtifactDefinitionSO : ScriptableObject
    {
        [SerializeField]
        private string _id = string.Empty;

        [SerializeField]
        private ArtifactType _type = ArtifactType.Bone;

        [SerializeField]
        private string _displayName = string.Empty;

        [TextArea(2, 5)]
        [SerializeField]
        private string _description = string.Empty;

        [SerializeField]
        private string _setId = string.Empty;

        [Min(0)]
        [SerializeField]
        private int _minGemReward = 0;

        [Min(0)]
        [SerializeField]
        private int _maxGemReward = 0;

        [SerializeField]
        private Sprite _sprite = null;

        [SerializeField]
        private GameObject _worldPrefab = null;

        public string Id => _id;
        public ArtifactType Type => _type;
        public string DisplayName => _displayName;
        public string Description => _description;
        public string SetId => _setId;
        public int MinGemReward => _minGemReward;
        public int MaxGemReward => _maxGemReward;
        public Sprite Sprite => _sprite;
        public GameObject WorldPrefab => _worldPrefab;

        public ArtifactDefinition ToDomain()
        {
            return new ArtifactDefinition(
                _id,
                _type,
                _displayName,
                _description,
                _setId,
                _minGemReward,
                _maxGemReward);
        }
    }
}
