using UnityEngine;

namespace PocketPlanet.Planet
{
    // The snow run that winds down the face of a mountain. It stays inside the outline of all three mountain sprites.
    // Positions are relative to the foot of the mountain's centre line.
    public sealed class SkiPiste
    {
        const float TopHalfWidth = 0.045f;
        const float BottomHalfWidth = 0.065f;
        // Keeps the snow narrow on a tall, slim mountain.
        const float MostSlope = 0.6f;
        const int Samples = 160;

        // Across as a share of the mountain's width, up as a share of its height.
        static readonly Vector2[] Turns =
        {
            new Vector2(0f, 1f), new Vector2(0.11f, 0.86f), new Vector2(-0.05f, 0.71f), new Vector2(0.17f, 0.54f),
            new Vector2(0.03f, 0.37f), new Vector2(0.24f, 0.19f), new Vector2(0.38f, 0f)
        };

        readonly float width;
        readonly float height;
        readonly float planetRadius;
        readonly Vector2[] line = new Vector2[Samples + 1];

        public SkiPiste(float width, float height, float planetRadius)
        {
            this.width = width;
            this.height = height;
            this.planetRadius = planetRadius;
            for (int i = 0; i <= Samples; i++)
                line[i] = Line(i / (float)Samples);
        }

        public Vector2 Start => line[0];
        public Vector2 End => line[Samples];
        public float Margin => BottomHalfWidth * Breadth;
        float Breadth => Mathf.Min(height, width * MostSlope);

        // The rim curves away under the mountain, so the ground drops towards its feet.
        public float Ground(float x) => -RimFit.Sag(2f * Mathf.Abs(x), planetRadius);

        // Easing only the sideways movement rounds the turns while the line keeps going down.
        public Vector2 Line(float share)
        {
            var progress = Mathf.Clamp01(share) * (Turns.Length - 1);
            var leg = Mathf.Min((int)progress, Turns.Length - 2);
            var x = Mathf.SmoothStep(Turns[leg].x, Turns[leg + 1].x, progress - leg) * width;
            return new Vector2(x, Mathf.Lerp(Ground(x), height, Mathf.Lerp(Turns[leg].y, Turns[leg + 1].y, progress - leg)));
        }

        public bool Covers(Vector2 point)
        {
            for (int i = 0; i <= Samples; i++)
            {
                var reach = Mathf.Lerp(TopHalfWidth, BottomHalfWidth, i / (float)Samples) * Breadth;
                if ((line[i] - point).sqrMagnitude <= reach * reach)
                    return point.y <= height;
            }
            return false;
        }
    }
}
