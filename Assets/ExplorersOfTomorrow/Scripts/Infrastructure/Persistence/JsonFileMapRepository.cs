using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Board;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Persistence
{
    /// <summary>
    /// Stores custom maps as versioned JSON files under a maps directory with built-in and legacy fallback support.
    /// </summary>
    public sealed class JsonFileMapRepository : IMapRepository
    {
        private readonly string _mapsDirectory;
        private readonly IJsonSerializer _serializer;
        private readonly Func<string, string> _builtInJsonLoader;
        private readonly IReadOnlyList<string> _builtInMapIds;
        private readonly Func<MapDataDto> _legacyDefaultMapLoader;
        private readonly Action<string> _logWarning;

        public JsonFileMapRepository(
            string mapsDirectory,
            IJsonSerializer serializer = null,
            Func<string, string> builtInJsonLoader = null,
            IReadOnlyList<string> builtInMapIds = null,
            Func<MapDataDto> legacyDefaultMapLoader = null,
            Action<string> logWarning = null)
        {
            if (string.IsNullOrWhiteSpace(mapsDirectory))
            {
                throw new ArgumentException("Maps directory cannot be empty.", nameof(mapsDirectory));
            }

            _mapsDirectory = mapsDirectory;
            _serializer = serializer ?? new UnityJsonSerializer();
            _builtInJsonLoader = builtInJsonLoader;
            _builtInMapIds = builtInMapIds ?? Array.Empty<string>();
            _legacyDefaultMapLoader = legacyDefaultMapLoader;
            _logWarning = logWarning;
        }

        public static JsonFileMapRepository CreateDefault(CampaignMapCatalogSO campaignCatalog = null)
        {
            var serializer = new UnityJsonSerializer();
            string directory = Path.Combine(UnityEngine.Application.persistentDataPath, "Maps");

            Dictionary<string, string> builtInLookup = null;
            List<string> orderedIds = null;
            if (campaignCatalog != null)
            {
                builtInLookup = campaignCatalog.BuildJsonLookup(out orderedIds);
            }

            Func<string, string> builtInLoader = null;
            if (builtInLookup != null && builtInLookup.Count > 0)
            {
                builtInLoader = mapId => builtInLookup.TryGetValue(mapId, out string json) ? json : null;
            }

            return new JsonFileMapRepository(
                directory,
                serializer,
                builtInLoader,
                orderedIds,
                () => LegacyMapMigration.TryLoadFromLegacyPlayerPrefs(serializer),
                Debug.LogWarning);
        }

        public static string SanitizeMapId(string rawMapId)
        {
            if (string.IsNullOrWhiteSpace(rawMapId))
            {
                return string.Empty;
            }

            string trimmed = rawMapId.Trim();
            var sb = new StringBuilder(trimmed.Length);
            for (int i = 0; i < trimmed.Length; i++)
            {
                char c = trimmed[i];
                bool isAllowed =
                    (c >= 'a' && c <= 'z') ||
                    (c >= 'A' && c <= 'Z') ||
                    (c >= '0' && c <= '9') ||
                    c == '-' ||
                    c == '_';

                sb.Append(isAllowed ? c : '_');
            }

            string sanitized = sb.ToString().Trim('_');
            return sanitized;
        }

        public bool TryLoadMap(string mapId, out MapDataDto mapData)
        {
            mapData = null;
            string sanitizedId = SanitizeMapId(mapId);
            if (string.IsNullOrEmpty(sanitizedId))
            {
                return false;
            }

            string filePath = GetMapFilePath(sanitizedId);
            if (File.Exists(filePath))
            {
                if (TryReadMapFromFile(filePath, sanitizedId, out mapData))
                {
                    return true;
                }
            }

            if (_builtInJsonLoader != null)
            {
                string builtInJson = _builtInJsonLoader(sanitizedId);
                if (TryDeserializeMap(builtInJson, sanitizedId, out mapData))
                {
                    return true;
                }
            }

            if (string.Equals(sanitizedId, "map", StringComparison.OrdinalIgnoreCase) &&
                _legacyDefaultMapLoader != null)
            {
                MapDataDto legacy = _legacyDefaultMapLoader();
                if (IsValidMapDto(legacy))
                {
                    legacy.MapId = sanitizedId;
                    SaveMap(legacy);
                    mapData = legacy;
                    return true;
                }
            }

            mapData = null;
            return false;
        }

        public void SaveMap(MapDataDto mapData)
        {
            if (mapData == null)
            {
                throw new ArgumentNullException(nameof(mapData));
            }

            if (mapData.Width <= 0 || mapData.Height <= 0)
            {
                throw new ArgumentException("Cannot save map with non-positive dimensions.", nameof(mapData));
            }

            string sanitizedId = SanitizeMapId(mapData.MapId);
            if (string.IsNullOrEmpty(sanitizedId))
            {
                sanitizedId = "map";
            }

            mapData.SchemaVersion = MapDataDto.CurrentSchemaVersion;
            mapData.MapId = sanitizedId;
            if (string.IsNullOrWhiteSpace(mapData.DisplayName))
            {
                mapData.DisplayName = sanitizedId;
            }

            Directory.CreateDirectory(_mapsDirectory);

            string targetPath = GetMapFilePath(sanitizedId);
            string tempPath = targetPath + ".tmp";
            string json = _serializer.ToJson(mapData, prettyPrint: true);

            File.WriteAllText(tempPath, json, Encoding.UTF8);
            File.Copy(tempPath, targetPath, overwrite: true);
            File.Delete(tempPath);
        }

        public bool DeleteMap(string mapId)
        {
            string sanitizedId = SanitizeMapId(mapId);
            if (string.IsNullOrEmpty(sanitizedId))
            {
                return false;
            }

            string filePath = GetMapFilePath(sanitizedId);
            if (!File.Exists(filePath))
            {
                return false;
            }

            File.Delete(filePath);
            return true;
        }

        public IReadOnlyList<MapSummaryDto> ListMaps()
        {
            var summaries = new Dictionary<string, MapSummaryDto>(StringComparer.OrdinalIgnoreCase);

            if (_builtInJsonLoader != null && _builtInMapIds != null)
            {
                for (int i = 0; i < _builtInMapIds.Count; i++)
                {
                    string sanitizedId = SanitizeMapId(_builtInMapIds[i]);
                    if (string.IsNullOrEmpty(sanitizedId))
                    {
                        continue;
                    }

                    string builtInJson = _builtInJsonLoader(sanitizedId);
                    if (TryDeserializeMap(builtInJson, sanitizedId, out MapDataDto builtInDto))
                    {
                        summaries[sanitizedId] = CreateSummary(builtInDto, isBuiltIn: true);
                    }
                }
            }

            if (Directory.Exists(_mapsDirectory))
            {
                string[] files = Directory.GetFiles(_mapsDirectory, "*.json");
                for (int i = 0; i < files.Length; i++)
                {
                    string filePath = files[i];
                    string fallbackId = SanitizeMapId(Path.GetFileNameWithoutExtension(filePath));
                    if (string.IsNullOrEmpty(fallbackId))
                    {
                        continue;
                    }

                    if (TryReadMapFromFile(filePath, fallbackId, out MapDataDto diskDto))
                    {
                        summaries[diskDto.MapId] = CreateSummary(diskDto, isBuiltIn: false);
                    }
                }
            }

            var result = new List<MapSummaryDto>(summaries.Values);
            result.Sort((left, right) => string.Compare(left.DisplayName, right.DisplayName, StringComparison.OrdinalIgnoreCase));
            return result;
        }

        private string GetMapFilePath(string sanitizedMapId)
        {
            return Path.Combine(_mapsDirectory, sanitizedMapId + ".json");
        }

        private bool TryReadMapFromFile(string filePath, string fallbackId, out MapDataDto mapData)
        {
            mapData = null;
            try
            {
                string json = File.ReadAllText(filePath, Encoding.UTF8);
                return TryDeserializeMap(json, fallbackId, out mapData);
            }
            catch (Exception ex)
            {
                _logWarning?.Invoke($"Failed to read map file '{filePath}': {ex.Message}");
                return false;
            }
        }

        private bool TryDeserializeMap(string json, string fallbackId, out MapDataDto mapData)
        {
            mapData = null;
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                MapDataDto parsed = _serializer.FromJson<MapDataDto>(json);
                if (!IsValidMapDto(parsed))
                {
                    return false;
                }

                if (string.IsNullOrWhiteSpace(parsed.MapId))
                {
                    parsed.MapId = fallbackId;
                }
                else
                {
                    parsed.MapId = SanitizeMapId(parsed.MapId);
                    if (string.IsNullOrEmpty(parsed.MapId))
                    {
                        parsed.MapId = fallbackId;
                    }
                }

                if (string.IsNullOrWhiteSpace(parsed.DisplayName))
                {
                    parsed.DisplayName = parsed.MapId;
                }

                mapData = parsed;
                return true;
            }
            catch (Exception ex)
            {
                _logWarning?.Invoke($"Failed to parse map JSON for '{fallbackId}': {ex.Message}");
                return false;
            }
        }

        private static bool IsValidMapDto(MapDataDto dto)
        {
            return dto != null && dto.Width > 0 && dto.Height > 0;
        }

        private static MapSummaryDto CreateSummary(MapDataDto dto, bool isBuiltIn)
        {
            int prizeCount = 0;
            if (dto.Tiles != null)
            {
                for (int i = 0; i < dto.Tiles.Count; i++)
                {
                    TileDataDto tile = dto.Tiles[i];
                    if (tile != null &&
                        (tile.TileType == (int)TileType.Prize || !string.IsNullOrWhiteSpace(tile.ArtifactId)))
                    {
                        prizeCount++;
                    }
                }
            }

            string displayName = string.IsNullOrWhiteSpace(dto.DisplayName) ? dto.MapId : dto.DisplayName;
            return new MapSummaryDto(dto.MapId, displayName, dto.Width, dto.Height, prizeCount, isBuiltIn);
        }
    }
}
