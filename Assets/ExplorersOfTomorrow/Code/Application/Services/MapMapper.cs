using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Dtos;
using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Maps between <see cref="BoardGrid"/> domain graphs and serializable <see cref="MapDataDto"/> documents.
    /// </summary>
    public static class MapMapper
    {
        public static BoardGrid ToBoardGrid(MapDataDto dto, IArtifactCatalog catalog)
        {
            if (dto == null)
            {
                throw new ArgumentNullException(nameof(dto));
            }

            if (dto.Width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dto), dto.Width, "Map width must be positive.");
            }

            if (dto.Height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dto), dto.Height, "Map height must be positive.");
            }

            var grid = new BoardGrid(dto.Width, dto.Height, TileType.Normal);
            if (dto.Tiles == null)
            {
                return grid;
            }

            for (int i = 0; i < dto.Tiles.Count; i++)
            {
                TileDataDto tileDto = dto.Tiles[i];
                if (tileDto == null)
                {
                    continue;
                }

                var coord = new GridCoord(tileDto.X, tileDto.Y);
                if (!grid.TryGetTile(coord, out Tile tile))
                {
                    continue;
                }

                TileType tileType = Enum.IsDefined(typeof(TileType), tileDto.TileType)
                    ? (TileType)tileDto.TileType
                    : TileType.Normal;

                int digLayers = tileDto.DigLayers >= 1 ? tileDto.DigLayers : 1;
                tile.SetType(tileType, digLayers);

                if (!string.IsNullOrWhiteSpace(tileDto.ArtifactId) &&
                    tile.IsDiggableType &&
                    catalog != null &&
                    catalog.TryGetById(tileDto.ArtifactId, out ArtifactDefinition definition))
                {
                    tile.BuryArtifact(definition);
                }
            }

            return grid;
        }

        public static MapDataDto ToDto(
            BoardGrid grid,
            string mapId,
            string displayName,
            GridCoord? explicitSpawn = null)
        {
            if (grid == null)
            {
                throw new ArgumentNullException(nameof(grid));
            }

            var tiles = new List<TileDataDto>(grid.Width * grid.Height);
            for (int x = 0; x < grid.Width; x++)
            {
                for (int y = 0; y < grid.Height; y++)
                {
                    Tile tile = grid.GetTile(new GridCoord(x, y));
                    tiles.Add(new TileDataDto
                    {
                        X = tile.Position.X,
                        Y = tile.Position.Y,
                        TileType = (int)tile.Type,
                        DigLayers = tile.IsDiggableType ? Math.Max(1, tile.RemainingDigLayers) : 1,
                        ArtifactId = tile.HasBuriedArtifact ? tile.BuriedArtifact.Id : string.Empty
                    });
                }
            }

            return new MapDataDto
            {
                SchemaVersion = MapDataDto.CurrentSchemaVersion,
                MapId = mapId ?? string.Empty,
                DisplayName = displayName ?? string.Empty,
                Width = grid.Width,
                Height = grid.Height,
                HasExplicitSpawn = explicitSpawn.HasValue,
                SpawnX = explicitSpawn.HasValue ? explicitSpawn.Value.X : 0,
                SpawnY = explicitSpawn.HasValue ? explicitSpawn.Value.Y : 0,
                Tiles = tiles
            };
        }
    }
}

