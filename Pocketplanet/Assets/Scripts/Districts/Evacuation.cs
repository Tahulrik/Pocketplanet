using System.Collections.Generic;
using Buildings;
using Citizens;
using Citizens.Actions;
using Citizens.Jobs;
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
    internal bool Outbreak { get; private set; }
    internal bool Danger => Outbreak || Time.time < dangerUntil;
    // A drill ends by itself when its bunker is gone.
    bool Drilling => rally != null && rally.Standing;
    internal bool Active => Drilling || Danger;
    internal bool CanClear => Drilling || (!Outbreak && Danger);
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
        if (CanClear)
            return;
        rally = bunker;
        ScanNow();
    }

    internal void AllClear()
    {
        if (!Outbreak)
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
        Outbreak = ZombieSickness.OutbreakActive;
        var drill = Drilling ? network.Joined(new[] { rally }) : null;
        if (!CheckStays(drill))
            return;
        if (Danger)
            SendInside(null);
        if (drill != null)
            SendInside(drill);
    }

    /// <summary>Returns whether a bed is free somewhere.</summary>
    bool CheckStays(List<Bunker> drill)
    {
        Count = 0;
        bool room = false;
        foreach (var bunker in network.Shelters)
        {
            bool needed = Danger || drill != null && drill.Contains(bunker);
            for (int i = bunker.Beds.Count - 1; i >= 0; i--)
            {
                var stay = bunker.Beds[i];
                bool keep = needed && !NeededOnDuty(stay.Self);
                if (!stay.Holds || !stay.Inside && !keep)
                    stay.Release();
                else if (stay.Inside && !exit.TryLeave(stay, keep))
                    Count++;
            }
            room |= bunker.HasRoom;
        }
        return room;
    }

    internal bool NeededOnDuty(CitizenBehaviour person) =>
        Outbreak && person is Citizen_Civilian resident && resident != null &&
        (resident.Job is { } job && job.Place != null && job.Place.StaffStaysOnDuty || KeptWorkers.CalledToDuty(resident));

    void SendInside(IReadOnlyList<Bunker> refuges)
    {
        FindWays(refuges);
        for (int i = 0; i < WorldObjects.People.Count && ways.Count > 0; i++)
        {
            if (WorldObjects.People[i] is not (Citizen_Civilian or Citizen_Guest) || WorldObjects.People[i] is not { } civilian || !MayTakeShelter(civilian) ||
                NearestWay(civilian, refuges != null) is not { } way)
                continue;
            civilian.CurrentAction?.StopAction();
            if (civilian.inBuilding)
                continue;
            civilian.CurrentAction = new SeekShelter(civilian, entrances, frame, way.entrance, way.bed);
            FindWays(refuges);
        }
    }

    bool MayTakeShelter(CitizenBehaviour civilian) =>
        civilian != null && civilian.stats != null && civilian.isActiveAndEnabled &&
        civilian.stats.CurrentStatus is (Status.Alive or Status.Injured) &&
        (civilian.CurrentAction is null or BuildingVisit or FreeTime or TalkAction ||
            Outbreak && civilian.CurrentAction is WaitAction { actionPaused: false }) &&
        civilian is not Citizen_Civilian { Sickness: not null } && !NeededOnDuty(civilian) &&
        civilian.CurrentAction is not WorkVisit { StaysOnDuty: true } &&
        (civilian.stats.CurrentStatus == Status.Injured || !civilian.TryGetComponent<SecretIdentity>(out var identity) || !identity.Called) &&
        !(civilian.inBuilding && civilian is Citizen_Guest { Home: AlienShip } && civilian.CurrentAction is HomeStay) &&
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
    (BunkerEntrance entrance, Bunker bed)? NearestWay(CitizenBehaviour civilian, bool drill)
    {
        (BunkerEntrance, Bunker)? best = null;
        float arc = frame.ToCoord(civilian.transform.position).Arc;
        float nearest = float.MaxValue;
        foreach (var (entrance, place, bed) in ways)
        {
            float distance = network.Distance(arc, place);
            if (distance > nearest || !drill && distance > entrance.AlarmRange || !Reach.SameLand(civilian, entrance))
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
