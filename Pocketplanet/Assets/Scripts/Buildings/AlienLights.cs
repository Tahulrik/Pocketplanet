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

        internal AlienLights(AlienShip ship, Transform hull)
        {
            this.ship = ship;
            this.hull = hull;
            lamps = EffectMesh.Create(hull, "Running lights", ship.Facade.sortingOrder + 3);
            beam = EffectMesh.Create(ship.transform, "Transport beam", 30);
            var group = beam.gameObject.AddComponent<UnityEngine.Rendering.SortingGroup>();
            group.sortAtRoot = true;
            group.sortingOrder = 30;
        }

        internal void Show(float age, AlienRaid raid)
        {
            Color32 tint = raid == null ? Mint : Red;
            for (int i = 0; i < 10; i++)
            {
                float offset = (i < 5 ? i - 6 : i - 3) * .084f;
                lamps.Block(new Vector2(offset, .245f), .047f, .022f,
                    (i + (int)(age * 8)) % 5 == 0 ? Core : tint);
            }
            lamps.Block(new Vector2(0, .018f), .17f, .025f, tint);
            lamps.Present();

            if (raid?.Target is { } aim)
                Cast(aim, raid.Tractor ? Mint : Red, raid.Tractor, raid.Firing, age);
            else if (raid == null && age < 3)
                Cast(ship.transform.position, Mint, true, false, age);
            beam.Present();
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
