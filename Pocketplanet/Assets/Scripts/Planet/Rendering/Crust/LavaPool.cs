using System;
using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>A lake of lava on the planet's face that wells up in the middle and spreads as the mood drops.</summary>
    public readonly struct LavaPool
    {
        const int Attempts = 220;
        const int Most = 26;
        const float Gap = 0.5f;
        const float ShareOfRadius = 0.88f;

        LavaPool(Vector2 center, float radius, float earliness)
        {
            Center = center;
            Radius = radius;
            Earliness = earliness;
        }

        public Vector2 Center { get; }
        public float Radius { get; }
        public float Earliness { get; }

        internal float LavaAt(Vector2 position)
        {
            float share = (position - Center).sqrMagnitude / (Radius * Radius);
            return share >= 1f ? 0f : Earliness * (1f - share);
        }

        internal static List<LavaPool> Scatter(float planetRadius, Func<Vector2, CrustGround> groundAt, int seed)
        {
            var random = new System.Random(seed);
            var pools = new List<LavaPool>();
            for (int attempt = 0; attempt < Attempts && pools.Count < Most; attempt++)
            {
                float angle = Between(random, 0f, 2f * Mathf.PI);
                float distance = Mathf.Sqrt((float)random.NextDouble()) * planetRadius * ShareOfRadius;
                var pool = new LavaPool(new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance,
                    Between(random, 0.4f, 1f), Between(random, 0.4f, 0.72f));
                if (groundAt(pool.Center) == CrustGround.Land && pool.IsApartFrom(pools))
                    pools.Add(pool);
            }
            return pools;
        }

        bool IsApartFrom(List<LavaPool> others)
        {
            foreach (var other in others)
                if (Vector2.Distance(Center, other.Center) < Radius + other.Radius + Gap)
                    return false;
            return true;
        }

        static float Between(System.Random random, float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());
    }
}
