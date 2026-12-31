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
        }

        readonly System.Random random = new();
        EffectMesh mesh;
        Drop[] drops;
        Vector2 center;
        Vector2 size;
        float radius;
        float distance;
        float angle;
        float speed;
        float intensity;
        Color color;

        public void Begin(float planetRadius, float height, float cloudBottom, float width, int count,
            float fallSpeed, Color dropColor, Vector2 dropSize, int sortingOrder)
        {
            mesh = EffectMesh.Create(transform, "Shower", sortingOrder);
            radius = planetRadius;
            center = Vector2.down * (radius + height);
            distance = height + cloudBottom;
            angle = width / (radius + height);
            speed = fallSpeed;
            size = dropSize;
            color = dropColor;
            drops = new Drop[count];
            for (int i = 0; i < count; i++)
            {
                drops[i] = NewDrop();
                drops[i].Age = (float)random.NextDouble();
            }
        }

        Drop NewDrop()
        {
            float a = ((float)random.NextDouble() - .5f) * angle;
            return new Drop
            {
                Up = new Vector2(Mathf.Sin(a), Mathf.Cos(a)),
                Depth = (float)random.NextDouble()
            };
        }

        public void SetIntensity(float alpha) => intensity = alpha;

        void LateUpdate()
        {
            for (int i = 0; i < drops.Length; i++)
            {
                ref var drop = ref drops[i];
                float duration = distance / (speed * (.85f + drop.Depth * .35f));
                drop.Age += Time.deltaTime / duration;
                if (drop.Age > 1f + .115f / duration)
                    drop = NewDrop();
                if (intensity > 0)
                    Draw(drop, duration);
            }
            mesh.Present();
        }

        void Draw(Drop drop, float duration)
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

            float t = (drop.Age - 1f) * duration / .115f;
            tint.a *= 1f - t;
            var rise = up * (.22f * t * (1f - t) + width);
            var spread = right * (.09f * t);
            mesh.Block(ground + rise + spread, width, width, tint);
            mesh.Block(ground + rise - spread, width, width, tint);
        }
    }
}
