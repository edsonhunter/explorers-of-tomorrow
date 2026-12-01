using ExplorersOfTomorrow.Domain.Grid;
using ExplorersOfTomorrow.Presentation.Common;
using ExplorersOfTomorrow.Presentation.Input;
using NUnit.Framework;
using UnityEngine;

namespace ExplorersOfTomorrow.Tests.EditMode.Presentation
{
    [TestFixture]
    public sealed class JoystickMathTests
    {
        [Test]
        public void EvaluateKnobOffset_ClampsToMaxRadiusAndHandlesNonPositiveRadius()
        {
            Assert.AreEqual(Vector2.zero, JoystickMath.EvaluateKnobOffset(new Vector2(20f, 30f), 0f));
            Assert.AreEqual(new Vector2(15f, -20f), JoystickMath.EvaluateKnobOffset(new Vector2(15f, -20f), 50f));

            Vector2 clamped = JoystickMath.EvaluateKnobOffset(new Vector2(100f, 100f), 50f);
            Assert.AreEqual(50f, clamped.magnitude, 0.001f);
            Assert.AreEqual(clamped.x, clamped.y, 0.001f);
        }

        [Test]
        public void NormalizeOffset_RespectsDeadzoneAndClampsToUnitMagnitude()
        {
            Assert.AreEqual(Vector2.zero, JoystickMath.NormalizeOffset(new Vector2(5f, 5f), 50f, deadzone: 0.2f));
            Assert.AreEqual(Vector2.zero, JoystickMath.NormalizeOffset(new Vector2(10f, 0f), 0f, deadzone: 0.2f));

            Vector2 halfRight = JoystickMath.NormalizeOffset(new Vector2(25f, 0f), 50f, deadzone: 0.2f);
            Assert.AreEqual(0.5f, halfRight.x, 0.001f);
            Assert.AreEqual(0f, halfRight.y, 0.001f);

            Vector2 fullDiag = JoystickMath.NormalizeOffset(new Vector2(50f, 50f), 50f, deadzone: 0.2f);
            Assert.AreEqual(1f, fullDiag.magnitude, 0.001f);
        }

        [Test]
        public void NormalizeOffset_IntegratesCleanlyWithGridCoordConverter()
        {
            Vector2 normalized = JoystickMath.NormalizeOffset(new Vector2(0f, 40f), 50f, deadzone: 0.2f);
            Assert.IsTrue(GridCoordConverter.TryGetDirection(normalized, out GridDirection up, 0.35f));
            Assert.AreEqual(GridDirection.Up, up);

            Vector2 leftPush = JoystickMath.NormalizeOffset(new Vector2(-45f, 10f), 50f, deadzone: 0.2f);
            Assert.IsTrue(GridCoordConverter.TryGetDirection(leftPush, out GridDirection left, 0.35f));
            Assert.AreEqual(GridDirection.Left, left);
        }
    }
}

