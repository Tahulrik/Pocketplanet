using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    internal static class Flame
    {
        static readonly Color32 Red = new(210, 41, 24, 164);
        static readonly Color32 Orange = new(255, 98, 21, 233);
        static readonly Color32 Gold = new(255, 180, 34, 250);
        static readonly Color32 Hot = new(255, 245, 152, 255);

        public static void Draw(EffectMesh mesh, Vector2 origin, float width, float height, float phase)
        {
            float flicker = Mathf.Sin(phase);
            height *= 1f + .14f * flicker + .12f * Mathf.Cos(phase * 1.63f);
            var up = Vector2.up * height;
            var lean = Vector2.right * (width * .14f * Mathf.Cos(phase * .73f));
            mesh.Block(origin + up * .28f, width, height * .56f, Red);
            mesh.Block(origin + up * .57f + lean, width * .63f, height * .46f, Orange);
            mesh.Block(origin + up * .79f + lean * 1.6f, width * .34f, height * .26f, Orange);
            mesh.Block(origin + up * .94f + lean * 2.2f, width * .16f, height * .17f, Orange);
            mesh.Block(origin + up * (.5f - .11f * flicker) - lean * 2.1f, width * .23f, height * .47f, Orange);
            mesh.Block(origin + up * .25f, width * .77f, height * .5f, Orange);
            mesh.Block(origin + up * .22f + lean, width * .53f, height * .44f, Gold);
            mesh.Block(origin + up * .46f + lean * 1.4f, width * .27f, height * (.37f + .17f * flicker), Gold);
            float core = Mathf.Max(0f, .4f + .6f * Mathf.Sin(phase * .81f));
            if (core > .1f)
                mesh.Block(origin + up * .16f + lean, width * .32f * core, height * .32f * core, Hot);
        }
    }
}
