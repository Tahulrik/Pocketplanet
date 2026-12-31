using UnityEngine;

namespace PocketPlanet.Planet
{
    public class Rainbow : MonoBehaviour
    {
        const int Steps = 28;
        const float Alpha = 0.8f;
        static readonly Color[] Bands =
        {
            new Color(0.96f, 0.32f, 0.32f), new Color(1f, 0.62f, 0.25f), new Color(1f, 0.9f, 0.36f),
            new Color(0.4f, 0.86f, 0.45f), new Color(0.36f, 0.66f, 1f), new Color(0.66f, 0.45f, 0.95f)
        };

        EffectMesh mesh;
        float outerRadius;
        float drawnIntensity = -1f;

        public void Begin(float cloudWidth, int sortingOrder)
        {
            mesh = EffectMesh.Create(transform, "Rainbow", sortingOrder);
            outerRadius = cloudWidth * 0.47f;
        }

        public void SetIntensity(float intensity)
        {
            if (Mathf.Approximately(intensity, drawnIntensity))
                return;
            drawnIntensity = intensity;
            if (intensity > 0f)
                DrawArch(intensity);
            mesh.Present();
        }

        // The arch unrolls from left to right as the cloud grows.
        void DrawArch(float intensity)
        {
            int steps = Mathf.CeilToInt(Steps * intensity);
            float thickness = outerRadius * 0.055f;
            for (int band = 0; band < Bands.Length; band++)
            {
                var color = Bands[band];
                color.a = Alpha * intensity;
                float outer = outerRadius - band * thickness;
                for (int step = 0; step < steps; step++)
                {
                    var from = Ray(step);
                    var to = Ray(step + 1);
                    mesh.Quad(from * (outer - thickness), to * (outer - thickness), to * outer, from * outer, color);
                }
            }
        }

        static Vector2 Ray(int step)
        {
            float angle = Mathf.PI * (1f - (float)step / Steps);
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }
    }
}
