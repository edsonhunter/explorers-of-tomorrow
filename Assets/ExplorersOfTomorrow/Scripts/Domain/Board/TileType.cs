namespace ExplorersOfTomorrow.Domain.Board
{
    /// <summary>
    /// Supported grid tile kinds across map authoring and gameplay.
    /// </summary>
    public enum TileType
    {
        None = 0,
        Normal = 1,
        Wall = 2,
        Dig = 3,
        Prize = 4
    }
}

