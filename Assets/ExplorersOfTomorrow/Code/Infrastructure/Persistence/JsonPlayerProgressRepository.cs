using System;
using System.IO;
using System.Text;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Ports;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Persistence
{
    /// <summary>
    /// Persists player gems, journal discoveries, and completed map IDs to a versioned JSON file.
    /// </summary>
    public sealed class JsonPlayerProgressRepository : IPlayerProgressRepository
    {
        private readonly string _filePath;
        private readonly IJsonSerializer _serializer;
        private readonly Action<string> _logWarning;

        public JsonPlayerProgressRepository(
            string filePath,
            IJsonSerializer serializer = null,
            Action<string> logWarning = null)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("Progress file path cannot be empty.", nameof(filePath));
            }

            _filePath = filePath;
            _serializer = serializer ?? new UnityJsonSerializer();
            _logWarning = logWarning;
        }

        public static JsonPlayerProgressRepository CreateDefault()
        {
            string filePath = Path.Combine(UnityEngine.Application.persistentDataPath, "player_progress.json");
            return new JsonPlayerProgressRepository(filePath, new UnityJsonSerializer(), Debug.LogWarning);
        }

        public PlayerProgressDto Load()
        {
            if (!File.Exists(_filePath))
            {
                return new PlayerProgressDto();
            }

            try
            {
                string json = File.ReadAllText(_filePath, Encoding.UTF8);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new PlayerProgressDto();
                }

                PlayerProgressDto parsed = _serializer.FromJson<PlayerProgressDto>(json);
                return parsed ?? new PlayerProgressDto();
            }
            catch (Exception ex)
            {
                _logWarning?.Invoke($"Failed to load player progress from '{_filePath}': {ex.Message}");
                return new PlayerProgressDto();
            }
        }

        public void Save(PlayerProgressDto progress)
        {
            if (progress == null)
            {
                throw new ArgumentNullException(nameof(progress));
            }

            string directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            progress.SchemaVersion = PlayerProgressDto.CurrentSchemaVersion;

            string tempPath = _filePath + ".tmp";
            string json = _serializer.ToJson(progress, prettyPrint: true);

            File.WriteAllText(tempPath, json, Encoding.UTF8);
            File.Copy(tempPath, _filePath, overwrite: true);
            File.Delete(tempPath);
        }
    }
}
