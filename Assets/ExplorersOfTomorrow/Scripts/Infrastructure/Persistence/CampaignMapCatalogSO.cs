using System;
using System.Collections.Generic;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Persistence
{
    /// <summary>
    /// Designer-configured list of built-in campaign map JSON <see cref="TextAsset"/> files.
    /// </summary>
    [CreateAssetMenu(fileName = "CampaignMapCatalog", menuName = "Explorers of Tomorrow/Maps/Campaign Map Catalog")]
    public sealed class CampaignMapCatalogSO : ScriptableObject
    {
        [SerializeField]
        private List<TextAsset> _mapJsonFiles = new List<TextAsset>();

        public IReadOnlyList<TextAsset> MapJsonFiles => _mapJsonFiles;

        public Dictionary<string, string> BuildJsonLookup(out List<string> orderedIds)
        {
            var lookup = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            orderedIds = new List<string>();

            if (_mapJsonFiles == null)
            {
                return lookup;
            }

            for (int i = 0; i < _mapJsonFiles.Count; i++)
            {
                TextAsset asset = _mapJsonFiles[i];
                if (asset == null || string.IsNullOrWhiteSpace(asset.text))
                {
                    continue;
                }

                string sanitizedId = JsonFileMapRepository.SanitizeMapId(asset.name);
                if (string.IsNullOrEmpty(sanitizedId) || lookup.ContainsKey(sanitizedId))
                {
                    continue;
                }

                lookup[sanitizedId] = asset.text;
                orderedIds.Add(sanitizedId);
            }

            return lookup;
        }
    }
}

