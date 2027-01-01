using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>Marks a stretch of ground with a light above it, a line below the street and a post at each end. What would be added to it gets a second colour.</summary>
    public sealed class RangeBand : MonoBehaviour
    {
        // Just in front of the sky. The offset keeps it behind the furthest row, which shares this order.
        const int InFrontOfTheSky = -10;
        const float BehindTheRows = 0.5f;
        const int InFrontOfTheCity = RowDepth.AcrossLayers + 1;
        const float Step = 0.2f;
        const float BelowTheStreet = 0.5f;
        const float GlowHeight = 1.8f;
        const int GlowLayers = 6;
        const float GlowAlpha = 0.45f;

        // Shares of the camera's size, so that the marks stay readable from any distance.
        const float LineShare = 0.022f;
        const float GlowShare = 0.2f;

        // From far away a short range would disappear behind its own posts.
        const float WidestLine = 1f / 16f;
        const float EdgeOfLine = 0.3f;
        const float PostHeight = 4.5f;

        public static readonly Color32 Covered = new Color32(105, 220, 205, 255);
        public static readonly Color32 Added = new Color32(255, 211, 100, 255);
        static readonly Color32 Edge = new Color32(31, 43, 77, 255);

        EffectMesh glow;
        EffectMesh marks;
        PlanetFrame frame;
        float zoom;

        public ArcRange Current { get; private set; }
        public ArcRange Grown { get; private set; }

        float Line => Mathf.Min(LineShare * zoom, Current.Length * WidestLine);
        float Outline => EdgeOfLine * Line;

        public static RangeBand Create()
        {
            var band = new GameObject("Range band").AddComponent<RangeBand>();
            band.glow = EffectMesh.Create(band.transform, "Glow", InFrontOfTheSky);
            band.glow.transform.localPosition = Vector3.forward * BehindTheRows;
            band.marks = EffectMesh.Create(band.transform, "Marks", InFrontOfTheCity);
            return band;
        }

        public void Show(PlanetFrame planet, ArcRange current, ArcRange grown, float cameraSize)
        {
            frame = planet;
            zoom = cameraSize;
            Current = current;
            Grown = grown;
            DrawLine(grown, -Outline, Edge, Edge);
            DrawLine(grown, 0f, Covered, Added);
            DrawGlow();
            if (grown.Length > current.Length)
                DrawPosts(grown, Added);
            DrawPosts(current, Covered);
            glow.Present();
            marks.Present();
        }

        void DrawLine(ArcRange range, float inset, Color32 covered, Color32 added)
        {
            foreach (var (start, end) in Slices(range))
                Fill(marks, start, end, -BelowTheStreet - Line + inset, -BelowTheStreet - inset, Current.Contains((start + end) / 2f) ? covered : added);
        }

        void DrawGlow()
        {
            float height = Mathf.Max(GlowHeight, GlowShare * zoom) / GlowLayers;
            foreach (var (start, end) in Slices(Grown))
            {
                var color = Current.Contains((start + end) / 2f) ? Covered : Added;
                for (int layer = 0; layer < GlowLayers; layer++)
                {
                    color.a = (byte)(255 * GlowAlpha * (GlowLayers - layer) / GlowLayers);
                    Fill(glow, start, end, height * layer, height * (layer + 1), color);
                }
            }
        }

        // A range all around the planet has no ends.
        void DrawPosts(ArcRange range, Color32 color)
        {
            if (range.Length >= range.Circumference)
                return;
            DrawPost(range.Start, 1f, color);
            DrawPost(range.Start + range.Length, -1f, color);
        }

        // The head points into the range.
        void DrawPost(float arc, float inward, Color32 color)
        {
            float top = PostHeight * Line;
            Box(arc, inward * Line, -BelowTheStreet - Line, top, Outline, Edge);
            Box(arc + inward * Line, inward * Line, top - 3f * Line, top, Outline, Edge);
            Box(arc + 2f * inward * Line, inward * Line, top - 2f * Line, top - Line, Outline, Edge);
            Box(arc, inward * Line, -BelowTheStreet - Line, top, 0f, color);
            Box(arc + inward * Line, inward * Line, top - 3f * Line, top, 0f, color);
            Box(arc + 2f * inward * Line, inward * Line, top - 2f * Line, top - Line, 0f, color);
        }

        void Box(float from, float width, float bottom, float top, float margin, Color32 color) =>
            Fill(marks, Mathf.Min(from, from + width) - margin, Mathf.Max(from, from + width) + margin, bottom - margin, top + margin, color);

        static IEnumerable<(float start, float end)> Slices(ArcRange range)
        {
            var steps = Mathf.Max(1, Mathf.CeilToInt(range.Length / Step));
            var width = range.Length / steps;
            for (int i = 0; i < steps; i++)
                yield return (range.Start + i * width, range.Start + (i + 1) * width);
        }

        void Fill(EffectMesh mesh, float start, float end, float bottom, float top, Color32 color) =>
            mesh.Quad(frame.ToWorld(new PlanetCoord(start, bottom)), frame.ToWorld(new PlanetCoord(end, bottom)),
                frame.ToWorld(new PlanetCoord(end, top)), frame.ToWorld(new PlanetCoord(start, top)), color);
    }
}
