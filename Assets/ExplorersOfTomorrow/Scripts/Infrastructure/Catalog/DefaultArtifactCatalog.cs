using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Artifacts;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Catalog
{
    /// <summary>
    /// Built-in fallback starter catalog used until a ScriptableObject catalog asset is configured.
    /// </summary>
    public sealed class DefaultArtifactCatalog : IArtifactCatalog, IArtifactVisualCatalog
    {
        private readonly List<ArtifactDefinition> _all;
        private readonly Dictionary<string, ArtifactDefinition> _byId;

        public DefaultArtifactCatalog()
        {
            _all = new List<ArtifactDefinition>
            {
                new ArtifactDefinition(
                    "trex-femur",
                    ArtifactType.Bone,
                    "F\u00eamur",
                    "Voc\u00ea sabia que um Tiranossauro podia correr at\u00e9 40 km por hora?",
                    setId: "trex"),
                new ArtifactDefinition(
                    "trex-skull",
                    ArtifactType.Bone,
                    "Cr\u00e2nio",
                    "A pot\u00eancia da mordida de um Tiranossauro era de cerca de 12.800 libras \u2014 uma das maiores do reino animal.",
                    setId: "trex"),
                new ArtifactDefinition(
                    "trex-pelvis",
                    ArtifactType.Bone,
                    "P\u00e9lvis",
                    "Para sustentar seu enorme corpo, seus ossos precisavam ser extremamente fortes.",
                    setId: "trex"),
                new ArtifactDefinition(
                    "trex-tail",
                    ArtifactType.Bone,
                    "Cauda",
                    "A cauda servia para o equil\u00edbrio desse enorme animal.",
                    setId: "trex"),
                new ArtifactDefinition(
                    "relic-gem",
                    ArtifactType.Relic,
                    "Gema",
                    "Essa pedra preciosa deve valer alguma coisa!",
                    setId: string.Empty,
                    minGemReward: 10,
                    maxGemReward: 50)
            };

            _byId = new Dictionary<string, ArtifactDefinition>(StringComparer.Ordinal);
            for (int i = 0; i < _all.Count; i++)
            {
                _byId[_all[i].Id] = _all[i];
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

            string normalized = setId.Trim();
            var matches = new List<ArtifactDefinition>();
            for (int i = 0; i < _all.Count; i++)
            {
                if (string.Equals(_all[i].SetId, normalized, StringComparison.Ordinal))
                {
                    matches.Add(_all[i]);
                }
            }

            return matches;
        }

        public bool TryGetSprite(string artifactId, out Sprite sprite)
        {
            sprite = null;
            return false;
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
                string.Equals(setId.Trim(), "trex", StringComparison.OrdinalIgnoreCase))
            {
                displayName = "Tiranossauro Rex";
                return true;
            }

            displayName = string.Empty;
            return false;
        }
    }
}

