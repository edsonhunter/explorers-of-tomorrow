using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Application.Ports;
using UnityEngine;

namespace ExplorersOfTomorrow.Infrastructure.Audio
{
    /// <summary>
    /// Generates lightweight, smoothly enveloped procedural PCM SFX cues when no AudioClip is assigned in AudioBankSO.
    /// </summary>
    public sealed class ProceduralSfxSynthesizer
    {
        public const int DefaultSampleRate = 22050;

        private readonly Dictionary<string, AudioClip> _clipCache =
            new Dictionary<string, AudioClip>(StringComparer.Ordinal);

        public AudioClip GetOrCreateClip(string cueId)
        {
            if (string.IsNullOrWhiteSpace(cueId))
            {
                return null;
            }

            string key = cueId.Trim();
            if (_clipCache.TryGetValue(key, out AudioClip cached))
            {
                return cached;
            }

            float[] samples = GenerateSamples(key, DefaultSampleRate);
            if (samples.Length == 0)
            {
                return null;
            }

            AudioClip clip = AudioClip.Create("sfx_" + key, samples.Length, 1, DefaultSampleRate, false);
            clip.SetData(samples, 0);
            _clipCache[key] = clip;
            return clip;
        }

        public static float[] GenerateSamples(string cueId, int sampleRate = DefaultSampleRate)
        {
            if (string.IsNullOrWhiteSpace(cueId) || sampleRate <= 0)
            {
                return Array.Empty<float>();
            }

            switch (cueId.Trim())
            {
                case AudioCueIds.UiClick:
                    return SynthesizeToneSequence(sampleRate, 0.06f, 740f, 920f, 0.28f, triangle: false);
                case AudioCueIds.Step:
                    return SynthesizeToneSequence(sampleRate, 0.06f, 190f, 110f, 0.22f, triangle: true);
                case AudioCueIds.Dig:
                    return SynthesizeToneSequence(sampleRate, 0.11f, 240f, 95f, 0.36f, triangle: true);
                case AudioCueIds.SonarPing:
                    return SynthesizeToneSequence(sampleRate, 0.16f, 1180f, 1180f, 0.26f, triangle: false);
                case AudioCueIds.GemFound:
                    return SynthesizeArpeggio(sampleRate, new[] { 784f, 1046.5f }, 0.085f, 0.30f);
                case AudioCueIds.ArtifactFound:
                    return SynthesizeArpeggio(sampleRate, new[] { 523.25f, 659.25f, 783.99f }, 0.085f, 0.32f);
                case AudioCueIds.UpgradePurchase:
                    return SynthesizeArpeggio(sampleRate, new[] { 587.33f, 880f, 1174.66f }, 0.075f, 0.30f);
                case AudioCueIds.MapComplete:
                    return SynthesizeArpeggio(sampleRate, new[] { 523.25f, 659.25f, 783.99f, 1046.5f }, 0.08f, 0.34f);
                case AudioCueIds.Error:
                    return SynthesizeToneSequence(sampleRate, 0.14f, 260f, 165f, 0.28f, triangle: true);
                default:
                    return Array.Empty<float>();
            }
        }

        private static float[] SynthesizeToneSequence(
            int sampleRate,
            float durationSeconds,
            float startFreq,
            float endFreq,
            float amplitude,
            bool triangle)
        {
            int totalSamples = Math.Max(1, (int)(sampleRate * durationSeconds));
            var samples = new float[totalSamples];
            double phase = 0.0;

            for (int i = 0; i < totalSamples; i++)
            {
                float progress = totalSamples > 1 ? (float)i / (totalSamples - 1) : 1f;
                float freq = startFreq + (endFreq - startFreq) * progress;
                float env = ComputeEnvelope(progress);

                phase += 2.0 * Math.PI * freq / sampleRate;
                float wave = triangle
                    ? (float)(2.0 / Math.PI * Math.Asin(Math.Sin(phase)))
                    : (float)Math.Sin(phase);

                samples[i] = ClampSample(wave * amplitude * env);
            }

            return samples;
        }

        private static float[] SynthesizeArpeggio(
            int sampleRate,
            float[] noteFrequencies,
            float noteDurationSeconds,
            float amplitude)
        {
            int samplesPerNote = Math.Max(1, (int)(sampleRate * noteDurationSeconds));
            var samples = new float[samplesPerNote * noteFrequencies.Length];

            for (int n = 0; n < noteFrequencies.Length; n++)
            {
                float freq = noteFrequencies[n];
                double phase = 0.0;
                int offset = n * samplesPerNote;

                for (int i = 0; i < samplesPerNote; i++)
                {
                    float progress = samplesPerNote > 1 ? (float)i / (samplesPerNote - 1) : 1f;
                    float env = ComputeEnvelope(progress);
                    phase += 2.0 * Math.PI * freq / sampleRate;
                    samples[offset + i] = ClampSample((float)Math.Sin(phase) * amplitude * env);
                }
            }

            return samples;
        }

        private static float ComputeEnvelope(float progress)
        {
            const float attackPortion = 0.12f;
            float attack = progress < attackPortion ? progress / attackPortion : 1f;
            float decay = 1f - progress;
            return attack * decay;
        }

        private static float ClampSample(float value)
        {
            if (value > 1f)
            {
                return 1f;
            }

            return value < -1f ? -1f : value;
        }
    }
}

