using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>A small volcano on the rim. FirstDoom is how bad the mood must get before it breaks through.</summary>
    public readonly struct Vent
    {
        const float DoomToFullHeight = 0.3f;

        Vent(float arc, float height, float firstDoom, int seed)
        {
            Arc = arc;
            Height = height;
            FirstDoom = firstDoom;
            Seed = seed;
        }

        public float Arc { get; }
        public float Height { get; }
        public float Width => Height * 1.5f;
        public float FirstDoom { get; }
        public int Seed { get; }

        public float Risen(float doom) => Mathf.Clamp01((doom - FirstDoom) / DoomToFullHeight);

        public static List<Vent> Scatter(SurfaceProfile profile, int seed)
        {
            var random = new System.Random(seed);
            var vents = new List<Vent>();
            for (float arc = 0f; arc < profile.Circumference; arc += Between(random, 0.5f, 1.3f))
                if (profile.SampleAt(arc).Terrain == TerrainKind.Land)
                    vents.Add(new Vent(arc, Between(random, 0.16f, 0.46f), Between(random, 0.4f, 0.75f), random.Next(1000)));
            return vents;
        }

        static float Between(System.Random random, float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());
    }
}
