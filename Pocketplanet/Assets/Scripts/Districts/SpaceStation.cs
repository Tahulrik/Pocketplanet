using System;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

internal sealed partial class SpaceStation
{
    const float Altitude = 7.5f;
    const int CoreHappiness = 3;
    const int VisitorHappiness = 3;
    const int MostVisitorHappiness = 12;
    const float UnfoldSeconds = .6f;
    const float FoldedScale = .3f;
    const float BobHeight = .05f;
    const int CoreOrder = 155;
    const float PartRadius = .8f;
    static readonly float[] AlongTruss = { -2.95f, -1.56f, 0, 1.56f, 2.95f };

    readonly PlanetFrame frame;
    readonly StationPlan plan = new();
    readonly Transform[] modules = new Transform[StationPlan.Places];
    Transform body;

    internal event Action CoreChanged;

    internal SpaceStation(PlanetFrame frame) => this.frame = frame;

    internal bool Exists => plan.HasCore;
    internal int Bonus => plan.HasCore
        ? CoreHappiness + Mathf.Min(MostVisitorHappiness, plan.Visitors * VisitorHappiness) : 0;
    internal int Wings => plan.Count(StationPart.Habitation);
    internal float Arc { get; private set; }
    internal Vector2 Position => frame.ToWorld(new PlanetCoord(Arc, Altitude));
    internal StationPart NextPart => plan.HasCore ? StationPart.Habitation : StationPart.Core;
    internal bool CanSend(StationPart part) => plan.CanSend(part);
    internal bool HasFreeBerth => plan.HasFreeBerth;
    internal Berth Reserve() => plan.Reserve();
    internal void Release(Berth berth) => plan.Release(berth);
    internal Vector2 BerthPoint(Berth berth) => PointAt(StationArt.Berth(berth.Dock));
    internal bool Is(GameObject target) => body != null && body.gameObject == target;

    internal bool TrySend(StationPart part, float launchArc, out int dock)
    {
        if (!plan.TrySend(part, out dock))
            return false;
        if (part == StationPart.Core)
            Arc = launchArc;
        return true;
    }

    internal PlanetCoord DockAt(int dock) => frame.ToCoord(PointAt(StationArt.Dock(dock)));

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
        if (body == null)
            return;
        body.position = frame.ToWorld(new PlanetCoord(Arc, Altitude + Mathf.Sin(Time.time) * BobHeight));
        foreach (var module in modules)
            if (module != null)
                module.localScale = Vector3.one * Mathf.MoveTowards(module.localScale.x, 1, delta * (1 - FoldedScale) / UnfoldSeconds);
    }

    // Names the lost part, or returns null when the meteor passes.
    internal string Hit(MeteorPath meteor)
    {
        if (!Meets(meteor))
            return null;
        int lost = plan.TakeHit();
        string name = StationArt.NameOf(plan.PartAt(lost));
        if (lost == StationPlan.CoreDock)
        {
            Remove();
            CoreChanged?.Invoke();
        }
        else
            Discard(modules[lost]);
        return name;
    }

    internal string Describe() =>
        $"Wings {Wings} / {StationPlan.Places - 1} · Free docks {plan.FreeDocks}\n+{Bonus} happiness\nVisitors {plan.Visitors} / {Wings * Spaceport.Seats}";

    internal void Remove()
    {
        Discard(body);
        body = null;
    }

    bool Meets(MeteorPath meteor)
    {
        if (body == null)
            return false;
        foreach (float distance in AlongTruss)
            if (meteor.Meets(body.TransformPoint(Vector3.right * distance), PartRadius))
                return true;
        for (int dock = 0; dock < StationPlan.Places; dock++)
            if (plan.IsDocked(dock) && meteor.Meets(body.TransformPoint(StationArt.Dock(dock)), PartRadius))
                return true;
        return false;
    }

    void AddModule(int dock)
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
        picture.sortingOrder = CoreOrder + (dock == StationPlan.CoreDock ? 0 : 1);
        modules[dock] = picture.transform;
        picture.transform.SetParent(body, false);
        picture.transform.localPosition = StationArt.Dock(dock);
        picture.transform.localScale = Vector3.one * FoldedScale;
    }

    static void Discard(Transform part)
    {
        if (part == null)
            return;
        part.gameObject.SetActive(false);
        Object.Destroy(part.gameObject);
    }
}
