using ExplorersOfTomorrow.Application.Ports;

namespace ExplorersOfTomorrow.Infrastructure.Audio
{
    /// <summary>
    /// Safe no-op <see cref="IAudioService"/> used until the audio mixer and sound bank are wired.
    /// </summary>
    public sealed class NullAudioService : IAudioService
    {
        public bool IsMuted { get; set; }

        public void PlaySfx(string cueId)
        {
        }

        public void PlayMusic(string trackId)
        {
        }

        public void StopMusic()
        {
        }
    }
}

