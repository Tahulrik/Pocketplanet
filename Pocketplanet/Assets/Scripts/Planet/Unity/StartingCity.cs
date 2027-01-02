using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    // Stands on the rim. Whatever the scene begins with of these is the starting city.
    public interface IStandsOnRim { }

    public static class StartingCity
    {
        // A saved city switches the starting one off before the planet may exist. The mountains must not move because of
        // that, so switched off buildings count too.
        public static List<ArcRange> Find(Vector2 center, float radius)
        {
            var frame = new PlanetFrame(center, radius);
            var ranges = new List<ArcRange>();
            foreach (var behaviour in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include))
                if (behaviour is IStandsOnRim)
                    ranges.Add(ArcRange.Centered(frame.ToCoord(behaviour.transform.position).Arc,
                        PlanetFootprint.For(behaviour.gameObject).Width, frame.Circumference));
            return ranges;
        }
    }
}
