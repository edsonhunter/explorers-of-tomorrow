using System;
using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Domain.Board
{
    /// <summary>
    /// Immutable description of a single map validation failure.
    /// </summary>
    public sealed class MapValidationIssue
    {
        public MapValidationIssueType Type { get; }
        public GridCoord? Position { get; }
        public string Message { get; }

        public MapValidationIssue(MapValidationIssueType type, GridCoord? position, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                throw new ArgumentException("Validation message cannot be empty.", nameof(message));
            }

            Type = type;
            Position = position;
            Message = message;
        }
    }
}

