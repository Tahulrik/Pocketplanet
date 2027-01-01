using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Carves branching cracks from deep in the planet up towards the street.</summary>
    internal sealed class SubsoilCracks
    {
        const float EarliestLava = .85f;
        const float LatestLava = .08f;
        const float LavaAtCore = .95f;
        const float LavaLostOnTheWayUp = .5f;
        const float SideFalloff = .24f;
        const int HalfWidth = 3;
        const float BranchChance = .022f;
        const float BranchTurn = 1.1f;
        const float BranchLoss = .12f;
        const int MaxGenerations = 3;
        const float Wobble = .5f;
        const float Straighten = .06f;

        // Distance from the planet's centre as a share of its radius, and how many cracks start there.
        static readonly (float Distance, int Count)[] Origins = { (.08f, 9), (.45f, 12), (.66f, 15), (.8f, 15) };

        readonly SubsoilPattern pattern;
        readonly System.Random random;

        internal SubsoilCracks(SubsoilPattern pattern, System.Random random)
        {
            this.pattern = pattern;
            this.random = random;
        }

        internal void Carve()
        {
            foreach (var (distance, count) in Origins)
                for (int i = 0; i < count; i++)
                {
                    float angle = (i + Between(-.35f, .35f)) / count * Mathf.PI * 2f;
                    var outward = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    var start = (Vector2.one + outward * distance) * pattern.Radius;
                    Run(start, angle + Between(-.5f, .5f), Between(-.15f, .32f), Between(.25f, .7f) * pattern.Radius, 0);
                }
        }

        void Run(Vector2 position, float heading, float eagerness, float length, int generation)
        {
            for (float walked = 0f; walked < length; walked++)
            {
                var fromCore = position - Vector2.one * pattern.Radius;
                float distance = fromCore.magnitude / pattern.Radius;
                if (distance >= 1f)
                    return;
                float taper = Mathf.InverseLerp(.7f, 1f, walked / length) * .35f;
                float lava = LavaAtCore - LavaLostOnTheWayUp * distance * distance * distance + eagerness - taper;
                Stamp(position, Mathf.Clamp(lava, LatestLava, EarliestLava));
                float outward = Mathf.Atan2(fromCore.y, fromCore.x);
                heading += Between(-Wobble, Wobble) + Mathf.Sin(outward - heading) * Straighten;
                position += new Vector2(Mathf.Cos(heading), Mathf.Sin(heading));
                if (generation < MaxGenerations && random.NextDouble() < BranchChance)
                    Run(position, heading + (random.Next(2) == 0 ? BranchTurn : -BranchTurn),
                        eagerness - BranchLoss, (length - walked) * .6f, generation + 1);
            }
        }

        void Stamp(Vector2 position, float lava)
        {
            int x = Mathf.FloorToInt(position.x), y = Mathf.FloorToInt(position.y);
            for (int dy = -HalfWidth; dy <= HalfWidth; dy++)
                for (int dx = -HalfWidth; dx <= HalfWidth; dx++)
                    pattern.Crack(x + dx, y + dy, lava - (Mathf.Abs(dx) + Mathf.Abs(dy)) * SideFalloff);
        }

        float Between(float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());
    }
}
