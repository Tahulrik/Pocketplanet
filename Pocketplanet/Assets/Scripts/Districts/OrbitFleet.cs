using System.Collections.Generic;
using System.Linq;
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
    internal SpaceStations Stations { get; }
    internal MonsterWatch Monster { get; } = new();
    internal LaserDefence Lasers { get; }
    internal OrbitalHazards Hazards { get; }
    internal OrbitWreckage Wreckage { get; }
    internal IEnumerable<Building_PublicService_MissileSilo> Silos => sites;
    readonly CrewBases bases;
    internal int Count => satellites.Count + satellitesClimbing;
    /// <summary>Those that have reached orbit.</summary>
    internal int Satellites => satellites.Count;
    internal const int Limit = 4;
    const float TargetRadius = .38f;
    internal bool Full => Count >= Limit;
    internal string LastLoss { get; private set; }
    internal string LossCause { get; private set; }

    internal OrbitFleet(IPlanet planet)
    {
        frame = planet.Frame;
        var band = planet.Air.Bands[planet.Air.Bands.Count - 1];
        Altitude = Mathf.Lerp(band.Min, band.Max, .35f);
        satelliteCourse = new SatelliteCourse(frame, Altitude);
        Stations = new SpaceStations(frame);
        Stations.CoreChanged += RefreshSites;
        Stations.Abandoned += BringDown;
        Lasers = new LaserDefence(frame, Stations);
        Hazards = new OrbitalHazards(frame, this, satellites);
        Wreckage = new OrbitWreckage(frame, this);
        bases = new CrewBases(Stations, sites);
    }

    /// <summary>Each to the silo they came from.</summary>
    void BringDown(SpaceStation station, List<SpaceTrip> people)
    {
        foreach (var group in people.Where(trip => trip.Exists).GroupBy(trip => trip.Silo))
        {
            var ground = group.Key != null ? group.Key.transform.position : group.First().Self.transform.position;
            Escape(new EscapeCapsule(frame, frame.ToCoord(station.Position), frame.ToCoord(ground), group.ToList(), 0));
        }
    }

    /// <summary>For a silo that is gone: nobody could fetch its people any more.</summary>
    internal void BringHome(Building_PublicService_MissileSilo silo)
    {
        foreach (var station in Stations.All)
        {
            if (!station.Cabin.Holds(silo))
                continue;
            var people = station.Cabin.Aboard.Where(trip => trip.Silo == silo).ToList();
            foreach (var trip in people)
                station.Cabin.Release(trip);
            BringDown(station, people);
        }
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

    /// <summary>A waiting room for a spaceplane that this person can go to, or null.</summary>
    internal SpaceLounge LoungeFor(CitizenBehaviour person)
    {
        if (!Stations.Any)
            return null;
        foreach (var site in sites)
            if (site != null && site.Lounge is { } lounge && lounge.Accepts(person))
                return lounge;
        return null;
    }

    internal void Escape(EscapeCapsule capsule) => capsules.Add(capsule);

    internal bool CanLaunch(Building_PublicService_MissileSilo site) => site != null && site.CanLaunch && !Full;

    internal bool CanLaunchPart(Building_PublicService_MissileSilo site, StationPart part) =>
        site != null && site.CanLaunch && Stations.CanSend(part);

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
        Stations.TrySend(part, arc, out var station, out int dock);
        LiftOff(rocket, new DockCourse(frame, station.DockAt(dock), arc), new StationLoad(this, station, dock));
        return true;
    }

    void LiftOff(RocketModel rocket, RocketCourse course, IRocketLoad load)
    {
        climbing.Add(new RocketFlight(frame, rocket, course, load));
        LastLoss = null;
        LossCause = null;
    }

    internal void Move(float delta)
    {
        bases.Tick(delta);
        Stations.Move(delta);
        Lasers.Tick(delta);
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
        Wreckage.Tick(delta);
        Hazards.Tick(delta);
    }

    void Arrive(int index)
    {
        var flight = climbing[index];
        climbing.RemoveAt(index);
        shells.Add(flight);
        flight.Load.Release(flight.Coord);
        AudioManager.Active?.At(Cue.Separation, flight.Position, .35f);
    }

    void IRocketLoad.Release(PlanetCoord place)
    {
        satellitesClimbing--;
        satellites.Add(new Satellite(frame, place));
    }

    void IRocketLoad.Lose() => satellitesClimbing--;

    internal bool Intercept(Vector2 before, Vector2 after, float radius) =>
        Strike(new MeteorPath(before, after, radius), "a meteor");

    internal bool HitByDebris(MeteorPath path) => Strike(path, "space debris");

    internal bool HitByFragment(MeteorPath path, SpaceStation source) =>
        Strike(path, "falling debris", secondary: true, source);

    internal bool HitByFlare(Vector2 point)
    {
        if (Stations.Hit(new MeteorPath(point, point, 0)) is not { } loss)
            return false;
        LosePart(loss, secondary: false);
        LossCause = "a solar flare";
        return true;
    }

    void LosePart(StationLoss loss, bool secondary)
    {
        LastLoss = StationArt.NameOf(loss.Part);
        Wreckage.Scatter(loss.Position, secondary || loss.Shielded ? null : .7f, loss.Station);
    }

    bool Strike(MeteorPath meteor, string cause, bool secondary = false, SpaceStation source = null)
    {
        bool wasFull = Full;
        bool stationsWereFull = Stations.Full;
        if (TryDestroy(satellites, meteor, out _, out var position))
        {
            LastLoss = "Satellite";
            Wreckage.Scatter(position, secondary ? null : Satellite.Speed);
        }
        else if (TryDestroy(climbing, meteor, out var flight, out position))
        {
            LastLoss = "Rocket";
            Wreckage.Scatter(position, secondary ? null : 1.8f);
            flight.Load.Lose();
        }
        else if (TryHitPlane(meteor))
            LastLoss = "Spaceplane";
        else if (Stations.Hit(meteor, source) is { } loss)
            LosePart(loss, secondary);
        else
            return false;
        LossCause = cause;
        // Only when it frees a place: a refresh closes the panel the player is using.
        if (wasFull != Full || stationsWereFull != Stations.Full)
            RefreshSites();
        return true;
    }

    bool TryHitPlane(MeteorPath meteor)
    {
        foreach (var site in sites)
            if (site != null && site.TryHitPlane(meteor))
                return true;
        return false;
    }

    static bool TryDestroy<T>(List<T> targets, MeteorPath meteor, out T destroyed, out Vector2 position) where T : class, IMeteorTarget
    {
        destroyed = null;
        position = default;
        for (int i = 0; i < targets.Count; i++)
        {
            if (!meteor.Meets(targets[i].Position, TargetRadius))
                continue;
            destroyed = targets[i];
            position = destroyed.Position;
            destroyed.Remove();
            targets.RemoveAt(i);
            return true;
        }
        return false;
    }

    internal void Dispose()
    {
        Stations.CoreChanged -= RefreshSites;
        Stations.Abandoned -= BringDown;
        Hazards.Dispose();
        Wreckage.Dispose();
        Lasers.Dispose();
        Stations.Remove();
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
        readonly SpaceStation station;
        readonly int dock;

        internal StationLoad(OrbitFleet fleet, SpaceStation station, int dock)
        {
            this.fleet = fleet;
            this.station = station;
            this.dock = dock;
        }

        public void Release(PlanetCoord place)
        {
            if (!station.TryDock(dock))
            {
                fleet.LastLoss = "Core and wing";
                fleet.LossCause = null;
            }
        }

        public void Lose() => station.Cancel(dock);
    }
}
