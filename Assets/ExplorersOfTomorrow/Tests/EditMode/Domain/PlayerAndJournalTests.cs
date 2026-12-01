using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Domain.Player;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Domain
{
    [TestFixture]
    public sealed class PlayerAndJournalTests
    {
        [Test]
        public void PlayerInventory_RejectsNonPositiveSpendAndNegativeAdditions()
        {
            var inventory = new PlayerInventory(initialGems: 50);

            Assert.IsFalse(inventory.TrySpendGems(0));
            Assert.IsFalse(inventory.TrySpendGems(-25));
            Assert.IsFalse(inventory.TrySpendGems(51));
            Assert.AreEqual(50, inventory.GemsBalance);

            Assert.IsTrue(inventory.TrySpendGems(30));
            Assert.AreEqual(20, inventory.GemsBalance);

            Assert.Throws<ArgumentOutOfRangeException>(() => inventory.AddGems(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => inventory.AddBones(-1));
        }

        [Test]
        public void JournalProgress_RecordsNewAndRepeatDiscoveriesAndSnapshots()
        {
            var journal = new JournalProgress();

            Assert.AreEqual(0, journal.DiscoveredCount);
            Assert.IsTrue(journal.RecordDiscovery("trex-femur"));
            Assert.IsFalse(journal.RecordDiscovery("trex-femur"));
            Assert.IsTrue(journal.HasDiscovered("trex-femur"));
            Assert.AreEqual(1, journal.DiscoveredCount);
            Assert.AreEqual(2, journal.GetDiscoveryCount("trex-femur"));
            Assert.AreEqual(0, journal.GetDiscoveryCount("missing-id"));

            var restored = new JournalProgress(journal.SnapshotCounts());
            Assert.AreEqual(2, restored.GetDiscoveryCount("trex-femur"));
            Assert.IsTrue(restored.HasDiscovered("trex-femur"));
        }

        [Test]
        public void PlayerState_InitializedNonNullAndEnforcesActionLock()
        {
            var player = new PlayerState();

            Assert.IsNotNull(player.Inventory);
            Assert.IsNotNull(player.Journal);
            Assert.IsFalse(player.IsBusy);

            Assert.IsTrue(player.TryBeginMove(new GridCoord(1, 0), GridDirection.Right));
            Assert.IsTrue(player.IsBusy);
            Assert.AreEqual(new GridCoord(1, 0), player.Position);
            Assert.AreEqual(GridDirection.Right, player.Facing);

            // Second action is blocked while busy.
            Assert.IsFalse(player.TryBeginDig());

            player.CompleteAction();
            Assert.IsFalse(player.IsBusy);

            Assert.IsTrue(player.TryBeginDig());
            Assert.AreEqual(PlayerActionState.Digging, player.ActionState);
            player.CompleteAction();
            Assert.AreEqual(PlayerActionState.Idle, player.ActionState);
        }
    }
}

