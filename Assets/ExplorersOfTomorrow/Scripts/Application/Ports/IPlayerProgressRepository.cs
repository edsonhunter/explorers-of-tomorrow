using ExplorersOfTomorrow.Application.Dtos;

namespace ExplorersOfTomorrow.Application.Ports
{
    /// <summary>
    /// Persistence port for player gems, journal discoveries, and completed maps.
    /// </summary>
    public interface IPlayerProgressRepository
    {
        PlayerProgressDto Load();
        void Save(PlayerProgressDto progress);
    }
}

