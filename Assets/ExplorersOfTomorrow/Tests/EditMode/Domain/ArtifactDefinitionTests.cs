using System;
using ExplorersOfTomorrow.Domain.Artifacts;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Domain
{
    [TestFixture]
    public sealed class ArtifactDefinitionTests
    {
        [Test]
        public void Constructor_ValidInputs_InitializesTrimmedProperties()
        {
            var definition = new ArtifactDefinition(
                "  trex-femur ",
                ArtifactType.Bone,
                " T-Rex Femur ",
                "Strong leg bone",
                "trex",
                10,
                25);

            Assert.AreEqual("trex-femur", definition.Id);
            Assert.AreEqual(ArtifactType.Bone, definition.Type);
            Assert.AreEqual("T-Rex Femur", definition.Name);
            Assert.AreEqual("Strong leg bone", definition.Description);
            Assert.AreEqual("trex", definition.SetId);
            Assert.AreEqual(10, definition.MinGemReward);
            Assert.AreEqual(25, definition.MaxGemReward);
        }

        [Test]
        public void Constructor_InvalidInputs_ThrowsExpectedExceptions()
        {
            Assert.Throws<ArgumentException>(() => new ArtifactDefinition("", ArtifactType.Bone, "Femur", "Desc"));
            Assert.Throws<ArgumentException>(() => new ArtifactDefinition("id", ArtifactType.None, "Femur", "Desc"));
            Assert.Throws<ArgumentException>(() => new ArtifactDefinition("id", ArtifactType.Pottery, "  ", "Desc"));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ArtifactDefinition("id", ArtifactType.Relic, "Gem", "Desc", minGemReward: -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ArtifactDefinition("id", ArtifactType.Relic, "Gem", "Desc", minGemReward: 20, maxGemReward: 10));
        }

        [Test]
        public void BuriedArtifact_MarkUnearthed_TransitionsOnceAndRejectsRepeat()
        {
            var definition = new ArtifactDefinition("gem-ruby", ArtifactType.Relic, "Ruby", "Shiny gem", minGemReward: 5, maxGemReward: 15);
            var buried = new BuriedArtifact(definition);

            Assert.IsFalse(buried.IsUnearthed);

            buried.MarkUnearthed();
            Assert.IsTrue(buried.IsUnearthed);

            Assert.Throws<InvalidOperationException>(() => buried.MarkUnearthed());
        }
    }
}

