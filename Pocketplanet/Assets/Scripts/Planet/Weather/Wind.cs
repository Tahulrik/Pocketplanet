using UnityEngine;

namespace PocketPlanet.Planet
{
    // One breeze for the whole planet. Gusts travel along the rim, so neighbouring trees and flags move together.
    public static class Wind
    {
        const float GustSpeed = 0.5f;
        const float GustsPerUnit = 0.6f;
        const float SwaySpeed = 1.9f;
        const float SwayPerUnit = 1.7f;

        // 0 is calm, 1 is the peak of a gust.
        public static float Gust(float arc, float time) =>
            0.5f + 0.5f * Mathf.Sin(arc * GustsPerUnit - time * GustSpeed);

        // How far something bends downwind, from slightly upwind (-0.1) to fully downwind (1).
        public static float Lean(float arc, float time)
        {
            var sway = Mathf.Sin(time * SwaySpeed - arc * SwayPerUnit);
            return (0.3f + 0.7f * Gust(arc, time)) * (0.45f + 0.55f * sway);
        }

        // Tall, narrow trees bend more than low, wide bushes.
        public static float FlexDegrees(Vector2 size) =>
            size.x <= 0f ? 0f : 5.5f * Mathf.Clamp(size.y / size.x - 0.2f, 0.25f, 1f);
    }
}
