using System;
using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>The space stations in orbit. Parts and planes go to the nearest one that has room for them.</summary>
internal sealed partial class SpaceStations
{
    internal const int Limit = 2;
    const float Gap = 1f;

    static readonly StationPart[] CoreOnly = { StationPart.Core };
    static readonly StationPart[] AllParts = { StationPart.Core, StationPart.Habitation, StationPart.Garden, StationPart.Shield,
        StationPart.Laboratory, StationPart.Laser, StationPart.MedicalBay };

    readonly PlanetFrame frame;
    readonly SpaceStation[] stations = new SpaceStation[Limit];
    int shown;

    internal event Action CoreChanged;
    internal event Action<SpaceStation, List<SpaceTrip>> Abandoned;

    internal SpaceStations(PlanetFrame frame)
    {
        this.frame = frame;
        for (int i = 0; i < Limit; i++)
        {
            stations[i] = new SpaceStation(frame);
            stations[i].CoreChanged += () => CoreChanged?.Invoke();
            stations[i].Abandoned += (station, people) => Abandoned?.Invoke(station, people);
        }
    }

    internal IReadOnlyList<SpaceStation> All => stations;
    internal bool Any => Array.Exists(stations, station => station.Exists);
    internal bool CanReceivePlanes => Array.Exists(stations, station => station.CanReceivePlanes);
    /// <summary>Visitors can stay somewhere.</summary>
    internal bool Welcomes => Array.Exists(stations, station => station.Welcomes);
    internal int Laboratories
    {
        get
        {
            int laboratories = 0;
            foreach (var station in stations)
                laboratories += station.Laboratories;
            return laboratories;
        }
    }

    /// <summary>Also counts a core that is still on its way.</summary>
    internal int Count
    {
        get
        {
            int count = 0;
            foreach (var station in stations)
                if (station.IsClaimed)
                    count++;
            return count;
        }
    }

    internal bool Full => Count >= Limit;
    internal IReadOnlyList<StationPart> Loads => Any ? AllParts : CoreOnly;
    /// <summary>The one the camera turns to.</summary>
    internal SpaceStation Shown => stations[shown];

    internal int Wings
    {
        get
        {
            int wings = 0;
            foreach (var station in stations)
                wings += station.Wings;
            return wings;
        }
    }

    internal bool CanSend(StationPart part) => Array.Exists(stations, station => station.CanSend(part));

    internal bool TrySend(StationPart part, float launchArc, out SpaceStation station, out int dock)
    {
        dock = StationPlan.None;
        station = Nearest(launchArc, candidate => candidate.CanSend(part));
        if (station == null || !station.TrySend(part, part == StationPart.Core ? FreeArc(launchArc) : launchArc, out dock))
            return false;
        shown = Array.IndexOf(stations, station);
        return true;
    }

    /// <summary>Where a plane of this silo flies next. With two stations it visits them in turn.</summary>
    internal SpaceStation NextFor(Building_PublicService_MissileSilo silo, float arc, SpaceStation last) =>
        Nearest(arc, station => station != last && IsFor(station, silo) && station.Base == silo)
        ?? Nearest(arc, station => station != last && IsFor(station, silo))
        ?? (last != null && IsFor(last, silo) ? last : null);

    static bool IsFor(SpaceStation station, Building_PublicService_MissileSilo silo) =>
        station.HasFreeBerth && (station.Base == silo || station.Welcomes || station.Cabin.Holds(silo));

    internal SpaceStation At(GameObject target) => Array.Find(stations, station => station.Is(target));

    internal StationLoss? Hit(MeteorPath meteor, SpaceStation except = null)
    {
        foreach (var station in stations)
            if (station != except && station.Hit(meteor) is { } part)
                return part;
        return null;
    }

    internal void Move(float delta)
    {
        foreach (var station in stations)
            station.Move(delta);
    }

    internal void Remove()
    {
        foreach (var station in stations)
            station.Remove();
    }

    SpaceStation Nearest(float arc, Predicate<SpaceStation> fits)
    {
        SpaceStation nearest = null;
        foreach (var station in stations)
            if (fits(station) && (nearest == null || Distance(arc, station) < Distance(arc, nearest)))
                nearest = station;
        return nearest;
    }

    float Distance(float arc, SpaceStation station) => ArcRange.Distance(arc, station.Arc, frame.Circumference);

    // Above the launch pad, or just beside the other station when that one hangs there.
    float FreeArc(float launchArc)
    {
        float apart = (SpaceStation.Width + Gap) * frame.Radius / (frame.Radius + SpaceStation.Altitude);
        foreach (var station in stations)
        {
            if (!station.IsClaimed || Distance(launchArc, station) >= apart)
                continue;
            float side = ArcRange.SignedDelta(station.Arc, launchArc, frame.Circumference) < 0 ? -1 : 1;
            return ArcRange.Wrap(station.Arc + side * apart, frame.Circumference);
        }
        return launchArc;
    }
}
