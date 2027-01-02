using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class SeekShelter : CitizenAction
{
    const float MealSeconds = 12f;
    readonly EntranceRoutes entrances;
    readonly BunkerEntrance entrance;
    readonly Bunker shelter;
    readonly PlanetFrame frame;
    Collider2D[] hidden;
    float entered;

    internal bool Inside { get; private set; }
    internal Bunker Shelter => shelter;
    internal BunkerEntrance Entrance => entrance;
    internal bool Holds => Self != null && Self.CurrentAction == this &&
        Self.stats.CurrentStatus is (Status.Alive or Status.Injured);
    internal bool IsOutOfFood => Inside && Time.time - entered >= MealSeconds * (1 + shelter.Stores);

    internal SeekShelter(CitizenBehaviour person, EntranceRoutes entrances, PlanetFrame frame, BunkerEntrance entrance, Bunker shelter)
    {
        Self = person;
        this.entrances = entrances;
        this.frame = frame;
        this.entrance = entrance;
        this.shelter = shelter;
        shelter.Beds.Add(this);
        Self.CurrentState = ActionState.Visiting;
        Self.CurrentSubState = SubState.Moving;
        animator = Self.anim;
        StartRunning();
    }

    public override void ExecuteAction()
    {
        if (ActionCompleted)
        {
            if (Self.CurrentAction == this)
                base.StopAction();
            return;
        }
        if (Inside || actionPaused)
            return;
        if (entrance == null || !entrance.Open || !entrances.Reaches(entrance, shelter))
        {
            Release();
            return;
        }
        float arc = frame.ToCoord(Self.transform.position).Arc;
        if (!Reach.SameLand(Self, entrance))
        {
            Release();
            return;
        }
        float goal = Reach.ArcOf(entrance);
        float distance = Reach.Land.Walk(arc, goal);
        float step = Mathf.Max(Self.CurrentMoveSpeed, 1f) * Time.deltaTime;
        if (distance > Mathf.Max(.12f, step))
        {
            FindDirectionToTarget(entrance.transform.position);
            Self.transform.position = frame.ToWorld(new PlanetCoord(arc + Reach.Land.Heading(arc, goal) * step, 0));
            return;
        }
        entered = Time.time;
        Inside = true;
        if (PlanetDistricts.IsUnderground)
            CityAudio.Current?.At(CityCue.Evacuate, frame.ToWorld(new PlanetCoord(shelter.Arc, -Bunker.Depth)),
                .14f, 9, CityLayer.Underground);
        else
            CityAudio.Current?.At(CityCue.Evacuate, entrance.transform.position, .14f, 9);
        Self.inBuilding = true;
        Self.CurrentSubState = SubState.Waiting;
        Self.transform.position = frame.ToWorld(new PlanetCoord(goal, 0));
        hidden = Self.GetComponentsInChildren<Collider2D>();
        for (int i = 0; i < hidden.Length; i++)
            if (!hidden[i].enabled) hidden[i] = null;
            else hidden[i].enabled = false;
        Self.SetPersonActive(false);
    }

    public override void StopAction() => Release();

    internal void Release() => LeaveAt(shelter != null ? shelter.transform.position : null);

    internal void LeaveAt(Vector3? street)
    {
        if (ActionCompleted)
            return;
        ActionCompleted = true;
        shelter.Beds.Remove(this);
        if (Self == null)
            return;
        if (Inside)
        {
            Inside = false;
            if (shelter && shelter.Standing && shelter.Beds.Count == 0)
                CityAudio.Current?.At(CityCue.Seal, frame.ToWorld(new PlanetCoord(shelter.Arc, -Bunker.Depth)),
                    .21f, 5, CityLayer.Underground);
            Self.inBuilding = false;
            if (street is { } spot)
                Self.transform.position = spot;
            Self.SetPersonActive(true);
            foreach (var collider in hidden)
                if (collider != null)
                    collider.enabled = true;
        }
        StopRunning();
        if (Self.CurrentAction == this)
            base.StopAction();
    }
}
