using ExplorersOfTomorrow.Domain.Grid;
using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Common
{
    /// <summary>
    /// Shared coordinate and direction conversions between centered world space and integer grid coordinates.
    /// </summary>
    public static class GridCoordConverter
    {
        public static Vector3 GridToWorld(GridCoord coord, int mapWidth, int mapHeight)
        {
            float offsetX = Mathf.Floor(mapWidth * 0.5f);
            float offsetY = Mathf.Floor(mapHeight * 0.5f);
            return new Vector3(coord.X - offsetX, -coord.Y + offsetY, 0f);
        }

        public static Bounds ComputeBoardWorldBounds(int mapWidth, int mapHeight, float padding = 0.5f)
        {
            if (mapWidth <= 0 || mapHeight <= 0)
            {
                return new Bounds(Vector3.zero, Vector3.zero);
            }

            Vector3 topLeft = GridToWorld(new GridCoord(0, 0), mapWidth, mapHeight);
            Vector3 bottomRight = GridToWorld(new GridCoord(mapWidth - 1, mapHeight - 1), mapWidth, mapHeight);

            float minX = Mathf.Min(topLeft.x, bottomRight.x) - padding;
            float maxX = Mathf.Max(topLeft.x, bottomRight.x) + padding;
            float minY = Mathf.Min(topLeft.y, bottomRight.y) - padding;
            float maxY = Mathf.Max(topLeft.y, bottomRight.y) + padding;

            var center = new Vector3((minX + maxX) * 0.5f, (minY + maxY) * 0.5f, 0f);
            var size = new Vector3(maxX - minX, maxY - minY, 0f);
            return new Bounds(center, size);
        }

        public static bool TryGetDirection(Vector2 input, out GridDirection direction, float deadzone = 0.5f)
        {
            float absX = Mathf.Abs(input.x);
            float absY = Mathf.Abs(input.y);

            if (absX < deadzone && absY < deadzone)
            {
                direction = GridDirection.Down;
                return false;
            }

            if (absX >= absY)
            {
                direction = input.x >= 0f ? GridDirection.Right : GridDirection.Left;
                return true;
            }

            direction = input.y >= 0f ? GridDirection.Up : GridDirection.Down;
            return true;
        }
    }
}

