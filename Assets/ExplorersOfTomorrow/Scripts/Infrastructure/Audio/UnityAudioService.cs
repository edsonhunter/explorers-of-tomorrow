using System;
using ExplorersOfTomorrow.Application.Ports;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Audio
{
    /// <summary>
    /// Unity AudioSource-backed <see cref="IAudioService"/> with optional AudioBankSO clips and procedural SFX fallback.
    /// </summary>
    public sealed class UnityAudioService : IAudioService
    {
        private readonly AudioBankSO _audioBank;
        private readonly ProceduralSfxSynthesizer _synthesizer = new ProceduralSfxSynthesizer();

        private AudioSource _sfxSource;
        private AudioSource _musicSource;
        private string _activeMusicTrackId = string.Empty;
        private bool _isMuted;
        private float _sfxVolume = 1f;
        private float _musicVolume = 0.7f;
        private float _currentMusicEntryVolume = 1f;

        public bool IsMuted
        {
            get => _isMuted;
            set
            {
                _isMuted = value;
                ApplySourceVolumes();
            }
        }

        public float SfxVolume
        {
            get => _sfxVolume;
            set
            {
                _sfxVolume = Mathf.Clamp01(value);
                ApplySourceVolumes();
            }
        }

        public float MusicVolume
        {
            get => _musicVolume;
            set
            {
                _musicVolume = Mathf.Clamp01(value);
                ApplySourceVolumes();
            }
        }

        public UnityAudioService(AudioBankSO audioBank = null)
        {
            _audioBank = audioBank;
        }

        public void PlaySfx(string cueId)
        {
            if (_isMuted || _sfxVolume <= 0.001f || string.IsNullOrWhiteSpace(cueId))
            {
                return;
            }

            EnsureAudioSources();
            if (_sfxSource == null)
            {
                return;
            }

            AudioClip clip = null;
            float entryVolume = 1f;
            float pitchJitter = 0.04f;

            if (_audioBank != null && _audioBank.TryGetSfx(cueId, out AudioCueEntry entry) && entry != null)
            {
                clip = entry.Clip;
                entryVolume = Mathf.Clamp01(entry.Volume);
                pitchJitter = Mathf.Clamp(entry.PitchJitter, 0f, 0.25f);
            }

            if (clip == null)
            {
                clip = _synthesizer.GetOrCreateClip(cueId);
            }

            if (clip == null)
            {
                return;
            }

            _sfxSource.pitch = pitchJitter > 0f
                ? 1f + UnityEngine.Random.Range(-pitchJitter, pitchJitter)
                : 1f;
            _sfxSource.PlayOneShot(clip, Mathf.Clamp01(entryVolume * _sfxVolume));
        }

        public void PlayMusic(string trackId)
        {
            if (string.IsNullOrWhiteSpace(trackId))
            {
                return;
            }

            string normalized = trackId.Trim();
            if (string.Equals(_activeMusicTrackId, normalized, StringComparison.OrdinalIgnoreCase) &&
                _musicSource != null &&
                _musicSource.isPlaying)
            {
                return;
            }

            if (_audioBank == null ||
                !_audioBank.TryGetMusic(normalized, out AudioCueEntry entry) ||
                entry == null ||
                entry.Clip == null)
            {
                return;
            }

            EnsureAudioSources();
            if (_musicSource == null)
            {
                return;
            }

            _activeMusicTrackId = normalized;
            _currentMusicEntryVolume = Mathf.Clamp01(entry.Volume);
            _musicSource.clip = entry.Clip;
            _musicSource.loop = true;
            ApplySourceVolumes();
            _musicSource.Play();
        }

        public void StopMusic()
        {
            _activeMusicTrackId = string.Empty;
            if (_musicSource != null)
            {
                _musicSource.Stop();
            }
        }

        private void EnsureAudioSources()
        {
            if (_sfxSource != null && _musicSource != null)
            {
                return;
            }

            var host = new GameObject("[AudioService]");
            UnityEngine.Object.DontDestroyOnLoad(host);

            _sfxSource = host.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.loop = false;

            _musicSource = host.AddComponent<AudioSource>();
            _musicSource.playOnAwake = false;
            _musicSource.loop = true;

            if (_audioBank != null)
            {
                if (_audioBank.SfxMixerGroup != null)
                {
                    _sfxSource.outputAudioMixerGroup = _audioBank.SfxMixerGroup;
                }

                if (_audioBank.MusicMixerGroup != null)
                {
                    _musicSource.outputAudioMixerGroup = _audioBank.MusicMixerGroup;
                }
            }

            ApplySourceVolumes();
        }

        private void ApplySourceVolumes()
        {
            if (_sfxSource != null)
            {
                _sfxSource.mute = _isMuted;
                _sfxSource.volume = _sfxVolume;
            }

            if (_musicSource != null)
            {
                _musicSource.mute = _isMuted;
                _musicSource.volume = _musicVolume * _currentMusicEntryVolume;
            }
        }
    }
}

