using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Artifacts;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Catalog
{
    /// <summary>
    /// Adapter exposing an <see cref="ArtifactCatalogSO"/> asset as both domain and visual catalogs.
    /// </summary>
    public sealed class ScriptableObjectArtifactCatalog : IArtifactCatalog, IArtifactVisualCatalog
    {
        private readonly List<ArtifactDefinition> _all = new List<ArtifactDefinition>();
        private readonly Dictionary<string, ArtifactDefinition> _byId =
            new Dictionary<string, ArtifactDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, List<ArtifactDefinition>> _bySet =
            new Dictionary<string, List<ArtifactDefinition>>(StringComparer.Ordinal);
        private readonly Dictionary<string, Sprite> _spritesById =
            new Dictionary<string, Sprite>(StringComparer.Ordinal);
        private readonly Dictionary<string, GameObject> _prefabsById =
            new Dictionary<string, GameObject>(StringComparer.Ordinal);

        public ScriptableObjectArtifactCatalog(ArtifactCatalogSO catalogAsset)
        {
            if (catalogAsset == null)
            {
                throw new ArgumentNullException(nameof(catalogAsset));
            }

            IReadOnlyList<ArtifactDefinitionSO> entries = catalogAsset.Entries;
            if (entries == null)
            {
                return;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                ArtifactDefinitionSO entry = entries[i];
                if (entry == null)
                {
                    continue;
                }

                ArtifactDefinition domain = entry.ToDomain();
                if (_byId.ContainsKey(domain.Id))
                {
                    throw new ArgumentException($"Duplicate artifact id '{domain.Id}' in catalog.", nameof(catalogAsset));
                }

                _all.Add(domain);
                _byId[domain.Id] = domain;

                if (!string.IsNullOrWhiteSpace(domain.SetId))
                {
                    if (!_bySet.TryGetValue(domain.SetId, out List<ArtifactDefinition> setList))
                    {
                        setList = new List<ArtifactDefinition>();
                        _bySet[domain.SetId] = setList;
                    }

                    setList.Add(domain);
                }

                if (entry.Sprite != null)
                {
                    _spritesById[domain.Id] = entry.Sprite;
                }

                if (entry.WorldPrefab != null)
                {
                    _prefabsById[domain.Id] = entry.WorldPrefab;
                }
            }
        }

        public IReadOnlyList<ArtifactDefinition> GetAll()
        {
            return _all;
        }

        public bool TryGetById(string artifactId, out ArtifactDefinition definition)
        {
            if (string.IsNullOrWhiteSpace(artifactId))
            {
                definition = null;
                return false;
            }

            return _byId.TryGetValue(artifactId.Trim(), out definition);
        }

        public IReadOnlyList<ArtifactDefinition> GetBySet(string setId)
        {
            if (string.IsNullOrWhiteSpace(setId))
            {
                return Array.Empty<ArtifactDefinition>();
            }

            return _bySet.TryGetValue(setId.Trim(), out List<ArtifactDefinition> list)
                ? list
                : (IReadOnlyList<ArtifactDefinition>)Array.Empty<ArtifactDefinition>();
        }

        public bool TryGetSprite(string artifactId, out Sprite sprite)
        {
            if (string.IsNullOrWhiteSpace(artifactId))
            {
                sprite = null;
                return false;
            }

            return _spritesById.TryGetValue(artifactId.Trim(), out sprite);
        }

        public bool TryGetWorldPrefab(string artifactId, out GameObject prefab)
        {
            if (string.IsNullOrWhiteSpace(artifactId))
            {
                prefab = null;
                return false;
            }

            return _prefabsById.TryGetValue(artifactId.Trim(), out prefab);
        }
    }
}

