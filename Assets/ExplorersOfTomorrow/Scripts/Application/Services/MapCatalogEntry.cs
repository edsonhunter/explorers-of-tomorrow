using System;
using ExplorersOfTomorrow.Application.Dtos;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Immutable view model pairing a <see cref="MapSummaryDto"/> with player completion state.
    /// </summary>
    public sealed class MapCatalogEntry
    {
        public MapSummaryDto Summary { get; }
        public bool IsCompleted { get; }

        public string MapId => Summary.MapId;
        public string DisplayName => Summary.DisplayName;
        public int Width => Summary.Width;
        public int Height => Summary.Height;
        public int PrizeCount => Summary.PrizeCount;
        public bool IsBuiltIn => Summary.IsBuiltIn;

        public MapCatalogEntry(MapSummaryDto summary, bool isCompleted)
        {
            Summary = summary ?? throw new ArgumentNullException(nameof(summary));
            IsCompleted = isCompleted;
        }
    }
}

