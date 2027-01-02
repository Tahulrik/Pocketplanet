using System;
using System.Collections.Generic;
using Citizens;
using Citizens.Jobs;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

internal readonly struct StationLoss
{
    internal readonly SpaceStation Station;
    internal readonly Vector2 Position;
    internal readonly StationPart Part;
    internal readonly bool Shielded;

    internal StationLoss(SpaceStation station, int dock, StationPart part)
    {
        Station = station;
        Position = station.DockPoint(dock);
        Part = part;
        Shielded = part == StationPart.Shield && station.IsStaffed;
    }
}

internal sealed partial class SpaceStation
{
    internal const float Altitude = 7.5f;
    internal const float Width = 4.8f;
    /// <summary>The work slots in the core.</summary>
    internal const int Posts = 2;
    internal const int GardenBoost = 15;
    const float UnfoldSeconds = .6f;
    const float FoldedScale = .3f;
    const int CoreOrder = 155;
    const float PartRadius = .8f;

    readonly PlanetFrame frame;
    readonly StationPlan plan = new();
    readonly Transform[] modules = new Transform[StationPlan.Places];
    readonly StationWindows[] windows = new StationWindows[StationPlan.Places];
    readonly List<CitizenBehaviour> patients = new();
    readonly StationShield shield = new();
    Transform body;

    internal event Action CoreChanged;
    /// <summary>These people have to come down at once.</summary>
    internal event Action<SpaceStation, List<SpaceTrip>> Abandoned;

    internal SpaceStation(PlanetFrame frame)
    {
        this.frame = frame;
        Cabin = new StationCabin(this);
    }

    internal StationCabin Cabin { get; }
    internal StationSystems Modules { get; } = new();
    /// <summary>The silo its crew flies from, or null without one.</summary>
    internal Building_PublicService_MissileSilo Base { get; set; }
    internal bool IsStaffed => !LabourMarket.StaffNeeded || Cabin.AnyoneOnDuty;
    /// <summary>Whether its modules do anything.</summary>
    internal bool Works => Exists && IsStaffed;
    internal bool Welcomes => Works && HasHabitation;
    /// <summary>Right after the city was opened the crew may still be on its way.</summary>
    internal int Laboratories => Works || Base != null && Base.HasCrewFor(this) ? plan.Count(StationPart.Laboratory) : 0;
    bool NeedsCrewFlights => Base != null && LabourMarket.StaffNeeded;
    internal bool CanReceivePlanes => HasHabitation || Exists && NeedsCrewFlights;

    internal bool Exists => plan.HasCore;
    internal int Wings => plan.Wings;
    int Beds => plan.Count(StationPart.Habitation) * Spaceport.Seats;
    // Added to what every visitor takes home.
    internal int VisitBoost => !IsStaffed ? 0 : plan.Count(StationPart.Garden) * GardenBoost;
    internal float Arc { get; private set; }
    internal Vector2 Position => frame.ToWorld(new PlanetCoord(Arc, Altitude));
    /// <summary>Its core is there or on its way.</summary>
    internal bool IsClaimed => !plan.CanSend(StationPart.Core);
    internal bool CanSend(StationPart part) => plan.CanSend(part);
    internal bool HasHabitation => Beds > 0;
    internal bool HasFreeBerth => plan.HasFreeBerth || NeedsCrewFlights && plan.HasFreeCoreBerth;
    internal Berth Reserve() => plan.Reserve() ?? (NeedsCrewFlights ? plan.ReserveCore() : null);

    /// <summary>Whether they stay when the plane flies home: crew, and visitors who get a bed.</summary>
    internal bool TryKeep(SpaceTrip trip)
    {
        if (trip.Job == null && !(Works && Modules.TryAdmit(trip)))
            return false;
        Receive(trip);
        return true;
    }

    internal void Receive(SpaceTrip trip) => Cabin.Enter(trip);

    internal void Release(Berth berth)
    {
        ClearVisitors(berth);
        plan.Release(berth);
    }

    internal void ClearVisitors(Berth berth) => ShowVisitors(berth, Array.Empty<CitizenBehaviour>());

    internal void ShowVisitors(Berth berth, IReadOnlyList<CitizenBehaviour> visitors)
    {
        if (body != null && berth is { Lost: false } && berth.Dock != StationPlan.CoreDock)
            windows[berth.Dock]?.Show(visitors);
    }

    internal Vector2 BerthPoint(Berth berth) => PointAt(StationArt.Berth(
        berth.Dock == StationPlan.CoreDock && plan.IsDocked(StationArt.BottomDock) ? StationArt.BottomDock : berth.Dock));
    internal bool Is(GameObject target) => body != null && body.gameObject == target;

    internal bool TrySend(StationPart part, float arc, out int dock)
    {
        if (!plan.TrySend(part, out dock))
            return false;
        if (part == StationPart.Core)
            Arc = arc;
        return true;
    }

    internal Vector2 DockPoint(int dock) => PointAt(StationArt.Dock(dock));
    internal PlanetCoord DockAt(int dock) => frame.ToCoord(DockPoint(dock));

