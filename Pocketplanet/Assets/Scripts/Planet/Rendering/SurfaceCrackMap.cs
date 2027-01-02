using System;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>The cracks of the underground where they reach dry land, as one byte a texel: how early lava shows there.</summary>
    public static class SurfaceCrackMap
    {
        // The land withers for a while before the lava from below gets through.
        const float Delay = 0.1f;

        // Distances from the rim. Deeper cracks would cover the whole planet when it is seen from afar.
        const float FadeFrom = 0.8f;
        const float FadeTo = 2f;

        public static byte[] Trace(SubsoilPattern below, float planetRadius, Func<Vector2, bool> isLand)
        {
            int size = below.Size;
            var map = new byte[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    if (below[x, y].Lava <= 0f)
                        continue;
                    var position = (new Vector2(x + 0.5f, y + 0.5f) / size * 2f - Vector2.one) * planetRadius;
                    float lava = below[x, y].Lava - Delay - Mathf.InverseLerp(FadeFrom, FadeTo, planetRadius - position.magnitude);
                    if (lava > 0f && isLand(position))
                        map[y * size + x] = (byte)Mathf.RoundToInt(lava * 255f);
                }
            return map;
        }
    }
}
