using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>A curve over the rim: up from the stand at one airport, along at cruising height and down at the other.</summary>
    public static class FlightPath
    {
        const float HighestCruise = 2.6f;
        const float ClimbLength = 5f;
        const float PointSpacing = 0.2f;

        /// <summary>Takes the shorter way around the planet. Null when both are at the same place.</summary>
        public static Course Between(PlanetFrame frame, PlanetCoord from, PlanetCoord to)
        {
            var delta = ArcRange.SignedDelta(from.Arc, to.Arc, frame.Circumference);
            var distance = Mathf.Abs(delta);
            var steps = Mathf.CeilToInt(distance / PointSpacing);
            if (steps < 1)
                return null;
            var points = new List<Vector2>(steps + 1);
            for (int step = 0; step <= steps; step++)
            {
                var share = (float)step / steps;
                var height = Mathf.Lerp(from.Height, to.Height, share) + ClimbAt(share * distance, distance);
                points.Add(frame.Outward(from.Arc + share * delta) * (frame.Radius + height));
            }
            return new Course(points);
        }

        static float ClimbAt(float flown, float distance)
        {
            var toAirport = Mathf.Min(flown, distance - flown);
            var climb = Mathf.Min(ClimbLength, distance / 2f);
            return HighestCruise * climb / ClimbLength * Mathf.SmoothStep(0f, 1f, toAirport / climb);
        }
    }
}