    Vector2 PointAt(Vector2 offset) => Position + (Vector2)(frame.UprightRotation(Arc) * offset);

    internal bool TryDock(int dock)
    {
        bool docked = plan.TryDock(dock);
        if (docked)
            AddModule(dock);
        if (docked && dock == StationPlan.CoreDock)
            CoreChanged?.Invoke();
        return docked;
    }

    internal void Cancel(int dock) => plan.Cancel(dock);

    internal void Move(float delta)
    {
        Cabin.Forget();
        if (body == null)
            return;
        if (Works)
            Modules.Run(delta);
        ShowPeople();
        body.position = frame.ToWorld(new PlanetCoord(Arc, Altitude));
        foreach (var module in modules)
            if (module != null)
                module.localScale = Vector3.one * Mathf.MoveTowards(module.localScale.x, 1, delta * (1 - FoldedScale) / UnfoldSeconds);
        shield.Move(body, IsStaffed && plan.Count(StationPart.Shield) > 0, delta);
    }

    void ShowPeople()
    {
        windows[StationPlan.CoreDock]?.Show(Cabin.Crew);
        for (int dock = StationPlan.CoreDock + 1; dock < StationPlan.Places; dock++)
        {
            if (Modules.BayAt(dock) is not { } bay)
                continue;
            patients.Clear();
            foreach (var patient in bay.Patients)
                if (patient.Exists)
                    patients.Add(patient.Self);
            windows[dock]?.Show(patients);
        }
    }

    internal StationLoss? Hit(MeteorPath meteor)
    {
        if (!Meets(meteor))
            return null;
        int lost = plan.TakeHit(IsStaffed);
        var loss = new StationLoss(this, lost, plan.PartAt(lost));
        if (loss.Shielded)
            shield.Flash();
        Abandon(lost);
        if (lost == StationPlan.CoreDock)
        {
            Remove();
            CoreChanged?.Invoke();
        }
        else
        {
            windows[lost] = null;
            Discard(modules[lost]);
        }
        return loss;
    }

    void Abandon(int lost)
    {
        var leaving = new List<SpaceTrip>(lost == StationPlan.CoreDock ? Cabin.Aboard : Modules.Remove(lost));
        foreach (var trip in leaving)
            Cabin.Release(trip);
        if (leaving.Count > 0)
            Abandoned?.Invoke(this, leaving);
    }

    string CrewState => !LabourMarket.StaffNeeded ? "" : Base == null ? "No crew: needs a silo with a spaceplane\n"
        : $"Crew {Cabin.Crew.Count} / {Posts}{(IsStaffed ? "" : " · Nothing works without crew")}\n";

    internal string Describe() =>
        $"{CrewState}Wings {Wings} / {StationPlan.Places - 1} · Free docks {plan.FreeDocks}\nVisitors {plan.Visitors} / {Beds}{Extras}";

    string Extras => (VisitBoost > 0 ? $"\nGardens: +{VisitBoost} per trip" : "")
        + (plan.Count(StationPart.Shield) is var shields and > 0 ? $"\nShields: {shields}" : "")
        + (Laboratories is var laboratories and > 0 ? $"\nLaboratories: +{laboratories * PointRates.PerLaboratory} per daily award" : "")
        + Modules.Describe();

    internal void Remove()
    {
        shield.Remove();
        Array.Clear(windows, 0, windows.Length);
        Discard(body);
        body = null;
    }

    bool Meets(MeteorPath meteor)
    {
        if (body == null)
            return false;
        for (int dock = 0; dock < StationPlan.Places; dock++)
            if (plan.IsDocked(dock) && meteor.Meets(body.TransformPoint(StationArt.Dock(dock)), PartRadius))
                return true;
        return false;
    }

    void AddModule(int dock, float charge = 0f)
    {
        if (body == null)
        {
            body = new GameObject("Space station").transform;
            body.SetPositionAndRotation(frame.ToWorld(new PlanetCoord(Arc, Altitude)), frame.UprightRotation(Arc));
            body.gameObject.AddComponent<AirborneAgent>().SetTags("Station");
        }
        var part = plan.PartAt(dock);
        var picture = new GameObject(StationArt.NameOf(part)).AddComponent<SpriteRenderer>();
        picture.sprite = StationArt.Picture(part);
        picture.gameObject.AddComponent<SortingGroup>().sortingOrder = CoreOrder + (dock == StationPlan.CoreDock ? 0 : 1);
        modules[dock] = picture.transform;
        picture.transform.SetParent(body, false);
        picture.transform.localPosition = StationArt.Dock(dock);
        picture.transform.localScale = Vector3.one * FoldedScale;
        Modules.Add(dock, part, charge);
        windows[dock] = StationWindows.For(part, picture);
        StationFinish.Fit(part, picture);
    }

    static void Discard(Transform part)
    {
        if (part == null)
            return;
        part.gameObject.SetActive(false);
        Object.Destroy(part.gameObject);
    }
}
