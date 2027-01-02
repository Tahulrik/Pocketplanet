using UnityEngine;

namespace PocketPlanet.Planet
{
    // The stretches of water between continents. Narrow puddles are not a sea.
    public static class Seas
    {
        const float Narrowest = 1f;
        const float ReachFromShore = 0.6f;
        // Keeps rounding from making a sea touch what stands on its shore.
        const float Inset = 0.01f;

        // The sea an arc lies in, or just beside, from shore to shore.
        public static ArcRange? Near(SurfaceProfile profile, float arc)
        {
            var start = profile.IndexOf(arc);
            var steps = Mathf.FloorToInt(ReachFromShore / profile.Spacing);
            for (int step = 0; step <= steps; step++)
                foreach (var index in new[] { start + step, start - step })
                    if (IsWater(profile, index) && Around(profile, index) is { } sea)
                        return sea;
            return null;
        }

        // What a bridge needs for itself. A building on the shore may lean over the water by up to half a sample.
        public static ArcRange ClearOfShores(SurfaceProfile profile, ArcRange sea) =>
            ArcRange.Centered(sea.Center, sea.Length + 2f * Inset - profile.Spacing, profile.Circumference);

        static ArcRange? Around(SurfaceProfile profile, int index)
        {
            int before = RunFrom(profile, index, -1);
            int after = RunFrom(profile, index, 1);
            int count = before + after + 1;
            if (count >= profile.SampleCount || count * profile.Spacing < Narrowest)
                return null;
            return new ArcRange((index - before) * profile.Spacing + Inset, count * profile.Spacing - 2f * Inset, profile.Circumference);
        }

        static int RunFrom(SurfaceProfile profile, int index, int direction)
        {
            int count = 0;
            while (count < profile.SampleCount && IsWater(profile, index + direction * (count + 1)))
                count++;
            return count;
        }

        static bool IsWater(SurfaceProfile profile, int index)
        {
            var count = profile.SampleCount;
            return profile.SampleAtIndex((index % count + count) % count).Terrain == TerrainKind.Water;
        }
    }
}
