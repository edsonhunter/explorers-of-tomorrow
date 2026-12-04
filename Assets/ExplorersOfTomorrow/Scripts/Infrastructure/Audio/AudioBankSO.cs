using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace ExplorersOfTomorrow.Infrastructure.Audio
{
    /// <summary>
    /// ScriptableObject bank mapping audio cues and music tracks to AudioMixerGroups and optional AudioClips.
    /// </summary>
    [CreateAssetMenu(fileName = "AudioBank", menuName = "Explorers of Tomorrow/Audio/Audio Bank")]
    public sealed class AudioBankSO : ScriptableObject
    {
        [SerializeField]
        private AudioMixerGroup _sfxMixerGroup = null;

        [SerializeField]
        private AudioMixerGroup _musicMixerGroup = null;

        [SerializeField]
        private List<AudioCueEntry> _sfxCues = new List<AudioCueEntry>();

        [SerializeField]
        private List<AudioCueEntry> _musicTracks = new List<AudioCueEntry>();

        private Dictionary<string, AudioCueEntry> _sfxLookup;
        private Dictionary<string, AudioCueEntry> _musicLookup;

        public AudioMixerGroup SfxMixerGroup => _sfxMixerGroup;
        public AudioMixerGroup MusicMixerGroup => _musicMixerGroup;
        public IReadOnlyList<AudioCueEntry> SfxCues => _sfxCues;
        public IReadOnlyList<AudioCueEntry> MusicTracks => _musicTracks;

        private void OnValidate()
        {
            _sfxLookup = null;
            _musicLookup = null;
        }

        public bool TryGetSfx(string cueId, out AudioCueEntry entry)
        {
            if (_sfxLookup == null)
            {
                _sfxLookup = BuildLookup(_sfxCues);
            }

            return TryLookup(_sfxLookup, cueId, out entry);
        }

        public bool TryGetMusic(string trackId, out AudioCueEntry entry)
        {
            if (_musicLookup == null)
            {
                _musicLookup = BuildLookup(_musicTracks);
            }

            return TryLookup(_musicLookup, trackId, out entry);
        }

        private static Dictionary<string, AudioCueEntry> BuildLookup(List<AudioCueEntry> list)
        {
            var dict = new Dictionary<string, AudioCueEntry>(StringComparer.OrdinalIgnoreCase);
            if (list == null)
            {
                return dict;
            }

            for (int i = 0; i < list.Count; i++)
            {
                AudioCueEntry item = list[i];
                if (item == null || string.IsNullOrWhiteSpace(item.CueId))
                {
                    continue;
                }

                string normalized = item.CueId.Trim();
                if (!dict.ContainsKey(normalized))
                {
                    dict[normalized] = item;
                }
            }

            return dict;
        }

        private static bool TryLookup(Dictionary<string, AudioCueEntry> dict, string key, out AudioCueEntry entry)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                entry = null;
                return false;
            }

            return dict.TryGetValue(key.Trim(), out entry);
        }
    }
}

