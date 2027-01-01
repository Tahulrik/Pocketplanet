using UnityEngine;

namespace PocketPlanet.Planet
{
    internal static class Snowflake
    {
        public const float FallSpeed = 1.1f;
        public const float MeltSeconds = 0.8f;
        const float Sway = 0.07f;
        const float SwaySpeed = 2.2f;
        const float SwayVariety = 40f;
        static readonly Vector2 Size = new Vector2(0.03f, 0.055f);
        static readonly Color Tint = new Color(0.97f, 0.99f, 1f, 0.95f);

        public static void Draw(EffectMesh mesh, Vector2 position, Vector2 right, float secondsFallen, float melted,
            float depth, float intensity)
        {
            float drift = Sway * Mathf.Sin(secondsFallen * SwaySpeed + depth * SwayVariety);
            float size = Mathf.Lerp(Size.x, Size.y, depth) * (1f - melted);
            var color = Tint;
            color.a *= intensity * (1f - melted) * (.6f + .4f * depth);
            mesh.Block(position + right * drift, size, size, color);
        }
    }
}
