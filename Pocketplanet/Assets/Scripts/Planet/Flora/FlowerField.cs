using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    public readonly struct Flower
    {
        public Flower(float arc, float height, int color)
        {
            Arc = arc;
            Height = height;
            Color = color;
        }

        public float Arc { get; }
        public float Height { get; }
        public int Color { get; }
    }

    public static class FlowerField
    {
        public const float FirstMood = 0.1f;
        const float BloomDistance = 0.8f;
        const string FertileTag = "Fertile";

        public static List<Flower> Scatter(SurfaceProfile profile, BiomeTable biomes, int seed, int colors)
        {
            var random = new System.Random(seed);
            var flowers = new List<Flower>();
            for (float arc = 0; arc < profile.Circumference; arc += Range(random, 0.1f, 0.26f))
                if (biomes[profile.BiomeAt(arc)].HasTag(FertileTag))
                    flowers.Add(new Flower(arc, Range(random, 0.14f, 0.27f), random.Next(colors)));
            return flowers;
        }

        // How far a flower has opened: they spread out from the buildings until they meet on the far side.
        public static float Bloom(float distanceToBuilding, float mood, float circumference)
        {
            if (mood < FirstMood)
                return 0f;
            float reach = Mathf.Lerp(0f, circumference / 2f + BloomDistance, Mathf.InverseLerp(FirstMood, 1f, mood));
            return Mathf.Clamp01((reach - distanceToBuilding) / BloomDistance);
        }

        static float Range(System.Random random, float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
    }
}
