using ExplorersOfTomorrow.Application.Ports;
using ExplorersOfTomorrow.Infrastructure.Audio;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Infrastructure
{
    [TestFixture]
    public sealed class AudioSynthesizerTests
    {
        [Test]
        public void GenerateSamples_ProducesBoundedNonEmptyPcmForAllSfxCuesAndEmptyForUnknown()
        {
            string[] cues =
            {
                AudioCueIds.UiClick,
                AudioCueIds.Step,
                AudioCueIds.Dig,
                AudioCueIds.ArtifactFound,
                AudioCueIds.GemFound,
                AudioCueIds.MapComplete,
                AudioCueIds.UpgradePurchase,
                AudioCueIds.Error,
                AudioCueIds.SonarPing
            };

            for (int c = 0; c < cues.Length; c++)
            {
                float[] samples = ProceduralSfxSynthesizer.GenerateSamples(cues[c]);
                Assert.Greater(samples.Length, 100, $"Expected samples for cue '{cues[c]}'.");

                float maxAbs = 0f;
                for (int i = 0; i < samples.Length; i++)
                {
                    Assert.GreaterOrEqual(samples[i], -1f);
                    Assert.LessOrEqual(samples[i], 1f);
                    float abs = samples[i] < 0f ? -samples[i] : samples[i];
                    if (abs > maxAbs)
                    {
                        maxAbs = abs;
                    }
                }

                Assert.Greater(maxAbs, 0.05f, $"Expected audible signal for cue '{cues[c]}'.");
            }

            Assert.AreEqual(0, ProceduralSfxSynthesizer.GenerateSamples(null).Length);
            Assert.AreEqual(0, ProceduralSfxSynthesizer.GenerateSamples("unknown_cue_id").Length);
        }
    }
}

