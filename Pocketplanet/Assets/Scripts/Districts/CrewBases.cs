using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Gives each station the silo that its crew flies from, and keeps it there until that silo or the station is gone.</summary>
internal sealed class CrewBases
{
    const float Interval = 1f;

    readonly SpaceStations stations;
    readonly IReadOnlyCollection<Building_PublicService_MissileSilo> silos;
    float untilCheck;

    internal CrewBases(SpaceStations stations, IReadOnlyCollection<Building_PublicService_MissileSilo> silos)
    {
        this.stations = stations;
        this.silos = silos;
    }

    internal void Tick(float seconds)
    {
        untilCheck -= seconds;
        if (untilCheck > 0f || Saving.CitySaver.IsLoading)
            return;
        untilCheck = Interval;
        foreach (var station in stations.All)
            if (!station.Exists)
                station.Base?.GiveUp(station);
            else if (station.Base == null && FindFor(station) is { } silo)
                silo.TakeOn(station);
    }

    Building_PublicService_MissileSilo FindFor(SpaceStation station)
    {
        Building_PublicService_MissileSilo nearest = null;
        float shortest = float.PositiveInfinity;
        foreach (var silo in silos)
        {
            if (silo == null || !silo.Ready || silo.Lounge == null)
                continue;
            float distance = ((Vector2)silo.transform.position - station.Position).sqrMagnitude;
            if (distance >= shortest || !HasPeopleNear(silo))
                continue;
            nearest = silo;
            shortest = distance;
        }
        return nearest;
    }

    // A silo that nobody can get to would never have a crew.
    static bool HasPeopleNear(Building_PublicService_MissileSilo silo)
    {
        foreach (var person in WorldObjects.People)
            if (person is Citizen_Civilian && person != null && Reach.Connected(person, silo))
                return true;
        return false;
    }
}
