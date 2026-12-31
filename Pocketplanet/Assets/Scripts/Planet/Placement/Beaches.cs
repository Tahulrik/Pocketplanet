using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    // Stretches of land that end at the waterline of a sea. Narrow puddles don't make a beach.
    public static class Beaches
    {
        const float NarrowestSea = 1f;
        const float ReachFromWater = 0.6f;

        // The beaches of this width that an arc lies on or just in front of, the closest shore first.
        public static IEnumerable<ArcRange> Near(SurfaceProfile profile, float arc, float width)
        {
            var left = ShoreFrom(profile, arc, width, -1);
            var right = ShoreFrom(profile, arc, width, 1);
            if (left.HasValue && (!right.HasValue || left.Value.Distance <= right.Value.Distance))
                (left, right) = (right, left);
            if (right.HasValue)
                yield return right.Value.Beach;
            if (left.HasValue)
                yield return left.Value.Beach;
        }

        // 1 when the sea starts where the range ends, -1 when it lies before its start, 0 without a sea.
        public static int SeaSide(SurfaceProfile profile, ArcRange range)
        {
            var half = (range.Length + profile.Spacing) / 2f;
            foreach (var side in new[] { 1, -1 })
                if (IsSea(profile, profile.IndexOf(range.Center + side * half), side))
                    return side;
            return 0;
        }

        static (ArcRange Beach, float Distance)? ShoreFrom(SurfaceProfile profile, float arc, float width, int direction)
        {
            var start = profile.IndexOf(arc);
            var fromWater = IsWater(profile, start);
            var steps = Mathf.FloorToInt((fromWater ? ReachFromWater : width) / profile.Spacing);
            for (int step = 1; step <= steps; step++)
            {
                var index = start + direction * step;
                if (IsWater(profile, index) == fromWater)
                    continue;
                var seaward = fromWater ? -direction : direction;
                if (!IsSea(profile, fromWater ? index - direction : index, seaward))
                    return null;
                var waterline = (direction > 0 ? index : index + 1) * profile.Spacing;
                return (ArcRange.Centered(waterline - seaward * width / 2f, width, profile.Circumference), step * profile.Spacing);
            }
            return null;
        }

        static bool IsSea(SurfaceProfile profile, int first, int direction)
        {
            var count = Mathf.CeilToInt(NarrowestSea / profile.Spacing);
            for (int step = 0; step < count; step++)
                if (!IsWater(profile, first + direction * step))
                    return false;
            return true;
        }

        static bool IsWater(SurfaceProfile profile, int index)
        {
            var count = profile.SampleCount;
            return profile.SampleAtIndex((index % count + count) % count).Terrain == TerrainKind.Water;
        }
    }
}
