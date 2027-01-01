using System;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>An arch in the sky that fades in, drifts along and fades out. It stands behind everything but the sky.</summary>
    public sealed class Rainbow : MonoBehaviour
    {
        public const float FadeInSeconds = 5f;
        public const float FadeOutSeconds = 8f;

        // The sky has the same order, so the nearer of the two is drawn last. The sky itself stands at -7.5.
        const int SortingOrder = -11;
        const float Nearness = -8f;

        const int Steps = 48;
        const float Alpha = 0.6f;
        const float FootAlpha = 0.45f;
        const float BandShare = 0.03f;
        const float Sink = 0.6f;
        const float FootDepth = 0.5f;
        const float BrightUntil = 60f;
        const float DarkFrom = 85f;

        static readonly Color[] Bands =
        {
            new Color(0.96f, 0.32f, 0.32f), new Color(1f, 0.62f, 0.25f), new Color(1f, 0.9f, 0.36f),
            new Color(0.4f, 0.86f, 0.45f), new Color(0.36f, 0.66f, 1f), new Color(0.66f, 0.45f, 0.95f)
        };

        EffectMesh mesh;
        PlanetFrame frame;
        RainbowPath path;
        Func<Vector2, float> lightAt;
        float arc;
        float age;
        float footAngle;
        float drawnIntensity = -1f;

        public static Rainbow Show(Transform parent, PlanetFrame frame, RainbowPath path, Func<Vector2, float> lightAt,
            float startAge = 0f)
        {
            var rainbow = new GameObject("Rainbow").AddComponent<Rainbow>();
            rainbow.transform.SetParent(parent, false);
            rainbow.age = startAge;
            rainbow.Begin(frame, path, lightAt);
            return rainbow;
        }

        /// <param name="hour">Degrees the sun has moved since noon.</param>
        public static float LightAtHour(float hour) =>
            Mathf.InverseLerp(DarkFrom, BrightUntil, Mathf.Abs(Mathf.DeltaAngle(0f, hour)));

        public static float Fade(float age, float lifetime) =>
            Mathf.Clamp01(Mathf.Min(age / FadeInSeconds, (lifetime - age) / FadeOutSeconds));

        void Begin(PlanetFrame planetFrame, RainbowPath rainbowPath, Func<Vector2, float> light)
        {
            frame = planetFrame;
            path = rainbowPath;
            lightAt = light;
            arc = path.Arc;
            footAngle = AngleWhereItMeetsTheGround();
            mesh = EffectMesh.Create(transform, "Arch", SortingOrder);
            Apply();
        }

        // The ground curves away, so the arch goes on past a half circle until both feet are below the rim.
        float AngleWhereItMeetsTheGround()
        {
            float centre = frame.Radius - Sink;
            float foot = frame.Radius - FootDepth;
            float cosine = (foot * foot - centre * centre - path.Radius * path.Radius) / (2f * centre * path.Radius);
            return Mathf.Acos(Mathf.Clamp(cosine, -1f, 1f));
        }

        void Update()
        {
            age += Time.deltaTime;
            arc = ArcRange.Wrap(arc + path.Speed * Time.deltaTime, frame.Circumference);
            if (age >= path.Lifetime)
                Destroy(gameObject);
            else
                Apply();
        }

        void Apply()
        {
            Vector3 place = frame.ToWorld(new PlanetCoord(arc, -Sink));
            place.z = Nearness;
            transform.SetPositionAndRotation(place, frame.UprightRotation(arc));
            Draw(Fade(age, path.Lifetime) * lightAt(transform.position));
        }

        void Draw(float intensity)
        {
            if (Mathf.Approximately(intensity, drawnIntensity))
                return;
            drawnIntensity = intensity;
            if (intensity > 0f)
                DrawArch(intensity);
            mesh.Present();
        }

        void DrawArch(float intensity)
        {
            float thickness = path.Radius * BandShare;
            for (int step = 0; step < Steps; step++)
            {
                var from = Ray(step);
                var to = Ray(step + 1);
                float alpha = Alpha * intensity * Mathf.Lerp(FootAlpha, 1f, from.y);
                for (int band = 0; band < Bands.Length; band++)
                {
                    var color = Bands[band];
                    color.a = alpha;
                    float outer = path.Radius - band * thickness;
                    float inner = outer - thickness;
                    mesh.Quad(from * inner, to * inner, to * outer, from * outer, color);
                }
            }
        }

        Vector2 Ray(int step)
        {
            float angle = Mathf.Lerp(-footAngle, footAngle, (float)step / Steps);
            return new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
        }
    }
}
