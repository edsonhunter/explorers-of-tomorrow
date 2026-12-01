using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Outcome returned by <see cref="BoardSessionService.TryMove"/>.
    /// </summary>
    public sealed class MoveOutcome
    {
        public bool Moved { get; }
        public GridCoord TargetCoord { get; }
        public GridDirection Direction { get; }

        public MoveOutcome(bool moved, GridCoord targetCoord, GridDirection direction)
        {
            Moved = moved;
            TargetCoord = targetCoord;
            Direction = direction;
        }

        public static MoveOutcome Blocked(GridCoord currentCoord, GridDirection direction)
        {
            return new MoveOutcome(false, currentCoord, direction);
        }
    }
}

