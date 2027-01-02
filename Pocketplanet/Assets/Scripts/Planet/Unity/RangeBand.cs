using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>A soft light on a stretch of ground. What would be added to it gets a second colour.</summary>
    public sealed class RangeBand : MonoBehaviour
    {
        const int InFrontOfTheGround = RowDepth.AcrossLayers + 1;
        const float Step = 0.2f;
        const float Depth = 0.9f;
        const int Layers = 6;
        const float Brightest = 0.5f;

        static readonly Color32 Covered = new Color32(190, 255, 236, 255);
        static readonly Color32 Added = new Color32(255, 211, 100, 255);

        EffectMesh light;

        public ArcRange Current { get; private set; }
        public ArcRange Grown { get; private set; }

        public static RangeBand Create()
        {
            var band = new GameObject("Range band").AddComponent<RangeBand>();
            band.light = EffectMesh.Create(band.transform, "Light", InFrontOfTheGround);
            return band;
        }

        public void Show(PlanetFrame frame, ArcRange current) => Show(frame, current, current);

        public void Show(PlanetFrame frame, ArcRange current, ArcRange grown)
        {
            if (Current.Equals(current) && Grown.Equals(grown))
                return;
            Current = current;
            Grown = grown;
            foreach (var (start, end) in Slices(grown))
                Draw(frame, start, end, current.Contains((start + end) / 2f) ? Covered : Added);
            light.Present();
        }

        void Draw(PlanetFrame frame, float start, float end, Color32 color)
        {
            const float height = Depth / Layers;
            for (int layer = 0; layer < Layers; layer++)
            {
                color.a = (byte)(255 * Brightest * (Layers - layer) / Layers);
                float top = -layer * height;
                light.Quad(frame.ToWorld(new PlanetCoord(start, top - height)), frame.ToWorld(new PlanetCoord(end, top - height)),
                    frame.ToWorld(new PlanetCoord(end, top)), frame.ToWorld(new PlanetCoord(start, top)), color);
            }
        }

        static IEnumerable<(float start, float end)> Slices(ArcRange range)
        {
            var steps = Mathf.Max(1, Mathf.CeilToInt(range.Length / Step));
            var width = range.Length / steps;
            for (int i = 0; i < steps; i++)
                yield return (range.Start + i * width, range.Start + (i + 1) * width);
        }
    }
}
