using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;

namespace ExplorersOfTomorrow.Tests.EditMode.Application
{
    internal sealed class FakeArtifactCatalog : IArtifactCatalog
    {
        private readonly List<ArtifactDefinition> _items;
        private readonly Dictionary<string, ArtifactDefinition> _byId;

        public FakeArtifactCatalog(IEnumerable<ArtifactDefinition> items)
        {
            _items = new List<ArtifactDefinition>(items);
            _byId = new Dictionary<string, ArtifactDefinition>(StringComparer.Ordinal);
            for (int i = 0; i < _items.Count; i++)
            {
                _byId[_items[i].Id] = _items[i];
            }
        }

        public IReadOnlyList<ArtifactDefinition> GetAll()
        {
            return _items;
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
            var matches = new List<ArtifactDefinition>();
            for (int i = 0; i < _items.Count; i++)
            {
                if (string.Equals(_items[i].SetId, setId, StringComparison.Ordinal))
                {
                    matches.Add(_items[i]);
                }
            }

            return matches;
        }
    }

    internal sealed class FakeProgressRepository : IPlayerProgressRepository
    {
        public PlayerProgressDto StoredDto { get; private set; }
        public int SaveCount { get; private set; }

        public FakeProgressRepository(PlayerProgressDto initial = null)
        {
            StoredDto = initial ?? new PlayerProgressDto();
        }

        public PlayerProgressDto Load()
        {
            return StoredDto;
        }

        public void Save(PlayerProgressDto progress)
        {
            StoredDto = progress;
            SaveCount++;
        }
    }

    internal sealed class FixedRandomProvider : IRandomProvider
    {
        private readonly int _fixedValue;

        public FixedRandomProvider(int fixedValue = 0)
        {
            _fixedValue = fixedValue;
        }

        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                return minInclusive;
            }

            if (_fixedValue < minInclusive)
            {
                return minInclusive;
            }

            if (_fixedValue >= maxExclusive)
            {
                return maxExclusive - 1;
            }

            return _fixedValue;
        }
    }

    internal sealed class InMemoryMapRepository : IMapRepository
    {
        private readonly Dictionary<string, MapDataDto> _maps = new Dictionary<string, MapDataDto>(StringComparer.Ordinal);
        private readonly Dictionary<string, MapDataDto> _builtInMaps = new Dictionary<string, MapDataDto>(StringComparer.OrdinalIgnoreCase);

        public InMemoryMapRepository(IEnumerable<MapDataDto> builtInMaps = null)
        {
            if (builtInMaps != null)
            {
                foreach (MapDataDto dto in builtInMaps)
                {
                    if (dto != null && !string.IsNullOrWhiteSpace(dto.MapId))
                    {
                        _builtInMaps[dto.MapId.Trim()] = dto;
                    }
                }
            }
        }

        public bool TryLoadMap(string mapId, out MapDataDto mapData)
        {
            if (string.IsNullOrWhiteSpace(mapId))
            {
                mapData = null;
                return false;
            }

            string trimmed = mapId.Trim();
            if (_maps.TryGetValue(trimmed, out mapData))
            {
                return true;
            }

            return _builtInMaps.TryGetValue(trimmed, out mapData);
        }

        public void SaveMap(MapDataDto mapData)
        {
            _maps[mapData.MapId] = mapData;
        }

        public bool DeleteMap(string mapId)
        {
            return !string.IsNullOrWhiteSpace(mapId) && _maps.Remove(mapId.Trim());
        }

        public IReadOnlyList<MapSummaryDto> ListMaps()
        {
            var list = new List<MapSummaryDto>(_builtInMaps.Count + _maps.Count);
            foreach (MapDataDto dto in _builtInMaps.Values)
            {
                list.Add(ToSummary(dto, isBuiltIn: true));
            }

            foreach (MapDataDto dto in _maps.Values)
            {
                list.Add(ToSummary(dto, isBuiltIn: false));
            }

            return list;
        }

        private static MapSummaryDto ToSummary(MapDataDto dto, bool isBuiltIn)
        {
            int prizeCount = 0;
            if (dto.Tiles != null)
            {
                for (int i = 0; i < dto.Tiles.Count; i++)
                {
                    if (dto.Tiles[i].TileType == (int)TileType.Prize)
                    {
                        prizeCount++;
                    }
                }
            }

            return new MapSummaryDto(dto.MapId, dto.DisplayName, dto.Width, dto.Height, prizeCount, isBuiltIn);
        }
    }
}

