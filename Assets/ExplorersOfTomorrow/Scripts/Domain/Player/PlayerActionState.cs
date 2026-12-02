namespace ExplorersOfTomorrow.Domain.Player
{
    /// <summary>
    /// Mutually exclusive execution states for the explorer avatar.
    /// </summary>
    public enum PlayerActionState
    {
        Idle = 0,
        Moving = 1,
        Digging = 2
    }
}

