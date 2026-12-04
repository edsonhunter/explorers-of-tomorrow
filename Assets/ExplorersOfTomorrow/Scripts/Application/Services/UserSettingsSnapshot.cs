using ExplorersOfTomorrow.Application.Localization;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Immutable snapshot of persisted player language and audio preferences.
    /// </summary>
    public sealed class UserSettingsSnapshot
    {
        public LanguageCode Language { get; }
        public bool AudioMuted { get; }
        public int SfxVolumePercent { get; }
        public int MusicVolumePercent { get; }

        public UserSettingsSnapshot(
            LanguageCode language = LanguageCode.PortugueseBr,
            bool audioMuted = false,
            int sfxVolumePercent = 100,
            int musicVolumePercent = 70)
        {
            Language = language;
            AudioMuted = audioMuted;
            SfxVolumePercent = ClampPercent(sfxVolumePercent);
            MusicVolumePercent = ClampPercent(musicVolumePercent);
        }

        private static int ClampPercent(int value)
        {
            if (value < 0)
            {
                return 0;
            }

            return value > 100 ? 100 : value;
        }
    }
}

