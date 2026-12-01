namespace ExplorersOfTomorrow.Application.Ports
{
    /// <summary>
    /// Audio playback port for sound effects and background music.
    /// </summary>
    public interface IAudioService
    {
        void PlaySfx(string cueId);
        void PlayMusic(string trackId);
        void StopMusic();
        bool IsMuted { get; set; }
    }
}

