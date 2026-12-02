using System;

namespace ExplorersOfTomorrow.Application.Dtos
{
    /// <summary>
    /// Serializable tile entry stored inside <see cref="MapDataDto"/>.
    /// </summary>
    [Serializable]
    public sealed class TileDataDto
    {
        public int X;
        public int Y;
        public int TileType;
        public int DigLayers = 1;
        public string ArtifactId = string.Empty;
    }
}

