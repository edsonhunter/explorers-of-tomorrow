using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Presentation.Common;
using NUnit.Framework;
using UnityEngine;

namespace ExplorersOfTomorrow.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class GridCoordConverterTests
    {
        [Test]
        public void GridToWorld_EvenAndOddDimensions_CentersAroundOrigin()
        {
            Assert.AreEqual(new Vector3(-8f, 8f, 0f), GridCoordConverter.GridToWorld(new GridCoord(0, 0), 16, 16));
            Assert.AreEqual(new Vector3(0f, 0f, 0f), GridCoordConverter.GridToWorld(new GridCoord(8, 8), 16, 16));
            Assert.AreEqual(new Vector3(-2f, 2f, 0f), GridCoordConverter.GridToWorld(new GridCoord(0, 0), 5, 5));
            Assert.AreEqual(new Vector3(2f, -2f, 0f), GridCoordConverter.GridToWorld(new GridCoord(4, 4), 5, 5));
        }

        [Test]
        public void ComputeBoardWorldBounds_CoversAllTileCentersAndPadding()
        {
            Bounds bounds = GridCoordConverter.ComputeBoardWorldBounds(4, 4, padding: 0.5f);

            // 4x4 grid has x in [-2..1] and y in [-1..2] -> padded x in [-2.5..1.5], y in [-1.5..2.5].
            Assert.AreEqual(new Vector3(-0.5f, 0.5f, 0f), bounds.center);
            Assert.AreEqual(new Vector3(4f, 4f, 0f), bounds.size);
        }

        [Test]
        public void TryGetDirection_RespectsDeadzoneAndSelectsDominantAxis()
        {
            Assert.IsFalse(GridCoordConverter.TryGetDirection(new Vector2(0.49f, -0.49f), out _));

            Assert.IsTrue(GridCoordConverter.TryGetDirection(new Vector2(0.8f, 0.2f), out GridDirection right));
            Assert.AreEqual(GridDirection.Right, right);

            Assert.IsTrue(GridCoordConverter.TryGetDirection(new Vector2(-0.7f, 0.3f), out GridDirection left));
            Assert.AreEqual(GridDirection.Left, left);

            Assert.IsTrue(GridCoordConverter.TryGetDirection(new Vector2(0.1f, 0.9f), out GridDirection up));
            Assert.AreEqual(GridDirection.Up, up);

            Assert.IsTrue(GridCoordConverter.TryGetDirection(new Vector2(-0.2f, -0.6f), out GridDirection down));
            Assert.AreEqual(GridDirection.Down, down);
        }
    }
}

