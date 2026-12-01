using System;

namespace ExplorersOfTomorrow.Domain.Grid
{
    /// <summary>
    /// Immutable integer grid coordinate where X increases right and Y increases downward.
    /// </summary>
    public readonly struct GridCoord : IEquatable<GridCoord>
    {
        public int X { get; }
        public int Y { get; }

        public static GridCoord Zero => new GridCoord(0, 0);

        public GridCoord(int x, int y)
        {
            X = x;
            Y = y;
        }

        public GridCoord Step(GridDirection direction)
        {
            switch (direction)
            {
                case GridDirection.Up:
                    return new GridCoord(X, Y - 1);
                case GridDirection.Down:
                    return new GridCoord(X, Y + 1);
                case GridDirection.Left:
                    return new GridCoord(X - 1, Y);
                case GridDirection.Right:
                    return new GridCoord(X + 1, Y);
                default:
                    throw new ArgumentOutOfRangeException(nameof(direction), direction, "Unsupported grid direction.");
            }
        }

        public int ManhattanDistance(GridCoord other)
        {
            return Math.Abs(X - other.X) + Math.Abs(Y - other.Y);
        }

        public bool Equals(GridCoord other)
        {
            return X == other.X && Y == other.Y;
        }

        public override bool Equals(object obj)
        {
            return obj is GridCoord other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (X * 397) ^ Y;
            }
        }

        public static bool operator ==(GridCoord left, GridCoord right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(GridCoord left, GridCoord right)
        {
            return !left.Equals(right);
        }

        public static GridCoord operator +(GridCoord left, GridCoord right)
        {
            return new GridCoord(left.X + right.X, left.Y + right.Y);
        }

        public static GridCoord operator -(GridCoord left, GridCoord right)
        {
            return new GridCoord(left.X - right.X, left.Y - right.Y);
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}

