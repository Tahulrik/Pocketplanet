using UnityEngine;

namespace PocketPlanet.Planet
{
    internal sealed class CloudProfile
    {
        readonly EffectMesh mesh;
        readonly CloudShape shape;
        readonly Color tint;
        readonly float radius;
        readonly float step;
        readonly Vector2[] rays;
        readonly float[] scales;
        bool mature;

        public float Bottom => -2f * step;

        public CloudProfile(EffectMesh mesh, CloudShape shape, float radius, Color tint)
        {
            this.mesh = mesh;
            this.shape = shape;
            this.radius = radius;
            this.tint = tint;
            scales = new float[shape.Puffs.Count];
            int columns = 30 + (scales.Length - 1) * 16;
            step = shape.Width / columns;
            rays = new Vector2[columns + 1];
            for (int i = 0; i <= columns; i++)
            {
                float angle = (i * step - shape.Width / 2) / radius;
                rays[i] = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
            }
        }

        public float Draw(float age, CloudFlight flight)
        {
            if (mature && age <= flight.Lifetime - flight.GrowSeconds)
                return 1f;

            float growth = 0;
            for (int i = 0; i < scales.Length; i++)
            {
                float progress = CloudGrowth.PuffProgress(age, flight.Lifetime, flight.GrowSeconds, i, scales.Length);
                scales[i] = CloudGrowth.PopScale(progress) * shape.Puffs[i].Scale;
                growth += progress;
            }
            growth /= scales.Length;
            mature = growth >= 1f;
            var color = tint;
            color.a *= Mathf.Clamp01(growth * 4);
            for (int i = 0; i < rays.Length - 1; i++)
                Column(i, color);
            mesh.Present();
            return growth;
        }

        void Column(int i, Color color)
        {
            float x = (i + .5f) * step - shape.Width / 2;
            float top = 0;
            for (int j = 0; j < scales.Length; j++)
                top = Mathf.Max(top, Crown(x, shape.Puffs[j], scales[j]));

            int rows = Mathf.RoundToInt(top / step);
            if (rows < 1)
                return;
            float shelf = Mathf.Sin(i * .31f) + .55f * Mathf.Cos(i * .57f);
            int baseRow = rows > 3 && shelf < 1f ? -2 : -1;
            int shade = Mathf.Min(rows - 1, Mathf.RoundToInt(.8f + shelf));
            int light = Mathf.Clamp(Mathf.RoundToInt(rows * .55f + shelf), shade, rows - 1);
            int rim = Mathf.Max(light, rows - (shelf < -.45f ? 2 : 1));
            Band(i, baseRow, shade, color * new Color(.51f, .67f, .86f));
            Band(i, shade, light, color * new Color(.69f, .83f, .96f));
            Band(i, light, rim, color * new Color(.86f, .94f, 1f));
            Band(i, rim, rows, color);
            if (rows > 4 && shelf < -1f)
                Band(i, -4, -3, color * new Color(.65f, .81f, .98f, .78f));
        }

        // Take the upper envelope of the crowns so adjacent lobes have no interior seams.
        float Crown(float x, CloudPuff puff, float scale)
        {
            float width = shape.PuffWidth * scale;
            if (width <= 0f)
                return 0f;
            float u = (x - puff.Offset.x) / width;
            if (Mathf.Abs(u) >= .5f)
                return 0f;
            if (puff.Flipped)
                u = -u;
            float peak = Dome((u + .08f) / .31f) * puff.Crown;
            float shoulder = Dome((u - .26f) / .22f) * .19f;
            float lip = Dome((u + .33f) / .17f) * .13f;
            return width * (.05f + Mathf.Max(peak, Mathf.Max(shoulder, lip))) + puff.Offset.y * scale * .3f;
        }

        static float Dome(float x) => Mathf.Sqrt(Mathf.Max(0f, 1f - x * x));

        void Band(int i, int low, int high, Color color)
        {
            if (low >= high)
                return;
            var center = Vector2.down * radius;
            float inner = radius + low * step;
            float outer = radius + high * step;
            mesh.Quad(center + rays[i] * inner, center + rays[i + 1] * inner,
                center + rays[i + 1] * outer, center + rays[i] * outer, color);
        }
    }
}
