using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Ports;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Provides sorted campaign and custom excavation map listings, selection defaults, and custom map deletion.
    /// </summary>
    public sealed class MapSelectionService
    {
        private readonly IMapRepository _mapRepository;
        private readonly PlayerProfileService _profileService;

        public MapSelectionService(IMapRepository mapRepository, PlayerProfileService profileService)
        {
            _mapRepository = mapRepository ?? throw new ArgumentNullException(nameof(mapRepository));
            _profileService = profileService ?? throw new ArgumentNullException(nameof(profileService));
        }

        public IReadOnlyList<MapCatalogEntry> GetAvailableMaps()
        {
            IReadOnlyList<MapSummaryDto> summaries = _mapRepository.ListMaps();
            var entries = new List<MapCatalogEntry>(summaries.Count);

            for (int i = 0; i < summaries.Count; i++)
            {
                MapSummaryDto summary = summaries[i];
                if (summary == null)
                {
                    continue;
                }

                bool completed = _profileService.HasCompletedMap(summary.MapId);
                entries.Add(new MapCatalogEntry(summary, completed));
            }

            entries.Sort(CompareEntries);
            return entries;
        }

        public bool DeleteCustomMap(string mapId)
        {
            if (string.IsNullOrWhiteSpace(mapId))
            {
                return false;
            }

            return _mapRepository.DeleteMap(mapId);
        }

        public string ResolveInitialSelectedMapId(string preferredMapId)
        {
            IReadOnlyList<MapCatalogEntry> maps = GetAvailableMaps();
            if (maps.Count == 0)
            {
                return string.Empty;
            }

            if (!string.IsNullOrWhiteSpace(preferredMapId))
            {
                string trimmed = preferredMapId.Trim();
                for (int i = 0; i < maps.Count; i++)
                {
                    if (string.Equals(maps[i].MapId, trimmed, StringComparison.OrdinalIgnoreCase))
                    {
                        return maps[i].MapId;
                    }
                }
            }

            for (int i = 0; i < maps.Count; i++)
            {
                if (maps[i].IsBuiltIn && !maps[i].IsCompleted)
                {
                    return maps[i].MapId;
                }
            }

            return maps[0].MapId;
        }

        private static int CompareEntries(MapCatalogEntry left, MapCatalogEntry right)
        {
            if (left.IsBuiltIn != right.IsBuiltIn)
            {
                return left.IsBuiltIn ? -1 : 1;
            }

            if (left.IsBuiltIn)
            {
                return string.Compare(left.MapId, right.MapId, StringComparison.OrdinalIgnoreCase);
            }

            return string.Compare(left.DisplayName, right.DisplayName, StringComparison.OrdinalIgnoreCase);
        }
    }
}

