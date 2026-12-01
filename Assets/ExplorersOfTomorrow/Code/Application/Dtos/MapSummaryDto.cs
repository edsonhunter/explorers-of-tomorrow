namespace ExplorersOfTomorrow.Application.Dtos
{
    /// <summary>
    /// Lightweight map metadata displayed in map selection lists.
    /// </summary>
    public sealed class MapSummaryDto
    {
        public string MapId { get; }
        public string DisplayName { get; }
        public int Width { get; }
        public int Height { get; }
        public int PrizeCount { get; }
        public bool IsBuiltIn { get; }

        public MapSummaryDto(string mapId, string displayName, int width, int height, int prizeCount, bool isBuiltIn)
        {
            MapId = mapId ?? string.Empty;
            DisplayName = displayName ?? string.Empty;
            Width = width;
            Height = height;
            PrizeCount = prizeCount;
            IsBuiltIn = isBuiltIn;
        }
    }
}

