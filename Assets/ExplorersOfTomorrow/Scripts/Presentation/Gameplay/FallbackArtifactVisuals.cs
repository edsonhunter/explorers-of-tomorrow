using System.Collections.Generic;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Infrastructure.Catalog;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Gameplay
{
    /// <summary>
    /// Scene-bound fallback sprite provider preserving existing scene-wired fossil and gem sprites.
    /// </summary>
    public class FallbackArtifactVisuals : MonoBehaviour, IArtifactVisualCatalog
    {
        [SerializeField]
        private List<Sprite> boneSprites = new List<Sprite>();

        [SerializeField]
        private Sprite _gemSprites = null;

        public bool TryGetSprite(string artifactId, out Sprite sprite)
        {
            sprite = null;
            if (string.IsNullOrWhiteSpace(artifactId))
            {
                return false;
            }

            switch (artifactId.Trim())
            {
                case "trex-femur":
                    return TryGetBoneSprite(0, out sprite);
                case "trex-skull":
                    return TryGetBoneSprite(1, out sprite);
                case "trex-pelvis":
                    return TryGetBoneSprite(2, out sprite);
                case "trex-tail":
                    return TryGetBoneSprite(3, out sprite);
                case "relic-gem":
                    sprite = _gemSprites;
                    return sprite != null;
                default:
                    return false;
            }
        }

        public bool TryGetWorldPrefab(string artifactId, out GameObject prefab)
        {
            prefab = null;
            return false;
        }

        public bool TryGetSetCompletedSprite(string setId, out Sprite sprite)
        {
            sprite = null;
            return false;
        }

        public bool TryGetSetDisplayName(string setId, out string displayName)
        {
            if (!string.IsNullOrWhiteSpace(setId) &&
                string.Equals(setId.Trim(), "trex", System.StringComparison.OrdinalIgnoreCase))
            {
                displayName = "Tiranossauro Rex";
                return true;
            }

            displayName = string.Empty;
            return false;
        }

        public Sprite GetFallbackSprite(ArtifactDefinition artifact)
        {
            if (artifact == null)
            {
                return null;
            }

            if (TryGetSprite(artifact.Id, out Sprite byId))
            {
                return byId;
            }

            if (artifact.Type == ArtifactType.Relic)
            {
                return _gemSprites;
            }

            return boneSprites != null && boneSprites.Count > 0 ? boneSprites[0] : null;
        }

        private bool TryGetBoneSprite(int index, out Sprite sprite)
        {
            if (boneSprites != null && index >= 0 && index < boneSprites.Count && boneSprites[index] != null)
            {
                sprite = boneSprites[index];
                return true;
            }

            sprite = null;
            return false;
        }
    }
}
