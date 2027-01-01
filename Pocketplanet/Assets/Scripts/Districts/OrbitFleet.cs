using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed partial class OrbitFleet : IRocketLoad
{
    readonly PlanetFrame frame;
    readonly List<Satellite> satellites = new();
    readonly List<RocketFlight> climbing = new();
    readonly List<RocketFlight> shells = new();
    readonly List<EscapeCapsule> capsules = new();
    readonly HashSet<Building_PublicService_MissileSilo> sites = new();
    readonly RocketCourse satelliteCourse;
    int satellitesClimbing;
    internal float Altitude { get; }
    internal SpaceStation Station { get; }
    internal int Count => satellites.Count + satellitesClimbing;
    /// <summary>How much happier its satellites and station made everybody. It costs as much when they are shot down.</summary>
    internal int Bonus => satellites.Count * 3 + Station.Bonus;
    internal const int Limit = 4;
    const float TargetRadius = .38f;
    internal bool Full => Count >= Limit;
    internal string LastLoss { get; private set; }

    internal OrbitFleet(IPlanet planet)
    {
        frame = planet.Frame;
        var band = planet.Air.Bands[planet.Air.Bands.Count - 1];
        Altitude = Mathf.Lerp(band.Min, band.Max, .35f);
        satelliteCourse = new SatelliteCourse(frame, Altitude);
        Station = new SpaceStation(frame);
        Station.CoreChanged += RefreshSites;
    }

    internal void Register(Building_PublicService_MissileSilo site) => sites.Add(site);
    internal void Remove(Building_PublicService_MissileSilo site) => sites.Remove(site);

    void RefreshSites()
    {
        foreach (var site in sites)
            if (site != null)
                site.RefreshLoads();
    }

    internal Building_PublicService_MissileSilo Nearest(float arc)
    {
        Building_PublicService_MissileSilo result = null;
        int bestRank = 0;
        float best = float.MaxValue;
        foreach (var site in sites)
        {
            if (site == null || !site.Ready)
                continue;
            float distance = ArcRange.Distance(arc, ArcOf(site), frame.Circumference);
            int rank = Rank(site);
            if (result == null || rank > bestRank || rank == bestRank && distance < best)
            {
                result = site;
                bestRank = rank;
                best = distance;
            }
        }
        return result;
    }

    static int Rank(Building_PublicService_MissileSilo site) =>
        site.CanLaunch ? 4 : site.Rockets.HasFinished ? 3 : site.HasPad ? 2 : site.Slots.CanStillGrow ? 1 : 0;

    float ArcOf(Building_PublicService_MissileSilo site) => frame.ToCoord(site.transform.position).Arc;

    internal bool HasSpaceport
    {
        get
        {
            foreach (var site in sites)
                if (site != null && site.Slots.Has(SiloPart.SpaceplanePad))
                    return true;
            return false;
        }
    }

    /// <summary>A spaceplane this person can still catch, or null.</summary>
    internal Spaceport PortFor(CitizenBehaviour person)
    {
        if (!Station.Exists)
            return null;
        foreach (var site in sites)
            if (site != null && site.PortFor(person) is { } port)
                return port;
        return null;
    }

    internal void Escape(EscapeCapsule capsule) => capsules.Add(capsule);

    internal bool CanLaunch(Building_PublicService_MissileSilo site) => site != null && site.CanLaunch && !Full;

    internal bool CanLaunchPart(Building_PublicService_MissileSilo site, StationPart part) =>
        site != null && site.CanLaunch && Station.CanSend(part);

    internal bool Launch(Building_PublicService_MissileSilo site)
    {
        if (!CanLaunch(site) || !site.TryReleaseRocket(out var rocket))
            return false;
        satellitesClimbing++;
        LiftOff(rocket, satelliteCourse, this);
        return true;
    }

    internal bool LaunchPart(Building_PublicService_MissileSilo site, StationPart part)
    {
        if (!CanLaunchPart(site, part) || !site.TryReleaseRocket(out var rocket))
            return false;
        float arc = frame.ToCoord(rocket.Root.position).Arc;
        Station.TrySend(part, arc, out int dock);
        LiftOff(rocket, new DockCourse(frame, Station.DockAt(dock), arc), new StationLoad(this, dock));
        return true;
    }

    void LiftOff(RocketModel rocket, RocketCourse course, IRocketLoad load)
    {
        climbing.Add(new RocketFlight(frame, rocket, course, load));
        LastLoss = null;
    }

    internal void Move(float delta)
    {
        Station.Move(delta);
        foreach (var satellite in satellites)
            satellite.Move(delta);
        for (int i = shells.Count - 1; i >= 0; i--)
            if (!shells[i].FadeShell(delta))
                shells.RemoveAt(i);
        for (int i = capsules.Count - 1; i >= 0; i--)
            if (!capsules[i].Fall(delta))
                capsules.RemoveAt(i);
        for (int i = climbing.Count - 1; i >= 0; i--)
        {
            climbing[i].Climb(delta);
            if (climbing[i].Arrived)
                Arrive(i);
        }
    }

    void Arrive(int index)
    {
        var flight = climbing[index];
        climbing.RemoveAt(index);
        shells.Add(flight);
        int before = Bonus;
        flight.Load.Release(flight.Coord);
        TellCity(Bonus - before);
    }

    void IRocketLoad.Release(PlanetCoord place)
    {
        satellitesClimbing--;
        satellites.Add(new Satellite(frame, place));
    }

    void IRocketLoad.Lose() => satellitesClimbing--;

    static void TellCity(int change)
    {
        if (GameHandler.Instance != null)
            GameHandler.Instance.Mood.Feel(change);
    }

    internal bool Intercept(Vector2 before, Vector2 after, float radius)
    {
        int happiness = Bonus;
        bool hit = TryHit(new MeteorPath(before, after, radius));
        TellCity(Bonus - happiness);
        return hit;
    }

    bool TryHit(MeteorPath meteor)
    {
        if (TryDestroy(satellites, meteor, out _))
            LastLoss = "Satellite";
        else if (TryDestroy(climbing, meteor, out var flight))
        {
            LastLoss = "Rocket";
            flight.Load.Lose();
        }
        else if (Station.Hit(meteor) is { } part)
            LastLoss = part;
        else
            return false;
        return true;
    }

    static bool TryDestroy<T>(List<T> targets, MeteorPath meteor, out T destroyed) where T : class, IMeteorTarget
    {
        destroyed = null;
        for (int i = 0; i < targets.Count; i++)
        {
            if (!meteor.Meets(targets[i].Position, TargetRadius))
                continue;
            destroyed = targets[i];
            destroyed.Remove();
            targets.RemoveAt(i);
            return true;
        }
        return false;
    }

    internal void Dispose()
    {
        Station.CoreChanged -= RefreshSites;
        Station.Remove();
        RemoveAll(satellites);
        RemoveAll(climbing);
        RemoveAll(shells);
        foreach (var capsule in capsules)
            capsule.Remove();
        capsules.Clear();
    }

    static void RemoveAll<T>(List<T> targets) where T : IMeteorTarget
    {
        foreach (var target in targets)
            target.Remove();
        targets.Clear();
    }

    sealed class StationLoad : IRocketLoad
    {
        readonly OrbitFleet fleet;
        readonly int dock;

        internal StationLoad(OrbitFleet fleet, int dock)
        {
            this.fleet = fleet;
            this.dock = dock;
        }

        public void Release(PlanetCoord place)
        {
            if (!fleet.Station.TryDock(dock))
                fleet.LastLoss = "Core and wing";
        }

        public void Lose() => fleet.Station.Cancel(dock);
    }
}
