using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Lights up a stretch of ground, and in a second colour what would be added to it.</summary>
    public sealed class RangeBand : MonoBehaviour
    {
        // Just in front of the sky. The offset keeps it behind the furthest row, which shares this order.
        const int InFrontOfTheSky = -10;
        const float BehindTheRows = 0.5f;
        const int OnTheGround = -1;
        const float Step = 0.2f;
        const float LineDepth = 0.09f;
        const float GlowHeight = 1.8f;
        const int GlowLayers = 6;
        const float GlowAlpha = 0.3f;
        public static readonly Color32 Covered = new Color32(105, 220, 205, 255);
        public static readonly Color32 Added = new Color32(255, 211, 100, 255);

        EffectMesh glow;
        EffectMesh line;

        public ArcRange Current { get; private set; }
        public ArcRange Grown { get; private set; }

        public static RangeBand Create()
        {
            var band = new GameObject("Range band").AddComponent<RangeBand>();
            band.glow = EffectMesh.Create(band.transform, "Glow", InFrontOfTheSky);
            band.glow.transform.localPosition = Vector3.forward * BehindTheRows;
            band.line = EffectMesh.Create(band.transform, "Line", OnTheGround);
            return band;
        }

        public void Show(PlanetFrame frame, ArcRange current) => Show(frame, current, current);

        public void Show(PlanetFrame frame, ArcRange current, ArcRange grown)
        {
            Current = current;
            Grown = grown;
            var steps = Mathf.Max(1, Mathf.CeilToInt(grown.Length / Step));
            var width = grown.Length / steps;
            for (int i = 0; i < steps; i++)
            {
                var start = grown.Start + i * width;
                var isCovered = current.Contains(start + width / 2f);
                Draw(frame, start, start + width, isCovered ? Covered : Added);
            }
            glow.Present();
            line.Present();
        }

        void Draw(PlanetFrame frame, float start, float end, Color32 color)
        {
            Fill(line, frame, start, end, -LineDepth, 0f, color);
            for (int layer = 0; layer < GlowLayers; layer++)
            {
                color.a = (byte)(255 * GlowAlpha * (GlowLayers - layer) / GlowLayers);
                Fill(glow, frame, start, end, GlowHeight * layer / GlowLayers, GlowHeight * (layer + 1) / GlowLayers, color);
            }
        }

        static void Fill(EffectMesh mesh, PlanetFrame frame, float start, float end, float bottom, float top, Color32 color) =>
            mesh.Quad(frame.ToWorld(new PlanetCoord(start, bottom)), frame.ToWorld(new PlanetCoord(end, bottom)),
                frame.ToWorld(new PlanetCoord(end, top)), frame.ToWorld(new PlanetCoord(start, top)), color);
    }
}
