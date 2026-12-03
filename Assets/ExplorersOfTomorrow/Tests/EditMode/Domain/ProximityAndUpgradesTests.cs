using System;
using System.Collections.Generic;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Domain.Player;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Domain
{
    [TestFixture]
    public sealed class ProximityAndUpgradesTests
    {
        [Test]
        public void ProximityReading_EvaluatesDistanceBandsAndClearsAfterDig()
        {
            var grid = new BoardGrid(8, 8);
            var artifact = new ArtifactDefinition("trex-skull", ArtifactType.Bone, "Skull", "Desc", "trex");
            Tile prizeTile = grid.GetTile(new GridCoord(5, 2));
            prizeTile.SetType(TileType.Prize, digLayers: 1);
            prizeTile.BuryArtifact(artifact);

            Assert.IsFalse(ProximityReading.Evaluate(null, GridCoord.Zero, 5).HasSignal);
            Assert.IsFalse(ProximityReading.Evaluate(grid, new GridCoord(0, 0), 3).HasSignal);

            ProximityReading cold = ProximityReading.Evaluate(grid, new GridCoord(0, 0), 10);
            Assert.IsTrue(cold.HasSignal);
            Assert.AreEqual(7, cold.NearestDistance);
            Assert.AreEqual(ProximityHeat.Cold, cold.Heat);

            ProximityReading warm = ProximityReading.Evaluate(grid, new GridCoord(3, 2), 3);
            Assert.IsTrue(warm.HasSignal);
            Assert.AreEqual(2, warm.NearestDistance);
            Assert.AreEqual(ProximityHeat.Warm, warm.Heat);

            ProximityReading hot = ProximityReading.Evaluate(grid, new GridCoord(4, 2), 3);
            Assert.IsTrue(hot.HasSignal);
            Assert.AreEqual(1, hot.NearestDistance);
            Assert.AreEqual(ProximityHeat.Hot, hot.Heat);

            ProximityReading onTarget = ProximityReading.Evaluate(grid, new GridCoord(5, 2), 3);
            Assert.IsTrue(onTarget.HasSignal);
            Assert.AreEqual(0, onTarget.NearestDistance);
            Assert.AreEqual(ProximityHeat.OnTarget, onTarget.Heat);

            DigResult dug = prizeTile.Dig();
            Assert.IsTrue(dug.FoundArtifact);
            Assert.IsFalse(ProximityReading.Evaluate(grid, new GridCoord(5, 2), 10).HasSignal);
        }

        [Test]
        public void ToolUpgrades_EnforceBoundsIncrementAndDerivedStats()
        {
            var defaults = new ToolUpgrades();
            Assert.AreEqual(0, defaults.PickaxeLevel);
            Assert.AreEqual(0, defaults.SonarLevel);
            Assert.AreEqual(0, defaults.BootsLevel);
            Assert.AreEqual(1, defaults.DigPower);
            Assert.AreEqual(3, defaults.SonarRange);
            Assert.AreEqual(1.00f, defaults.MoveDurationMultiplier, 0.001f);

            for (int i = 0; i < ToolUpgrades.MaxLevel; i++)
            {
                Assert.IsTrue(defaults.CanUpgrade(UpgradeType.PickaxePower));
                Assert.IsTrue(defaults.TryIncrementLevel(UpgradeType.PickaxePower));
            }

            Assert.IsFalse(defaults.CanUpgrade(UpgradeType.PickaxePower));
            Assert.IsFalse(defaults.TryIncrementLevel(UpgradeType.PickaxePower));
            Assert.AreEqual(4, defaults.DigPower);

            var clamped = new ToolUpgrades(new[]
            {
                new KeyValuePair<UpgradeType, int>(UpgradeType.SonarRange, 99),
                new KeyValuePair<UpgradeType, int>(UpgradeType.BootsSpeed, -4)
            });

            Assert.AreEqual(ToolUpgrades.MaxLevel, clamped.SonarLevel);
            Assert.AreEqual(10, clamped.SonarRange);
            Assert.AreEqual(0, clamped.BootsLevel);
            Assert.AreEqual(1.00f, clamped.MoveDurationMultiplier, 0.001f);
        }

        [Test]
        public void TileDig_RespectsDigPowerAndRejectsNonPositivePower()
        {
            var artifact = new ArtifactDefinition("relic-gem", ArtifactType.Relic, "Gem", "Shiny", string.Empty, 1, 5);
            var tileA = new Tile(new GridCoord(0, 0), TileType.Prize, digLayers: 2);
            tileA.BuryArtifact(artifact);

            DigResult partial = tileA.Dig(digPower: 1);
            Assert.IsTrue(partial.WasDug);
            Assert.IsFalse(partial.IsTileCompleted);
            Assert.AreEqual(1, tileA.RemainingDigLayers);

            var tileB = new Tile(new GridCoord(1, 0), TileType.Prize, digLayers: 2);
            tileB.BuryArtifact(artifact);

            DigResult crushed = tileB.Dig(digPower: 2);
            Assert.IsTrue(crushed.WasDug);
            Assert.IsTrue(crushed.IsTileCompleted);
            Assert.IsTrue(crushed.FoundArtifact);
            Assert.AreEqual(0, tileB.RemainingDigLayers);

            Assert.Throws<ArgumentOutOfRangeException>(() => tileB.Dig(0));
        }
    }
}

