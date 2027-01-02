using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    internal sealed class AlienLights
    {
        static readonly Color32 Mint = new(97, 255, 197, 255);
        static readonly Color32 Red = new(255, 69, 78, 255);
        static readonly Color32 Core = new(255, 251, 211, 245);
        readonly AlienShip ship;
        readonly Transform hull;
        readonly EffectMesh lamps;
        readonly EffectMesh beam;
        int lastBlink = -1;

        internal AlienLights(AlienShip ship, Transform hull)
        {
            this.ship = ship;
            this.hull = hull;
            lamps = EffectMesh.Create(hull, "Running lights", ship.Facade.sortingOrder + 3);
            if (!ship.Hostile)
                return;
            beam = EffectMesh.Create(ship.transform, "Transport beam", 30);
            var group = beam.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
            group.sortAtRoot = true;
            group.sortingOrder = 30;
        }

        internal void Show(float age, AlienRaid raid)
        {
            int blink = (int)(age * 8);
            if (lastBlink != blink)
            {
                lastBlink = blink;
                Blink(blink, raid == null ? Mint : Red);
            }
            if (beam == null)
                return;
            if (raid?.Target is { } aim)
                Cast(aim, raid.Tractor ? Mint : Red, raid.Tractor, raid.Firing, age);
            beam.Present();
        }

        void Blink(int step, Color32 tint)
        {
            int bright = Mathf.Clamp(Mathf.RoundToInt(GameHandler.Instance.Mood.Average / 20f) + 5, 1, 10);
            Color32 trim = ship.Wealth.Level switch
            {
                WealthLevel.Wealthy => new Color32(255, 195, 72, 255),
                WealthLevel.Comfortable => new Color32(238, 210, 154, 255),
                WealthLevel.Poor => new Color32(140, 101, 96, 255),
                WealthLevel.Abysmal => new Color32(97, 70, 65, 255),
                _ => new Color32(153, 170, 197, 255)
            };
            for (int i = 0; i < 10; i++)
            {
                float offset = (i < 5 ? i - 6 : i - 3) * .084f;
                lamps.Block(new Vector2(offset, .283f), .077f, .014f, trim);
                lamps.Block(new Vector2(offset, .245f), .047f, .022f,
                    (i + step) % 10 < bright ? tint : new Color32(88, 98, 125, 255));
            }
            lamps.Block(new Vector2(0, .018f), .17f, .025f, tint);
            lamps.Present();
        }

        void Cast(Vector3 aim, Color32 color, bool tractor, bool firing, float age)
        {
            Vector2 start = ship.transform.InverseTransformPoint(hull.position);
            Vector2 end = ship.transform.InverseTransformPoint(aim);
            Vector2 side = Vector2.Perpendicular((end - start).normalized);
            float width = tractor ? .13f : firing ? .06f : .012f;
            var edge = side * width;
            var lens = side * (tractor ? .06f : width);
            color.a = (byte)(firing ? 210 : 95 + 40 * Mathf.Sin(12 * age));
            beam.Quad(start - lens, start + lens, end + edge, end - edge, color);
            if (tractor)
            {
                for (int i = 0; i < 5; i++)
                {
                    float t = Mathf.Repeat(i * .2f + age, 1f);
                    beam.Block(Vector2.Lerp(end, start, t), .19f - .1f * t, .012f, Core);
                }
            }
            else if (firing)
            {
                var core = side * .023f;
                beam.Quad(start - core, start + core, end + core, end - core, Core);
            }
            else
                beam.Block(end, .08f, .08f, Red);
        }
    }
}
