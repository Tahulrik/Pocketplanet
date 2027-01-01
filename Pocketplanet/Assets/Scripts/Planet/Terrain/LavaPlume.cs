using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Draws the smoke and embers above a crater. Where each one is depends only on the time.</summary>
    internal static class LavaPlume
    {
        const int MostPuffs = 12;
        const int MostEmbers = 16;
        const float SmokeSeconds = 7f;
        const float EmberSeconds = 2.4f;
        static readonly Color Ash = new Color(0.30f, 0.26f, 0.28f);
        static readonly Color LitAsh = new Color(0.62f, 0.27f, 0.14f);
        static readonly Color Hot = new Color(1f, 0.72f, 0.2f);
        static readonly Color Cooling = new Color(0.85f, 0.18f, 0.02f);

        internal static void Smoke(EffectMesh mesh, Vector2 origin, Vector2 up, float width, float strength, int seed, Color tint)
        {
            int count = Mathf.CeilToInt(MostPuffs * strength);
            for (int i = 0; i < count; i++)
            {
                float luck = Share(seed + i * 13);
                float life = Mathf.Repeat(Time.time / SmokeSeconds + (i + 0.5f * luck) / count, 1f);
                float side = (luck - 0.5f) * width * (0.5f + life) + life * life * 0.5f;
                float size = width * Mathf.Lerp(0.28f, 0.62f, life) * (0.8f + 0.4f * luck);
                var color = Color.Lerp(LitAsh, Ash, life * 5f) * tint;
                color.a = 0.8f * (1f - life) * Mathf.Clamp01(life * 10f);
                Square(mesh, origin + up * (life * (1.1f + strength)) + Right(up) * side, up, size, color);
            }
        }

        internal static void Embers(EffectMesh mesh, Vector2 origin, Vector2 up, float width, float strength, int seed, Color tint)
        {
            int count = Mathf.CeilToInt(MostEmbers * strength);
            for (int i = 0; i < count; i++)
            {
                float luck = Share(seed + i * 17);
                float life = Mathf.Repeat(Time.time / EmberSeconds * (0.7f + 0.6f * luck) + luck * 7f, 1f);
                float throwWidth = (Share(seed + i * 31) - 0.5f) * width * (0.6f + 2.4f * life);
                float height = (0.5f + luck) * (0.6f + 0.6f * strength) * 4f * life * (1f - 0.75f * life);
                Square(mesh, origin + up * (height * 0.6f) + Right(up) * throwWidth, up, Mathf.Lerp(0.07f, 0.03f, life),
                    Color.Lerp(Hot, Cooling, life) * tint);
            }
        }

        static void Square(EffectMesh mesh, Vector2 center, Vector2 up, float size, Color color)
        {
            var y = up * (size * 0.5f);
            var x = Right(y);
            mesh.Quad(center - x - y, center + x - y, center + x + y, center - x + y, color);
        }

        static Vector2 Right(Vector2 up) => new Vector2(up.y, -up.x);

        static float Share(int seed) => Mathf.Repeat(Mathf.Sin(seed * 12.9898f) * 43758.5453f, 1f);
    }
}
