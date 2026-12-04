using ExplorersOfTomorrow.Application.Ports;

namespace ExplorersOfTomorrow.Infrastructure.Audio
{
    /// <summary>
    /// Safe no-op <see cref="IAudioService"/> used in headless tests or when Unity audio is disabled.
    /// </summary>
    public sealed class NullAudioService : IAudioService
    {
        private float _sfxVolume = 1f;
        private float _musicVolume = 0.7f;

        public bool IsMuted { get; set; }

        public float SfxVolume
        {
            get => _sfxVolume;
            set => _sfxVolume = Clamp01(value);
        }

        public float MusicVolume
        {
            get => _musicVolume;
            set => _musicVolume = Clamp01(value);
        }

        public void PlaySfx(string cueId)
        {
        }

        public void PlayMusic(string trackId)
        {
        }

        public void StopMusic()
        {
        }

        private static float Clamp01(float value)
        {
            if (value < 0f)
            {
                return 0f;
            }

            return value > 1f ? 1f : value;
        }
    }
}
