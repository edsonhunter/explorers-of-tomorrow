using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using System.Linq;
using Explores_of_Tomorrow.Controller.MapCreation;

namespace Explores_of_Tomorrow.Service.MapCreation
{
    [Serializable]
    public class TileJson
    {
        public int id;
        public int locX;
        public int locY;
    }

    [Serializable]
    public class MapJsonContainer
    {
        public int sizeX;
        public int sizeY;
        public List<TileJson> tiles = new List<TileJson>();
    }

    public static class MapSaveLoad
    {
        public static MapJsonContainer CreateMapContainer(List<BaseTileController> map)
        {
            List<TileJson> tiles = new List<TileJson>();
            int x = 0;
            int y = 0;
            for (x = 0; x < map.Last().Tile.GridPosition.x + 1; x++)
            {
                for (y = 0; y < map.Last().Tile.GridPosition.y + 1; y++)
                {
                    tiles.Add(CreateTileJson(map.First(t => t.Tile.GridPosition.x == x && t.Tile.GridPosition.y == y)));
                }
            }

            return new MapJsonContainer
            {
                sizeX = x,
                sizeY = y,
                tiles = tiles
            };
        }

        public static TileJson CreateTileJson(BaseTileController baseTile)
        {
            return new TileJson
            {
                id = (int) baseTile.Tile.Type,
                locX = (int) baseTile.Tile.GridPosition.x,
                locY = (int) baseTile.Tile.GridPosition.y
            };
        }
    }
}
