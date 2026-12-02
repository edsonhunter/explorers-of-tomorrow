using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;

namespace ExplorersOfTomorrow.Application.Ports
{
    /// <summary>
    /// Persistence port for loading, saving, deleting, and listing excavation maps.
    /// </summary>
    public interface IMapRepository
    {
        bool TryLoadMap(string mapId, out MapDataDto mapData);
        void SaveMap(MapDataDto mapData);
        bool DeleteMap(string mapId);
        IReadOnlyList<MapSummaryDto> ListMaps();
    }
}

