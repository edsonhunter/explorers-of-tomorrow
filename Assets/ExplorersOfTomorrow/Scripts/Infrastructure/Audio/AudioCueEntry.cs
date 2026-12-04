using System;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Audio
{
    /// <summary>
    /// Designer-configurable audio cue mapping a logical ID to an <see cref="AudioClip"/> and playback tuning.
    /// </summary>
    [Serializable]
    public sealed class AudioCueEntry
    {
        [SerializeField]
        private string _cueId = string.Empty;

        [SerializeField]
        private AudioClip _clip = null;

        [Range(0f, 1f)]
        [SerializeField]
        private float _volume = 1f;

        [Range(0f, 0.25f)]
        [SerializeField]
        private float _pitchJitter = 0.05f;

        public string CueId => _cueId;
        public AudioClip Clip => _clip;
        public float Volume => _volume;
        public float PitchJitter => _pitchJitter;
    }
}

