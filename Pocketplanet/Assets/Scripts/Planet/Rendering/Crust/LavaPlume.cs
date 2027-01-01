using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Draws the embers and smoke above an opening with lava. Where each one is depends only on the time.</summary>
    internal static class LavaPlume
    {
        const float EmberSeconds = 2.2f;
        const float SmokeSeconds = 5f;
        static readonly Color Hot = new Color(1f, 0.72f, 0.2f);
        static readonly Color Cooling = new Color(0.9f, 0.2f, 0.02f, 0.5f);
        static readonly Color Smoke = new Color(0.36f, 0.31f, 0.32f);

        internal static void Embers(EffectMesh mesh, Vector2 origin, Vector2 up, float width, float height, int count, int seed, float time)
        {
            var right = new Vector2(up.y, -up.x);
            for (int i = 0; i < count; i++)
            {
                float luck = Share(seed + i * 17);
                float life = Mathf.Repeat(time / EmberSeconds * (0.7f + 0.6f * luck) + luck * 7f, 1f);
                float side = (Share(seed + i * 31) - 0.5f) * width * (1f + life) + Mathf.Sin(time * 3f + i * 2f) * 0.03f;
                float size = Mathf.Lerp(0.045f, 0.018f, life);
                mesh.Block(origin + up * (life * height * (0.5f + luck)) + right * side, size, size, Color.Lerp(Hot, Cooling, life));
            }
        }

        internal static void Puffs(EffectMesh mesh, Vector2 origin, Vector2 up, float size, float height, int count, int seed, float time)
        {
            var right = new Vector2(up.y, -up.x);
            for (int i = 0; i < count; i++)
            {
                float life = Mathf.Repeat(time / SmokeSeconds + (i + Share(seed)) / count, 1f);
                float side = Mathf.Sin(life * 4f + seed + i) * size * 0.6f;
                var color = Smoke;
                color.a = 0.55f * (1f - life) * Mathf.Clamp01(life * 8f);
                float width = size * (0.5f + life);
                mesh.Block(origin + up * (life * height) + right * side, width, width, color);
            }
        }

        static float Share(int seed) => Mathf.Repeat(Mathf.Sin(seed * 12.9898f) * 43758.5453f, 1f);
    }
}
