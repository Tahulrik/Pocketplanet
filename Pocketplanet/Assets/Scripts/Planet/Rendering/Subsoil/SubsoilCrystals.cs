using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Plants crystals in the earth and roots under the grass.</summary>
    internal sealed class SubsoilCrystals
    {
        const int ClusterCount = 440;
        const int RootCount = 190;
        const float ShallowestCluster = 8f;
        const float DeepestCluster = .62f;
        const float SideFalloff = .22f;
        const int LongestRoot = 15;

        readonly SubsoilPattern pattern;
        readonly System.Random random;

        internal SubsoilCrystals(SubsoilPattern pattern, System.Random random)
        {
            this.pattern = pattern;
            this.random = random;
        }

        internal void Plant()
        {
            for (int i = 0; i < ClusterCount; i++)
                PlantCluster();
            for (int i = 0; i < RootCount; i++)
                GrowRoot((i + (float)random.NextDouble()) / RootCount * Mathf.PI * 2f);
        }

        void PlantCluster()
        {
            float depth = Between(ShallowestCluster, pattern.Radius * DeepestCluster);
            var center = At(Between(0f, Mathf.PI * 2f), depth);
            float earliness = Between(.25f, .9f);
            int kind = 1 + random.Next(SubsoilPalette.GemCount);
            int gems = random.Next(1, 4);
            for (int i = 0; i < gems; i++)
                PlantGem(center + new Vector2(Between(-4f, 4f), Between(-4f, 4f)), earliness - i * .12f, kind);
        }

        void PlantGem(Vector2 center, float earliness, int kind)
        {
            int x = Mathf.FloorToInt(center.x), y = Mathf.FloorToInt(center.y);
            for (int dy = -2; dy <= 2; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    pattern.Grow(x + dx, y + dy, earliness - (Mathf.Abs(dx) * 1.5f + Mathf.Abs(dy)) * SideFalloff, kind);
        }

        void GrowRoot(float angle)
        {
            int length = random.Next(4, LongestRoot + 1);
            float earliness = Between(.4f, .95f);
            for (int depth = 1; depth <= length; depth++)
            {
                angle += Between(-1f, 1f) / pattern.Radius;
                var position = At(angle, depth);
                pattern.Grow(Mathf.FloorToInt(position.x), Mathf.FloorToInt(position.y),
                    earliness - .3f * depth / length, SubsoilPalette.RootKind);
            }
        }

        Vector2 At(float angle, float depth) =>
            Vector2.one * pattern.Radius + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (pattern.Radius - depth);

        float Between(float low, float high) => Mathf.Lerp(low, high, (float)random.NextDouble());
    }
}
