using System;
using System.Collections.Generic;

namespace ExplorersOfTomorrow.Application.Dtos
{
    /// <summary>
    /// Versioned JSON-serializable map document.
    /// </summary>
    [Serializable]
    public sealed class MapDataDto
    {
        public const int CurrentSchemaVersion = 1;

        public int SchemaVersion = CurrentSchemaVersion;
        public string MapId = string.Empty;
        public string DisplayName = string.Empty;
        public int Width;
        public int Height;
        public bool HasExplicitSpawn;
        public int SpawnX;
        public int SpawnY;
        public List<TileDataDto> Tiles = new List<TileDataDto>();
    }
}

