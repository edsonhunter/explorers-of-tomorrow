using System;
using ExplorersOfTomorrow.Application.Localization;
using ExplorersOfTomorrow.Application.Ports;

namespace ExplorersOfTomorrow.Application.Services
{
    /// <summary>
    /// Coordinates runtime language and audio settings with <see cref="PlayerProfileService"/> persistence.
    /// </summary>
    public sealed class UserSettingsService
    {
        private readonly PlayerProfileService _profileService;
        private readonly ILocalizationService _localization;
        private readonly IAudioService _audio;

        public LanguageCode CurrentLanguage => _localization.CurrentLanguage;
        public bool IsMuted => _profileService.Settings.AudioMuted;
        public int SfxVolumePercent => _profileService.Settings.SfxVolumePercent;
        public int MusicVolumePercent => _profileService.Settings.MusicVolumePercent;

        public UserSettingsService(
            PlayerProfileService profileService,
            ILocalizationService localization,
            IAudioService audio)
        {
            _profileService = profileService ?? throw new ArgumentNullException(nameof(profileService));
            _localization = localization ?? throw new ArgumentNullException(nameof(localization));
            _audio = audio ?? throw new ArgumentNullException(nameof(audio));
        }

        public void ApplyLoadedSettings()
        {
            UserSettingsSnapshot current = _profileService.Settings;
            _localization.SetLanguage(current.Language);
            _audio.IsMuted = current.AudioMuted;
            _audio.SfxVolume = current.SfxVolumePercent / 100f;
            _audio.MusicVolume = current.MusicVolumePercent / 100f;
        }

        public void SetLanguage(LanguageCode language)
        {
            if (!Enum.IsDefined(typeof(LanguageCode), language))
            {
                return;
            }

            UserSettingsSnapshot prev = _profileService.Settings;
            if (prev.Language == language && _localization.CurrentLanguage == language)
            {
                return;
            }

            _localization.SetLanguage(language);
            _profileService.UpdateSettings(new UserSettingsSnapshot(
                language,
                prev.AudioMuted,
                prev.SfxVolumePercent,
                prev.MusicVolumePercent));
            _profileService.Save();
        }

        public void SetMuted(bool muted)
        {
            UserSettingsSnapshot prev = _profileService.Settings;
            if (prev.AudioMuted == muted && _audio.IsMuted == muted)
            {
                return;
            }

            _audio.IsMuted = muted;
            _profileService.UpdateSettings(new UserSettingsSnapshot(
                prev.Language,
                muted,
                prev.SfxVolumePercent,
                prev.MusicVolumePercent));
            _profileService.Save();
        }

        public void SetSfxVolumePercent(int percent)
        {
            int clamped = ClampPercent(percent);
            UserSettingsSnapshot prev = _profileService.Settings;
            _audio.SfxVolume = clamped / 100f;

            if (prev.SfxVolumePercent == clamped)
            {
                return;
            }

            _profileService.UpdateSettings(new UserSettingsSnapshot(
                prev.Language,
                prev.AudioMuted,
                clamped,
                prev.MusicVolumePercent));
            _profileService.Save();
        }

        public void SetMusicVolumePercent(int percent)
        {
            int clamped = ClampPercent(percent);
            UserSettingsSnapshot prev = _profileService.Settings;
            _audio.MusicVolume = clamped / 100f;

            if (prev.MusicVolumePercent == clamped)
            {
                return;
            }

            _profileService.UpdateSettings(new UserSettingsSnapshot(
                prev.Language,
                prev.AudioMuted,
                prev.SfxVolumePercent,
                clamped));
            _profileService.Save();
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

