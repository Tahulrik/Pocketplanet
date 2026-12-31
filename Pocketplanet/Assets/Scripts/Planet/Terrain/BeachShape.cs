using UnityEngine;

namespace PocketPlanet.Planet
{
    // A strip of sand on the rim that ends at the water, or a garden without any. Positions are distances from its middle along the rim.
    public sealed class BeachShape
    {
        const float Thickness = 0.045f;
        const float Slope = 0.2f;
        const float LongestSwim = 0.5f;

        readonly float planetRadius;

        public BeachShape(float width, int seaSide, float planetRadius, bool hasSea = true)
        {
            SwimLength = hasSea ? LongestSwim : 0f;
            HalfWidth = width / 2f;
            SeaSide = seaSide;
            this.planetRadius = planetRadius;
        }

        public float HalfWidth { get; }
        public int SeaSide { get; }
        public float SwimLength { get; }
        public float Waterline => SeaSide * HalfWidth;

        public float Ground(float x) => -RimFit.Sag(2f * Mathf.Abs(x), planetRadius);

        public float Surface(float x) =>
            Ground(x) + Thickness * Mathf.SmoothStep(0f, 1f, (HalfWidth - Mathf.Abs(x)) / Slope);

        public Vector2 OnSand(float x) => new Vector2(x, Surface(x));
    }
}
