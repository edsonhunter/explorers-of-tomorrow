using System;
using ExplorersOfTomorrow.Domain.Grid;
using NUnit.Framework;

namespace ExplorersOfTomorrow.Tests.EditMode.Domain
{
    [TestFixture]
    public sealed class GridCoordTests
    {
        [Test]
        public void Step_MovesInExpectedGridDirections()
        {
            var origin = new GridCoord(3, 4);

            Assert.AreEqual(new GridCoord(3, 3), origin.Step(GridDirection.Up));
            Assert.AreEqual(new GridCoord(3, 5), origin.Step(GridDirection.Down));
            Assert.AreEqual(new GridCoord(2, 4), origin.Step(GridDirection.Left));
            Assert.AreEqual(new GridCoord(4, 4), origin.Step(GridDirection.Right));
        }

        [Test]
        public void Step_InvalidDirection_ThrowsArgumentOutOfRangeException()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => GridCoord.Zero.Step((GridDirection)99));
        }

        [Test]
        public void EqualityAndOperators_WorkAsValueType()
        {
            var a = new GridCoord(2, 5);
            var b = new GridCoord(2, 5);
            var c = new GridCoord(5, 2);

            Assert.IsTrue(a == b);
            Assert.IsTrue(a != c);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
            Assert.AreEqual(new GridCoord(7, 7), a + c);
            Assert.AreEqual(new GridCoord(-3, 3), a - c);
            Assert.AreEqual("(2, 5)", a.ToString());
        }

        [Test]
        public void ManhattanDistance_ComputesSumOfAxisDeltas()
        {
            var from = new GridCoord(1, 2);
            var to = new GridCoord(4, 6);

            Assert.AreEqual(7, from.ManhattanDistance(to));
            Assert.AreEqual(0, from.ManhattanDistance(from));
        }
    }
}

