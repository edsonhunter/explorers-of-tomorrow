using UnityEngine;

namespace ExplorersOfTomorrow.Presentation.Input
{
    /// <summary>
    /// Pure helper functions for virtual joystick clamping and deadzone normalization.
    /// </summary>
    public static class JoystickMath
    {
        public static Vector2 EvaluateKnobOffset(Vector2 localPoint, float maxRadius)
        {
            if (maxRadius <= 0f)
            {
                return Vector2.zero;
            }

            return Vector2.ClampMagnitude(localPoint, maxRadius);
        }

        public static Vector2 NormalizeOffset(Vector2 clampedOffset, float maxRadius, float deadzone = 0.2f)
        {
            if (maxRadius <= 0.0001f)
            {
                return Vector2.zero;
            }

            Vector2 normalized = clampedOffset / maxRadius;
            if (normalized.magnitude < deadzone)
            {
                return Vector2.zero;
            }

            return Vector2.ClampMagnitude(normalized, 1f);
        }
    }
}

