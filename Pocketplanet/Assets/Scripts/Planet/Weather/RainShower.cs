using UnityEngine;

namespace PocketPlanet.Planet
{
    public class RainShower : MonoBehaviour
    {
        struct Drop
        {
            public Vector2 Up;
            public float Depth;
            public float Age;
            public bool Frozen;
        }

        const float SplashSeconds = .115f;

        readonly System.Random random = new();
        EffectMesh mesh;
        Drop[] drops;
        Vector2 center;
        Vector2 size;
        PlanetFrame frame;
        ColdAir air;
        float radius;
        float distance;
        float angle;
        float speed;
        float intensity;
        int frozenDrops;
        Color color;

        /// <summary>Share of the shower that is rain and not snow.</summary>
        public float Wetness => 1f - (float)frozenDrops / drops.Length;

        public void Begin(PlanetFrame planetFrame, ColdAir coldAir, float height, float cloudBottom, float width, int count,
            float fallSpeed, Color dropColor, Vector2 dropSize, int sortingOrder)
        {
            mesh = EffectMesh.Create(transform, "Shower", sortingOrder);
            frame = planetFrame;
            air = coldAir;
            radius = frame.Radius;
            center = Vector2.down * (radius + height);
            distance = height + cloudBottom;
            angle = width / (radius + height);
            speed = fallSpeed;
            size = dropSize;
            color = dropColor;
            drops = new Drop[count];
            for (int i = 0; i < count; i++)
            {
                drops[i] = NewDrop(i);
                drops[i].Age = (float)random.NextDouble();
            }
        }

        // Each drop keeps to its own strip under the cloud. Snow falls slower than rain, so with free places
        // the drops of a cloud above the edge of the snow would pile up on the snowy side.
        Drop NewDrop(int index)
        {
            float a = ((index + (float)random.NextDouble()) / drops.Length - .5f) * angle;
            var up = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            bool frozen = random.NextDouble() < air.At(ArcUnder(up));
            frozenDrops += (frozen ? 1 : 0) - (drops[index].Frozen ? 1 : 0);
            return new Drop
            {
                Up = up,
                Depth = (float)random.NextDouble(),
                Frozen = frozen
            };
        }

        float ArcUnder(Vector2 up) => frame.ToCoord(transform.TransformPoint(center + up * radius)).Arc;

        public static event System.Action<Vector3, float> Falling;

        public void SetIntensity(float alpha)
        {
            intensity = alpha;
            float rain = alpha * Wetness;
            if (rain > 0 && isActiveAndEnabled && Falling != null)
                Falling(transform.TransformPoint(center + Vector2.up * radius), rain);
        }

        void LateUpdate()
        {
            for (int i = 0; i < drops.Length; i++)
            {
                ref var drop = ref drops[i];
                float duration = FallSeconds(drop);
                drop.Age += Time.deltaTime / duration;
                if (drop.Age > 1f + (drop.Frozen ? Snowflake.MeltSeconds : SplashSeconds) / duration)
                {
                    drop = NewDrop(i);
                    duration = FallSeconds(drop);
                }
                if (intensity <= 0)
                    continue;
                if (drop.Frozen)
                    DrawFlake(drop, duration);
                else
                    DrawDrop(drop, duration);
            }
            mesh.Present();
        }

        float FallSeconds(Drop drop) =>
            distance / ((drop.Frozen ? Snowflake.FallSpeed : speed) * (.85f + drop.Depth * .35f));

        void DrawFlake(Drop drop, float duration)
        {
            var right = new Vector2(drop.Up.y, -drop.Up.x);
            float height = distance * Mathf.Max(0f, 1f - drop.Age);
            float fallen = Mathf.Min(drop.Age, 1f) * duration;
            float melted = Mathf.Max(0f, drop.Age - 1f) * duration / Snowflake.MeltSeconds;
            Snowflake.Draw(mesh, center + drop.Up * (radius + height), right, fallen, melted, drop.Depth, intensity);
        }

        void DrawDrop(Drop drop, float duration)
        {
            var up = drop.Up;
            var right = new Vector2(up.y, -up.x);
            var ground = center + up * radius;
            var tint = Color.Lerp(color, new Color(.86f, .97f, 1f, color.a), drop.Depth);
            tint.a *= intensity * (.42f + .58f * drop.Depth);
            float width = size.x * (.76f + .62f * drop.Depth);
            if (drop.Age < 1f)
            {
                var head = ground + up * (distance * (1f - drop.Age));
                float length = Mathf.Min(distance * drop.Age, size.y * (.58f + .76f * drop.Depth));
                var tail = head + up * length;
                var side = right * (width * .5f);
                mesh.Quad(head - side, head + side, tail + side * .42f, tail - side * .42f, tint);
                return;
            }

            float t = (drop.Age - 1f) * duration / SplashSeconds;
            tint.a *= 1f - t;
            var rise = up * (.22f * t * (1f - t) + width);
            var spread = right * (.09f * t);
            mesh.Block(ground + rise + spread, width, width, tint);
            mesh.Block(ground + rise - spread, width, width, tint);
        }
    }
}
