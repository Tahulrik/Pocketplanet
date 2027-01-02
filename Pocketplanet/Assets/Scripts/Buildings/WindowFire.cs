using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    internal readonly struct WindowFire
    {
        readonly Vector2 sill;
        readonly float width;
        readonly float reach;
        readonly float delay;
        readonly float seed;

        public static WindowFire[] Plan(FacadeMap map, float height, float phase)
        {
            var panes = map.Hearths;
            var plan = new WindowFire[panes.Count];
            var start = panes[0].center;
            float furthest = .01f;
            foreach (var pane in panes)
                furthest = Mathf.Max(furthest, Distance(start, pane.center));
            float top = panes[panes.Count - 1].yMin;
            for (int i = 0; i < plan.Length; i++)
            {
                var rect = panes[i];
                float delay = .72f * Distance(start, rect.center) / furthest;
                float reach = rect.yMin == top ? height - top + .23f : .30f;
                plan[i] = new WindowFire(rect, delay, reach, phase + i * 4.37f);
            }
            return plan;
        }

        static float Distance(Vector2 start, Vector2 target) =>
            Mathf.Abs(target.x - start.x) + 1.65f * Mathf.Abs(target.y - start.y);

        WindowFire(Rect pane, float delay, float reach, float seed)
        {
            sill = new Vector2(pane.center.x, pane.yMin + .01f);
            width = pane.width;
            this.delay = delay;
            this.reach = reach;
            this.seed = seed;
        }

        public float Sill => sill.y;

        float Strength(float spread) => Mathf.Clamp01((spread - delay) / .23f);

        public bool Active(float spread) => delay == 0 || spread > delay;

        public void Damage(FacadeOpenings openings, int index, float age, float spread)
        {
            if (age < 1.2f || spread < delay - .055f)
                return;
            if (spread > delay + .12f)
                openings.SetWindow(index, WindowState.Broken);
            else if (openings.GetWindow(index) == WindowState.Intact)
                openings.SetWindow(index, WindowState.Cracked);
        }

        public float Height(float age, float spread, float heat)
        {
            float strength = Strength(spread);
            float start = delay == 0 ? Mathf.Lerp(.055f, .15f, age / 2f) : 0;
            float surge = 1f + .18f * Mathf.Cos(seed + age * 5.4f);
            return Mathf.Lerp(start, reach * (.42f + .58f * spread) * surge, strength) * heat;
        }

        public void Draw(EffectMesh mesh, float age, float spread, float heat, float height)
        {
            float strength = Strength(spread);
            float baseWidth = delay == 0 ? .106f : 0;
            float flare = .07f + .026f * Mathf.Cos(age * 3f + seed);
            float size = Mathf.Lerp(baseWidth, width + flare, strength) * heat;
            float phase = age * 10 + seed;
            Flame.Draw(mesh, sill, size, height, phase);
            if (width > .2f && strength > 0)
            {
                var side = Vector2.right * (width * .36f);
                Flame.Draw(mesh, sill - side, size * .63f * strength, height * .7f, phase + 2f);
                Flame.Draw(mesh, sill + side, size * .61f * strength, height * .81f, phase + 4f);
            }
        }

        public void Smoke(SmokePlume plume, float dt, float spread, float heat, float height) =>
            plume.Emit(dt, sill + Vector2.up * (height * .78f), spread, heat, width);
    }
}
