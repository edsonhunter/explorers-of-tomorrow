using System;
using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Domain
{
    [TestFixture]
    public sealed class TileTests
    {
        private static ArtifactDefinition CreateBone()
        {
            return new ArtifactDefinition("bone-skull", ArtifactType.Bone, "Skull", "Fossil skull", "trex");
        }

        [Test]
        public void SetType_SwitchingFromDigToNormalOrWall_ResetsCanDigAndPassability()
        {
            var tile = new Tile(GridCoord.Zero, TileType.Prize);
            tile.BuryArtifact(CreateBone());

            Assert.IsTrue(tile.CanDig);
            Assert.IsTrue(tile.IsPassable);
            Assert.IsTrue(tile.HasBuriedArtifact);

            tile.SetType(TileType.Normal);
            Assert.IsFalse(tile.CanDig);
            Assert.IsTrue(tile.IsPassable);
            Assert.IsFalse(tile.HasBuriedArtifact);

            tile.SetType(TileType.Wall);
            Assert.IsFalse(tile.CanDig);
            Assert.IsFalse(tile.IsPassable);

            tile.SetType(TileType.None);
            Assert.IsFalse(tile.CanDig);
            Assert.IsFalse(tile.IsPassable);
        }

        [Test]
        public void Dig_SingleLayerEmptyTile_MarksDugAndRejectsRepeatDig()
        {
            var tile = new Tile(new GridCoord(1, 1), TileType.Dig);

            DigResult first = tile.Dig();
            Assert.IsTrue(first.WasDug);
            Assert.IsTrue(first.IsTileCompleted);
            Assert.IsFalse(first.FoundArtifact);
            Assert.IsTrue(tile.IsDug);
            Assert.IsFalse(tile.CanDig);

            DigResult second = tile.Dig();
            Assert.IsFalse(second.WasDug);
            Assert.IsFalse(second.IsTileCompleted);
        }

        [Test]
        public void Dig_MultiLayerTileWithArtifact_UnearthsOnlyOnFinalLayer()
        {
            var bone = CreateBone();
            var tile = new Tile(new GridCoord(2, 2), TileType.Prize, digLayers: 2);
            tile.BuryArtifact(bone);

            DigResult firstHit = tile.Dig();
            Assert.IsTrue(firstHit.WasDug);
            Assert.IsFalse(firstHit.IsTileCompleted);
            Assert.AreEqual(1, firstHit.RemainingDigLayers);
            Assert.IsFalse(firstHit.FoundArtifact);
            Assert.IsTrue(tile.CanDig);
            Assert.IsTrue(tile.HasBuriedArtifact);

            DigResult secondHit = tile.Dig();
            Assert.IsTrue(secondHit.WasDug);
            Assert.IsTrue(secondHit.IsTileCompleted);
            Assert.IsTrue(secondHit.FoundArtifact);
            Assert.AreSame(bone, secondHit.UnearthedArtifact);
            Assert.IsFalse(tile.CanDig);
            Assert.IsFalse(tile.HasBuriedArtifact);
            Assert.IsTrue(tile.HasUnearthedArtifact);
        }

        [Test]
        public void BuryArtifact_InvalidTargetOrDuplicate_ThrowsInvalidOperationException()
        {
            var bone = CreateBone();
            var wallTile = new Tile(GridCoord.Zero, TileType.Wall);
            Assert.Throws<InvalidOperationException>(() => wallTile.BuryArtifact(bone));

            var prizeTile = new Tile(GridCoord.Zero, TileType.Prize);
            prizeTile.BuryArtifact(bone);
            Assert.Throws<InvalidOperationException>(() => prizeTile.BuryArtifact(bone));
        }
    }
}

