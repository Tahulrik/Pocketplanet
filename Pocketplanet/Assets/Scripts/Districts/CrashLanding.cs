using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Puts the people from a wreck on the ground below it, or on the nearest shore, fainted and side by side.</summary>
internal static class CrashLanding
{
    const float FlungApart = .25f;

    internal static void Scatter(IReadOnlyList<CitizenBehaviour> people, PlanetFrame frame, float arc)
    {
        var ground = Reach.Land.Within(Reach.Land.Shore(arc), FlungApart * people.Count / 2f);
        for (int i = 0; i < people.Count; i++)
            Fling(people[i], frame, ArcRange.Wrap(ground.Start + ground.Length * (i + 1) / (people.Count + 1), frame.Circumference));
    }

    /// <summary>For those who are still hidden aboard.</summary>
    internal static void Surface(IEnumerable<SubwayRider> riders, PlanetFrame frame, float arc)
    {
        var people = new List<CitizenBehaviour>();
        foreach (var rider in riders)
        {
            if (!rider.Exists)
                continue;
            rider.Surface(frame.ToWorld(new PlanetCoord(Reach.Land.Shore(arc), 0f)));
            people.Add(rider.Person);
        }
        Scatter(people, frame, arc);
    }

    static void Fling(CitizenBehaviour person, PlanetFrame frame, float arc)
    {
        Vector3 ground = frame.ToWorld(new PlanetCoord(arc, 0f));
        ground.z = person.transform.position.z;
        person.transform.position = ground;
        person.stats.TakeDamage(person.stats.MaxHealth);
    }
}
