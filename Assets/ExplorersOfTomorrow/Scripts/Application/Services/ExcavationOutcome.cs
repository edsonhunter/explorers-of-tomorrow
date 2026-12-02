using ExplorersOfTomorrow.Application.Rewards;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Outcome returned by <see cref="BoardSessionService.TryDigCurrentTile"/>.
    /// </summary>
    public sealed class ExcavationOutcome
    {
        public bool StartedDig { get; }
        public GridCoord TileCoord { get; }
        public DigResult DigResult { get; }
        public RewardOutcome Reward { get; }
        public bool IsMapCompleted { get; }

        public ExcavationOutcome(
            bool startedDig,
            GridCoord tileCoord,
            DigResult digResult,
            RewardOutcome reward,
            bool isMapCompleted)
        {
            StartedDig = startedDig;
            TileCoord = tileCoord;
            DigResult = digResult;
            Reward = reward;
            IsMapCompleted = isMapCompleted;
        }

        public static ExcavationOutcome NotStarted(GridCoord coord)
        {
            return new ExcavationOutcome(false, coord, DigResult.NotDiggable(), null, false);
        }
    }
}

