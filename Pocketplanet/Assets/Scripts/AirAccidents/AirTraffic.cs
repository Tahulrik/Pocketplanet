using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Every aircraft on the planet.</summary>
internal static class AirTraffic
{
    const float AircraftRadius = .2f;

    static readonly List<IAircraft> all = new();

    internal static void Enter(IAircraft aircraft) => all.Add(aircraft);
    internal static void Leave(IAircraft aircraft) => all.Remove(aircraft);

    /// <summary>Whether a falling meteor hits an aircraft, which then crashes.</summary>
    internal static bool Intercept(Vector2 before, Vector2 after, float radius)
    {
        var meteor = new MeteorPath(before, after, radius);
        foreach (var aircraft in all)
            if (aircraft.InTheAir is { } place && meteor.Meets(place, AircraftRadius))
            {
                aircraft.BringDown();
                return true;
            }
        return false;
    }

    /// <summary>The nearest aircraft in the air within this distance along the rim, or null.</summary>
    internal static IAircraft Near(PlanetFrame frame, float arc, float reach)
    {
        IAircraft nearest = null;
        foreach (var aircraft in all)
        {
            if (aircraft.InTheAir is not { } place)
                continue;
            float distance = ArcRange.Distance(frame.ToCoord(place).Arc, arc, frame.Circumference);
            if (distance > reach)
                continue;
            nearest = aircraft;
            reach = distance;
        }
        return nearest;
    }

    internal static Military.WarMachine DeployedWeapon()
    {
        foreach (var aircraft in all)
            if (aircraft is Military.WarMachine machine && machine != null && machine.Exposed)
                return machine;
        return null;
    }

    internal static IEnumerable<Airliner> Airliners
    {
        get
        {
            foreach (var aircraft in all)
                if (aircraft is Airliner airliner)
                    yield return airliner;
        }
    }

    internal static bool HasPlaneInTrouble
    {
        get
        {
            foreach (var aircraft in all)
                if (aircraft is Airliner { IsInTrouble: true })
                    return true;
            return false;
        }
    }
}
