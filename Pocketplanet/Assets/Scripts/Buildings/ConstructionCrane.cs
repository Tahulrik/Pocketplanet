using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
    internal sealed class ConstructionCrane : MonoBehaviour
    {
        const float Pixel = .01f;
        const float FrameSeconds = 1f / 12;
        const float Clearance = .30f;
        const float OverScaffold = .15f;
        const float TripSeconds = 6f;
        const int InFront = 5;

        static readonly Color Steel = new Color32(255, 200, 40, 255);
        static readonly Color SteelLight = new Color32(255, 232, 140, 255);
        static readonly Color SteelShade = new Color32(214, 142, 48, 255);
        static readonly Color Outline = new Color32(39, 49, 74, 255);
        static readonly Color Weight = new Color32(84, 104, 140, 255);
        static readonly Color WeightLight = new Color32(134, 155, 182, 255);
        static readonly Color Crate = new Color32(214, 158, 104, 255);
        static readonly Color CrateLight = new Color32(240, 192, 132, 255);

        RowDepthStyle row;
        EffectMesh mesh;
        SpriteRenderer scaffold;
        Color tint;
        float mast;
        float jib;
        float tip;
        float tail;
        float nextFrame;

        public static void Raise(Building_ConstructionSite site)
        {
            var ground = site.GetComponentInChildren<SpriteRenderer>();
            var mesh = EffectMesh.Create(site.transform, "Construction crane", ground.sortingOrder + InFront);
            mesh.gameObject.layer = ground.gameObject.layer;
            var crane = mesh.gameObject.AddComponent<ConstructionCrane>();
            crane.row = site.GetComponent<RowDepthStyle>();
            crane.mesh = mesh;
            crane.Fit(ground, site.buildingPrefab.GetComponent<Building>().Facade);
        }

        void Fit(SpriteRenderer ground, SpriteRenderer finished)
        {
            float halfWidth = ground.localBounds.extents.x * ground.transform.localScale.x;
            mast = halfWidth - 12 * Pixel;
            scaffold = ground;
            jib = HeightOf(finished) + Clearance;
            tip = Mathf.Min(6 * Pixel - halfWidth, mast - 40 * Pixel);
            tail = mast + 16 * Pixel;
        }

        static float HeightOf(SpriteRenderer picture) => picture.localBounds.size.y * picture.transform.localScale.y;

        void LateUpdate()
        {
            if (Time.time < nextFrame)
                return;
            nextFrame = Time.time + FrameSeconds;
            tint = row == null ? Color.white : RowDepth.Tint(row.Row);
            jib = Mathf.Max(jib, HeightOf(scaffold) + OverScaffold);
            DrawMast();
            DrawJib();
            DrawLoad();
            mesh.Present();
        }

        void DrawMast()
        {
            float top = jib + 12 * Pixel;
            Block(mast, top / 2, 6 * Pixel, top, Outline);
            Block(mast, top / 2, 4 * Pixel, top - 2 * Pixel, Steel);
            Block(mast - 1.5f * Pixel, top / 2, Pixel, top - 2 * Pixel, SteelLight);
            Block(mast + 1.5f * Pixel, top / 2, Pixel, top - 2 * Pixel, SteelShade);
            for (float y = 4 * Pixel; y < jib; y += 8 * Pixel)
                Block(mast, y, 4 * Pixel, Pixel, Outline);
        }

        void DrawJib()
        {
            float center = (tip + tail) / 2;
            float length = tail - tip;
            Block(center, jib, length, 5 * Pixel, Outline);
            Block(center, jib, length - 2 * Pixel, 3 * Pixel, Steel);
            Block(center, jib + Pixel, length - 2 * Pixel, Pixel, SteelLight);
            Block(center, jib - Pixel, length - 2 * Pixel, Pixel, SteelShade);
            for (float x = tip + 5 * Pixel; x < tail; x += 8 * Pixel)
                Block(x, jib, Pixel, 3 * Pixel, Outline);
            Block(tail - 5 * Pixel, jib - 5 * Pixel, 10 * Pixel, 7 * Pixel, Outline);
            Block(tail - 5 * Pixel, jib - 5 * Pixel, 8 * Pixel, 5 * Pixel, Weight);
            Block(tail - 5 * Pixel, jib - 3 * Pixel, 8 * Pixel, Pixel, WeightLight);
        }

        void DrawLoad()
        {
            float near = mast - 12 * Pixel;
            float far = tip + 8 * Pixel;
            float trip = Mathf.SmoothStep(0, 1, Mathf.PingPong(Time.time * 2 / TripSeconds, 1));
            float x = Mathf.Round(Mathf.Lerp(near, far, trip) / Pixel) * Pixel;
            float bottom = jib - 15 * Pixel;
            Block(x, jib - 3 * Pixel, 5 * Pixel, 2 * Pixel, Outline);
            Block(x, (jib + bottom) / 2, Pixel, jib - bottom, Outline);
            Block(x, bottom - 2 * Pixel, 12 * Pixel, 6 * Pixel, Outline);
            Block(x, bottom - 2 * Pixel, 10 * Pixel, 4 * Pixel, Crate);
            Block(x, bottom - .5f * Pixel, 10 * Pixel, Pixel, CrateLight);
            Block(x, bottom - 2 * Pixel, 10 * Pixel, Pixel, Outline);
        }

        void Block(float x, float y, float width, float height, Color color) =>
            mesh.Block(new Vector2(x, y), width, height, color * tint);
    }
}
