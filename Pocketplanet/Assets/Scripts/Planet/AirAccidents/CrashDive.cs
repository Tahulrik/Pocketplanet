using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>How an aircraft comes down after a hit: on in the direction it flew, and faster and faster towards the ground.</summary>
    public sealed class CrashDive
    {
        const float Gravity = 3f;
        const float FastestGlide = 3f;

        readonly PlanetFrame frame;
        readonly float glide;
        float arc;
        float height;
        float sink;

        /// <summary>The glide is the speed along the rim, negative for the other way round.</summary>
        public CrashDive(PlanetFrame frame, Vector2 place, float glide)
        {
            this.frame = frame;
            this.glide = Mathf.Clamp(glide, -FastestGlide, FastestGlide);
            var start = frame.ToCoord(place);
            arc = start.Arc;
            height = Mathf.Max(0f, start.Height);
        }

        public PlanetCoord Coord => new PlanetCoord(arc, height);
        public Vector2 Place => frame.ToWorld(Coord);
        public bool HasLanded => height <= 0f;

        /// <summary>How far its nose points down, in degrees: turned left when it glides towards higher arcs.</summary>
        public float Tilt => Mathf.Atan2(sink, Mathf.Abs(glide)) * Mathf.Rad2Deg * (glide > 0f ? 1f : -1f);

        public Vector2 Heading
        {
            get
            {
                var outward = frame.Outward(arc);
                return (Vector2.Perpendicular(outward) * glide - outward * sink).normalized;
            }
        }

        public void Tick(float seconds)
        {
            if (HasLanded)
                return;
            sink += Gravity * seconds;
            height = Mathf.Max(0f, height - sink * seconds);
            arc = ArcRange.Wrap(arc + glide * seconds, frame.Circumference);
        }
    }
}
