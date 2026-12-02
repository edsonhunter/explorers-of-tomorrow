namespace ExplorersOfTomorrow.Domain.Board
{
    /// <summary>
    /// Categories of structural or reachability issues detected during map validation.
    /// </summary>
    public enum MapValidationIssueType
    {
        NoWalkableTiles = 0,
        InvalidSpawnPoint = 1,
        NoPrizeOrArtifactTiles = 2,
        UnreachablePrizeTile = 3
    }
}

