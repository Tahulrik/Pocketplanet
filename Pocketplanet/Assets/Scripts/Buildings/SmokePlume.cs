using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    internal sealed class SmokePlume
    {
        struct Puff
        {
            public Vector2 Origin;
            public float Age;
            public float Heat;
            public float Spread;
            public float Drift;
        }

        readonly Puff[] puffs = new Puff[32];
        readonly System.Random random = new();
        float untilNext;
        int count;

        public bool Empty => count == 0;

        public void Emit(float dt, Vector2 source, float spread, float heat, float width)
        {
            untilNext -= dt;
            if (untilNext > 0 || count == puffs.Length)
                return;
            untilNext = Mathf.Lerp(.21f, .045f, spread);
            float offset = (float)random.NextDouble() - .5f;
            puffs[count++] = new Puff
            {
                Origin = source + Vector2.right * (width * spread * offset),
                Heat = heat,
                Spread = spread,
                Drift = (float)random.NextDouble() * .24f
            };
        }

        public void Advance(float dt)
        {
            for (int i = count - 1; i >= 0; i--)
            {
                ref var puff = ref puffs[i];
                puff.Age += dt / 1.7f;
                if (puff.Age >= 1)
                    puff = puffs[--count];
            }
        }

        public void Draw(EffectMesh mesh)
        {
            for (int i = 0; i < count; i++)
                DrawPuff(mesh, puffs[i]);
        }

        static void DrawPuff(EffectMesh mesh, Puff puff)
        {
            float t = puff.Age;
            float size = (.09f + .25f * puff.Spread) * (.5f + t) * puff.Heat;
            var drift = new Vector2(t * (puff.Drift + t * .24f), .58f + .62f * puff.Spread);
            var pos = puff.Origin + drift * t;
            var smoke = Color.Lerp(new Color(.19f, .17f, .24f), new Color(.63f, .66f, .73f), t);
            smoke.a = (.52f + .38f * puff.Spread) * (1f - t);
            mesh.Block(pos, size, size * .5f, smoke);
            mesh.Block(pos - Vector2.up * (size * .34f), size * .66f, size * .19f, smoke);
            smoke.r += .08f;
            smoke.g += .08f;
            smoke.b += .08f;
            mesh.Block(pos + Vector2.up * (size * .37f), size * .7f, size * .25f, smoke);
            float spark = .018f * (1f - t);
            var flutter = new Vector2(Mathf.Sin(t * 12f + puff.Drift * 20f) * size, t * .22f);
            mesh.Block(pos + flutter, spark, spark * 1.45f, new Color(1f, .76f - .5f * t, .19f, 1f - t));
        }
    }
}
