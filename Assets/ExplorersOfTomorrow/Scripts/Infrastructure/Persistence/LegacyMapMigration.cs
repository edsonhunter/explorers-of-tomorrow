using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Persistence
{
    /// <summary>
    /// Migrates legacy PlayerPrefs map JSON into schema v1 <see cref="MapDataDto"/> documents.
    /// </summary>
    public static class LegacyMapMigration
    {
        public const string LegacyPlayerPrefsMapKey = "map";

        [Serializable]
        private sealed class LegacyTileJson
        {
            public int id = 0;
            public int locX = 0;
            public int locY = 0;
        }

        [Serializable]
        private sealed class LegacyMapJsonContainer
        {
            public int sizeX = 0;
            public int sizeY = 0;
            public List<LegacyTileJson> tiles = new List<LegacyTileJson>();
        }

        public static bool TryConvertFromLegacyJson(
            string legacyJson,
            IJsonSerializer serializer,
            out MapDataDto migrated,
            string mapId = "map",
            string displayName = "Legacy Map")
        {
            if (serializer == null)
            {
                throw new ArgumentNullException(nameof(serializer));
            }

            migrated = null;
            if (string.IsNullOrWhiteSpace(legacyJson))
            {
                return false;
            }

            LegacyMapJsonContainer container;
            try
            {
                container = serializer.FromJson<LegacyMapJsonContainer>(legacyJson);
            }
            catch (Exception)
            {
                return false;
            }

            if (container == null || container.sizeX <= 0 || container.sizeY <= 0)
            {
                return false;
            }

            var dto = new MapDataDto
            {
                SchemaVersion = MapDataDto.CurrentSchemaVersion,
                MapId = string.IsNullOrWhiteSpace(mapId) ? "map" : mapId.Trim(),
                DisplayName = string.IsNullOrWhiteSpace(displayName) ? "Legacy Map" : displayName.Trim(),
                Width = container.sizeX,
                Height = container.sizeY,
                Tiles = new List<TileDataDto>(container.tiles != null ? container.tiles.Count : 0)
            };

            if (container.tiles != null)
            {
                for (int i = 0; i < container.tiles.Count; i++)
                {
                    LegacyTileJson legacyTile = container.tiles[i];
                    if (legacyTile == null)
                    {
                        continue;
                    }

                    dto.Tiles.Add(new TileDataDto
                    {
                        X = legacyTile.locX,
                        Y = legacyTile.locY,
                        TileType = legacyTile.id,
                        DigLayers = 1,
                        ArtifactId = string.Empty
                    });
                }
            }

            migrated = dto;
            return true;
        }

        public static MapDataDto TryLoadFromLegacyPlayerPrefs(IJsonSerializer serializer)
        {
            if (serializer == null || !PlayerPrefs.HasKey(LegacyPlayerPrefsMapKey))
            {
                return null;
            }

            string legacyJson = PlayerPrefs.GetString(LegacyPlayerPrefsMapKey, string.Empty);
            return TryConvertFromLegacyJson(legacyJson, serializer, out MapDataDto migrated)
                ? migrated
                : null;
        }
    }
}
