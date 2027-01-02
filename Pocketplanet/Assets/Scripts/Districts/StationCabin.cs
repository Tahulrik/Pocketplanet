using System.Collections.Generic;
using Citizens;

/// <summary>The people who stay on a station when their plane flies home: its crew, and whoever is being cared for.</summary>
internal sealed class StationCabin
{
    readonly SpaceStation station;
    readonly List<SpaceTrip> aboard = new();
    readonly List<CitizenBehaviour> crew = new();

    internal StationCabin(SpaceStation station) => this.station = station;

    internal IReadOnlyList<SpaceTrip> Aboard => aboard;

    internal bool AnyoneOnDuty
    {
        get
        {
            foreach (var trip in aboard)
                if (trip.IsOnDuty)
                    return true;
            return false;
        }
    }

    internal IReadOnlyList<CitizenBehaviour> Crew
    {
        get
        {
            crew.Clear();
            foreach (var trip in aboard)
                if (trip.IsOnDuty)
                    crew.Add(trip.Self);
            return crew;
        }
    }

    internal void Enter(SpaceTrip trip)
    {
        trip.Station = station;
        aboard.Add(trip);
    }

    internal void Forget() => aboard.RemoveAll(trip => !trip.Exists);

    internal bool Holds(Building_PublicService_MissileSilo silo)
    {
        foreach (var trip in aboard)
            if (trip.Silo == silo)
                return true;
        return false;
    }

    /// <summary>How many wait for a plane of this silo.</summary>
    internal int Waiting(Building_PublicService_MissileSilo silo)
    {
        int waiting = 0;
        foreach (var trip in aboard)
            if (trip.Silo == silo && IsOver(trip))
                waiting++;
        return waiting;
    }

    internal void TakeHome(Building_PublicService_MissileSilo silo, List<SpaceTrip> plane, int seats)
    {
        for (int i = 0; i < aboard.Count && plane.Count < seats;)
        {
            if (aboard[i].Silo == silo && IsOver(aboard[i]))
                plane.Add(Release(i));
            else
                i++;
        }
    }

    internal void Release(SpaceTrip trip)
    {
        int index = aboard.IndexOf(trip);
        if (index >= 0)
            Release(index);
    }

    SpaceTrip Release(int index)
    {
        var trip = aboard[index];
        aboard.RemoveAt(index);
        trip.Station = null;
        station.Modules.Discharge(trip);
        return trip;
    }

    bool IsOver(SpaceTrip trip) => trip.Job != null ? !trip.IsOnDuty : !station.IsStaffed || !trip.NeedsCare;
}
