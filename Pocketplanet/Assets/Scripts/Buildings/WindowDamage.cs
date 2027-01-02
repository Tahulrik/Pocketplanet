using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    internal readonly struct WindowDamage
    {
        readonly EffectMesh mesh;
        readonly Color32 shadow;
        readonly Color32 glint;
        readonly Color32 glass;
        readonly Color32 shade;

        public WindowDamage(EffectMesh mesh, Color tint)
        {
            this.mesh = mesh;
            shadow = tint * new Color32(25, 21, 33, 241);
            glint = tint * new Color32(203, 226, 232, 205);
            glass = tint * new Color32(101, 154, 174, 234);
            shade = tint * new Color32(27, 30, 45, 136);
        }

        public void Shade(Rect rect) =>
            mesh.Block(rect.center, rect.width - .02f, rect.height - .02f, shade);

        public void Draw(Rect pane, WindowState state, int index)
        {
            float step = Mathf.Min(pane.height, pane.width) * .1f;
            float dx = index % 2 == 0 ? step : -step;
            if (state == WindowState.Broken)
            {
                mesh.Block(pane.center, pane.width - 2 * step, pane.height - 2 * step, shadow);
                var corner = new Vector2(Mathf.Sign(dx) * (pane.width * .5f - step), pane.height * .5f - step);
                Shard(pane.center + corner, -dx, -step);
                Shard(pane.center - corner, dx, step);
                mesh.Block(pane.center + new Vector2(-dx, corner.y - step * .5f), step, step, glint);
                return;
            }

            var hit = pane.center + Vector2.right * dx;
            mesh.Block(hit, step * 2, step * 2, shadow);
            for (int i = 1; i <= 3; i++)
            {
                float x = (1 + i / 2) * dx;
                mesh.Block(hit + new Vector2(x, i * step), step, step, shadow);
                mesh.Block(hit + new Vector2(-x, -i * step), step, step, shadow);
                mesh.Block(hit + new Vector2(-i * dx, (i - 1) * step), step, step, shadow);
                mesh.Block(hit + new Vector2(x - dx, i * step), step, step, glint);
            }
        }

        void Shard(Vector2 edge, float dx, float dy)
        {
            float step = Mathf.Abs(dx);
            mesh.Block(edge + new Vector2(dx, dy), step * 2, step * 2, glass);
            mesh.Block(edge + new Vector2(dx * 2.5f, dy * .5f), step, step, glass);
            mesh.Block(edge + new Vector2(dx * .5f, dy * 2.5f), step, step, glint);
        }
    }
}
