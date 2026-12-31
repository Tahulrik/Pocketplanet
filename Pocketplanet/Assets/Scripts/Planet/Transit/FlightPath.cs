using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>A curve over the rim: up at one airport, along at cruising height and down at the other.</summary>
    public static class FlightPath
    {
        const float TakeOffHeight = 0.6f;
        const float HighestCruise = 2.6f;
        const float ClimbLength = 4f;
        const float PointSpacing = 0.4f;

        /// <summary>Takes the shorter way around the planet. Null when both are at the same place.</summary>
        public static Course Between(PlanetFrame frame, float from, float to)
        {
            var delta = ArcRange.SignedDelta(from, to, frame.Circumference);
            var distance = Mathf.Abs(delta);
            var steps = Mathf.CeilToInt(distance / PointSpacing);
            if (steps < 1)
                return null;
            var points = new List<Vector2>(steps + 1);
            for (int step = 0; step <= steps; step++)
            {
                var share = (float)step / steps;
                var height = HeightAt(share * distance, distance);
                points.Add(frame.Outward(from + share * delta) * (frame.Radius + height));
            }
            return new Course(points);
        }

        static float HeightAt(float flown, float distance)
        {
            var toAirport = Mathf.Min(flown, distance - flown);
            var climb = Mathf.Min(ClimbLength, distance / 2f);
            var cruise = Mathf.Lerp(TakeOffHeight, HighestCruise, climb / ClimbLength);
            return Mathf.Lerp(TakeOffHeight, cruise, Mathf.SmoothStep(0f, 1f, toAirport / climb));
        }
    }
}
