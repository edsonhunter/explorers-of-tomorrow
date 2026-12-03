using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Domain.Board
{
    /// <summary>
    /// Pure domain snapshot evaluating nearest buried artifact distance and heat signal.
    /// </summary>
    public sealed class ProximityReading
    {
        public bool HasSignal { get; }
        public int NearestDistance { get; }
        public ProximityHeat Heat { get; }
        public GridCoord? NearestTarget { get; }

        private ProximityReading(bool hasSignal, int nearestDistance, ProximityHeat heat, GridCoord? nearestTarget)
        {
            HasSignal = hasSignal;
            NearestDistance = nearestDistance;
            Heat = heat;
            NearestTarget = nearestTarget;
        }

        public static ProximityReading NoSignal()
        {
            return new ProximityReading(false, -1, ProximityHeat.None, null);
        }

        public static ProximityReading Evaluate(IReadOnlyBoardGrid grid, GridCoord playerPosition, int detectorRange)
        {
            if (grid == null || detectorRange < 0)
            {
                return NoSignal();
            }

            int bestDistance = int.MaxValue;
            GridCoord? bestCoord = null;

            foreach (IReadOnlyTile tile in grid.AllTiles)
            {
                if (tile == null || !tile.HasBuriedArtifact)
                {
                    continue;
                }

                int distance = playerPosition.ManhattanDistance(tile.Position);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestCoord = tile.Position;
                }
            }

            if (!bestCoord.HasValue || bestDistance > detectorRange)
            {
                return NoSignal();
            }

            ProximityHeat heat;
            if (bestDistance == 0)
            {
                heat = ProximityHeat.OnTarget;
            }
            else if (bestDistance == 1)
            {
                heat = ProximityHeat.Hot;
            }
            else if (bestDistance <= 3)
            {
                heat = ProximityHeat.Warm;
            }
            else
            {
                heat = ProximityHeat.Cold;
            }

            return new ProximityReading(true, bestDistance, heat, bestCoord);
        }
    }
}

