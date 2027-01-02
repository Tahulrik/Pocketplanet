using System.Collections.Generic;
using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class Evacuation
{
    readonly ShelterNetwork network;
    readonly EntranceRoutes entrances;
    readonly ShelterExit exit;
    readonly List<(BunkerEntrance entrance, float arc, Bunker bed)> ways = new();
    readonly PlanetFrame frame;
    float dangerUntil;
    float trafficStopsUntil;
    float nextScan;
    Bunker rally;
    internal int Count { get; private set; }
    internal bool Danger => Time.time < dangerUntil;
    // A drill ends by itself when its bunker is gone.
    bool Drilling => rally != null && rally.Standing;
    internal bool Active => Drilling || Danger;
    internal bool StopsTraffic => Drilling || Time.time < trafficStopsUntil;

    internal Evacuation(ShelterNetwork network, EntranceRoutes entrances, PlanetFrame frame)
    {
        this.network = network;
        this.entrances = entrances;
        this.frame = frame;
        exit = new ShelterExit(entrances, frame);
    }

    internal void Alert(float seconds)
    {
        AlertOfFire(seconds);
        trafficStopsUntil = Mathf.Max(trafficStopsUntil, Time.time + seconds);
    }

    // People take shelter from a fire nearby, but one distant fire doesn't stop the trains.
    internal void AlertOfFire(float seconds)
    {
        if (!Active)
            nextScan = 0;
        dangerUntil = Mathf.Max(dangerUntil, Time.time + seconds);
    }

    internal void CallDrill(Bunker bunker)
    {
        if (Active)
            return;
        rally = bunker;
        ScanNow();
    }

    internal void AllClear()
    {
        dangerUntil = trafficStopsUntil = 0;
        rally = null;
        ScanNow();
    }

    void ScanNow()
    {
        nextScan = 0;
        Tick();
    }

    internal void Tick()
    {
        if (!Drilling)
            rally = null;
        if (Time.time < nextScan)
            return;
        nextScan = Time.time + .4f;
        if (CheckStays() && Active)
            SendInside();
    }

    /// <summary>Returns whether a bed is free somewhere.</summary>
    bool CheckStays()
    {
        Count = 0;
        bool room = false;
        foreach (var bunker in network.Shelters)
        {
            for (int i = bunker.Beds.Count - 1; i >= 0; i--)
            {
                var stay = bunker.Beds[i];
                if (!Continues(stay))
                    stay.Release();
                else if (stay.Inside && !exit.TryLeave(stay, Active))
                    Count++;
            }
            room |= bunker.HasRoom;
        }
        return room;
    }

    bool Continues(SeekShelter stay) => stay.Holds && (stay.Inside || Active);

    void SendInside()
    {
        var refuges = Drilling ? network.Joined(new[] { rally }) : null;
        FindWays(refuges);
        for (int i = 0; i < WorldObjects.People.Count && ways.Count > 0; i++)
        {
            if (WorldObjects.People[i] is not (Citizen_Civilian or Citizen_Guest) || WorldObjects.People[i] is not { } civilian || !MayTakeShelter(civilian) ||
                NearestWay(civilian) is not { } way)
                continue;
            civilian.CurrentAction?.StopAction();
            if (civilian.inBuilding)
                continue;
            civilian.CurrentAction = new SeekShelter(civilian, entrances, frame, way.entrance, way.bed);
            FindWays(refuges);
        }
    }

    static bool MayTakeShelter(CitizenBehaviour civilian) =>
        civilian != null && civilian.stats != null && civilian.isActiveAndEnabled &&
        civilian.stats.CurrentStatus is (Status.Alive or Status.Injured) &&
        (civilian.stats.CurrentStatus == Status.Injured || !civilian.TryGetComponent<SecretIdentity>(out var identity) || !identity.Called) &&
        civilian.CurrentAction is not WorkVisit { StaysOnDuty: true } &&
        !(civilian.inBuilding && civilian is Citizen_Guest { Home: AlienShip } && civilian.CurrentAction is HomeStay) &&
        civilian.CurrentAction is (null or BuildingVisit or FreeTime or TalkAction) &&
        !civilian.Travel.Riding && (!civilian.inBuilding || civilian.CurrentAction is BuildingVisit);

    // In a drill only the chosen bunkers count.
    void FindWays(IReadOnlyList<Bunker> refuges)
    {
        ways.Clear();
        foreach (var route in entrances.All)
            if (route.Open && FreeBed(route, refuges) is { } bed)
                ways.Add((route.Entrance, route.Arc, bed));
    }

    // Everyone joins a drill. Otherwise people only run to an entrance nearby.
    (BunkerEntrance entrance, Bunker bed)? NearestWay(CitizenBehaviour civilian)
    {
        (BunkerEntrance, Bunker)? best = null;
        float arc = frame.ToCoord(civilian.transform.position).Arc;
        float nearest = float.MaxValue;
        foreach (var (entrance, place, bed) in ways)
        {
            float distance = network.Distance(arc, place);
            if (distance > nearest || !Drilling && distance > entrance.AlarmRange || !Reach.SameLand(civilian, entrance))
                continue;
            nearest = distance;
            best = (entrance, bed);
        }
        return best;
    }

    static Bunker FreeBed(EntranceRoute route, IReadOnlyList<Bunker> refuges)
    {
        var choices = refuges ?? route.Reached;
        for (int i = 0; i < choices.Count; i++)
            if (choices[i].HasRoom && route.Reaches(choices[i]))
                return choices[i];
        return null;
    }
}
