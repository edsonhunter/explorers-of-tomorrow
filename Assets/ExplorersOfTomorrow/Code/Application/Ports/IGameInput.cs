using System;
using ExplorersOfTomorrow.Domain.Grid;

namespace ExplorersOfTomorrow.Application.Ports
{
    /// <summary>
    /// Device-agnostic player input events for grid exploration and digging.
    /// </summary>
    public interface IGameInput
    {
        event Action<GridDirection> MoveRequested;
        event Action DigRequested;
        bool IsEnabled { get; set; }
    }
}

