using System;
using ExplorersOfTomorrow.Application.Rewards;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Player;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Application
{
    [TestFixture]
    public sealed class RewardDispatcherTests
    {
        [Test]
        public void Dispatch_BoneAndPottery_RecordJournalAndShowModal()
        {
            var dispatcher = ArtifactRewardDispatcher.CreateDefault(new FixedRandomProvider(15));
            var player = new PlayerState();
            var bone = new ArtifactDefinition("trex-femur", ArtifactType.Bone, "Femur", "Big bone", "trex");
            var pottery = new ArtifactDefinition("maya-vase", ArtifactType.Pottery, "Vase", "Ancient pottery", "maya", 5, 20);

            RewardOutcome boneOutcome = dispatcher.Dispatch(bone, player);
            Assert.IsTrue(boneOutcome.IsNewJournalDiscovery);
            Assert.IsTrue(boneOutcome.ShouldShowDiscoveryModal);
            Assert.AreEqual(0, boneOutcome.GemsAwarded);
            Assert.AreEqual(1, player.Inventory.BonesCount);
            Assert.IsTrue(player.Journal.HasDiscovered("trex-femur"));

            RewardOutcome potteryOutcome = dispatcher.Dispatch(pottery, player);
            Assert.IsTrue(potteryOutcome.IsNewJournalDiscovery);
            Assert.IsTrue(potteryOutcome.ShouldShowDiscoveryModal);
            Assert.AreEqual(15, potteryOutcome.GemsAwarded);
            Assert.AreEqual(15, player.Inventory.GemsBalance);

            // Repeat discovery keeps discovery count incrementing and returns IsNewJournalDiscovery = false.
            RewardOutcome repeatOutcome = dispatcher.Dispatch(bone, player);
            Assert.IsFalse(repeatOutcome.IsNewJournalDiscovery);
            Assert.AreEqual(2, player.Journal.GetDiscoveryCount("trex-femur"));
        }

        [Test]
        public void Dispatch_RelicWithZeroGemRange_StillAwardsAtLeastOneGem()
        {
            var dispatcher = ArtifactRewardDispatcher.CreateDefault(new FixedRandomProvider(0));
            var player = new PlayerState();
            var gem = new ArtifactDefinition("gem-jade", ArtifactType.Relic, "Jade", "Green gem");

            RewardOutcome outcome = dispatcher.Dispatch(gem, player);

            Assert.IsFalse(outcome.ShouldShowDiscoveryModal);
            Assert.AreEqual(1, outcome.GemsAwarded);
            Assert.AreEqual(1, player.Inventory.GemsBalance);
            Assert.IsTrue(player.Journal.HasDiscovered("gem-jade"));
        }

        [Test]
        public void Dispatch_UnregisteredType_ThrowsInvalidOperationException()
        {
            var dispatcher = new ArtifactRewardDispatcher(
                new IArtifactRewardHandler[] { new RelicRewardHandler() },
                new FixedRandomProvider(10));
            var player = new PlayerState();
            var bone = new ArtifactDefinition("trex-skull", ArtifactType.Bone, "Skull", "Fossil skull");

            Assert.Throws<InvalidOperationException>(() => dispatcher.Dispatch(bone, player));
        }
    }
}

