using ExplorersOfTomorrow.Domain.Artifacts;
using ExplorersOfTomorrow.Domain.Board;
using ExplorersOfTomorrow.Domain.Grid;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Domain
{
    [TestFixture]
    public sealed class BoardGridTests
    {
        [Test]
        public void IsInBoundsAndCanMoveTo_IncludeZeroEdgesAndMaxEdges()
        {
            var grid = new BoardGrid(4, 3, TileType.Normal);

            Assert.IsTrue(grid.IsInBounds(new GridCoord(0, 0)));
            Assert.IsTrue(grid.IsInBounds(new GridCoord(3, 2)));
            Assert.IsTrue(grid.CanMoveTo(new GridCoord(0, 0)));
            Assert.IsTrue(grid.CanMoveTo(new GridCoord(3, 2)));

            Assert.IsFalse(grid.IsInBounds(new GridCoord(-1, 0)));
            Assert.IsFalse(grid.IsInBounds(new GridCoord(0, -1)));
            Assert.IsFalse(grid.IsInBounds(new GridCoord(4, 0)));
            Assert.IsFalse(grid.IsInBounds(new GridCoord(0, 3)));
            Assert.IsFalse(grid.CanMoveTo(new GridCoord(-1, 0)));
        }

        [Test]
        public void GetNeighbors_ReturnsExactAdjacentTilesIncludingRightAndBottomEdges()
        {
            var grid = new BoardGrid(3, 3, TileType.Normal);

            Assert.AreEqual(2, grid.GetNeighbors(new GridCoord(0, 0)).Count);
            Assert.AreEqual(3, grid.GetNeighbors(new GridCoord(2, 1)).Count);
            Assert.AreEqual(2, grid.GetNeighbors(new GridCoord(2, 2)).Count);
            Assert.AreEqual(4, grid.GetNeighbors(new GridCoord(1, 1)).Count);
        }

        [Test]
        public void TryFindDefaultSpawn_PrefersDigOrPrize_FallsBackToNormal_FailsOnAllWalls()
        {
            var allWalls = new BoardGrid(2, 2, TileType.Wall);
            Assert.IsFalse(allWalls.TryFindDefaultSpawn(out _));

            var normalOnly = new BoardGrid(2, 2, TileType.Normal);
            Assert.IsTrue(normalOnly.TryFindDefaultSpawn(out GridCoord normalSpawn));
            Assert.AreEqual(new GridCoord(0, 0), normalSpawn);

            normalOnly.GetTile(new GridCoord(1, 1)).SetType(TileType.Dig);
            Assert.IsTrue(normalOnly.TryFindDefaultSpawn(out GridCoord digSpawn));
            Assert.AreEqual(new GridCoord(1, 1), digSpawn);
        }

        [Test]
        public void Validate_DetectsUnreachablePrizeAndMissingPrizesAndPassesValidLayout()
        {
            var grid = new BoardGrid(3, 3, TileType.Normal);
            Assert.IsFalse(grid.Validate(new GridCoord(0, 0)).IsValid);

            grid.GetTile(new GridCoord(2, 2)).SetType(TileType.Prize);
            Assert.IsTrue(grid.Validate(new GridCoord(0, 0)).IsValid);

            // Seal off (2, 2) with walls at (1, 2) and (2, 1).
            grid.GetTile(new GridCoord(1, 2)).SetType(TileType.Wall);
            grid.GetTile(new GridCoord(2, 1)).SetType(TileType.Wall);

            MapValidationResult blockedResult = grid.Validate(new GridCoord(0, 0));
            Assert.IsFalse(blockedResult.IsValid);
            Assert.AreEqual(1, blockedResult.Issues.Count);
            Assert.AreEqual(MapValidationIssueType.UnreachablePrizeTile, blockedResult.Issues[0].Type);
            Assert.AreEqual(new GridCoord(2, 2), blockedResult.Issues[0].Position);
        }

        [Test]
        public void ArtifactCounters_TrackTotalVersusRemainingAfterDig()
        {
            var grid = new BoardGrid(2, 1, TileType.Prize);
            var boneA = new ArtifactDefinition("bone-a", ArtifactType.Bone, "Bone A", "Desc A");
            var boneB = new ArtifactDefinition("bone-b", ArtifactType.Bone, "Bone B", "Desc B");

            grid.GetTile(new GridCoord(0, 0)).BuryArtifact(boneA);
            grid.GetTile(new GridCoord(1, 0)).BuryArtifact(boneB);

            Assert.AreEqual(2, grid.TotalBuriedArtifacts);
            Assert.AreEqual(2, grid.RemainingBuriedArtifacts);

            grid.GetTile(new GridCoord(0, 0)).Dig();

            Assert.AreEqual(2, grid.TotalBuriedArtifacts);
            Assert.AreEqual(1, grid.RemainingBuriedArtifacts);
        }
    }
}

