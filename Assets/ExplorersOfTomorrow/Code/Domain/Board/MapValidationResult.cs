using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ExplorersOfTomorrow.Domain.Board
{
    /// <summary>
    /// Aggregate outcome of validating an excavation map layout.
    /// </summary>
    public sealed class MapValidationResult
    {
        public bool IsValid => Issues.Count == 0;
        public IReadOnlyList<MapValidationIssue> Issues { get; }

        public MapValidationResult(IList<MapValidationIssue> issues)
        {
            if (issues == null)
            {
                throw new ArgumentNullException(nameof(issues));
            }

            Issues = new ReadOnlyCollection<MapValidationIssue>(new List<MapValidationIssue>(issues));
        }
    }
}

