using Buildings;
using Citizens;
using Citizens.Actions;
using UnityEngine;

internal sealed class HeroDuty : CitizenAction
{
    const float WaitForPrivacy = 6;
    readonly HeroIdentity identity;
    internal Building Hideout { get; private set; }
    readonly HostileCitizenTarget hostile;
    Collider2D[] colliders;
    bool[] enabled;
    bool hidden;
    float changing;
    float quiet;

    internal HeroDuty(Citizen_Civilian person, HeroIdentity identity)
    {
        Self = person;
        this.identity = identity;
        hostile = person.GetComponent<HostileCitizenTarget>();
        Hideout = EmptyBuilding(person);
        animator = person.anim;
        StartRunning();
    }

    static Building EmptyBuilding(CitizenBehaviour person)
    {
        Building best = null;
        float distance = float.PositiveInfinity;
        foreach (var place in GameHandler.Instance.GetComponent<WealthGrowth>().Buildings)
        {
            if (!Vacant(place) || HeroIdentity.Claimed(place) || !Reach.SameLand(person, place))
                continue;
            float walk = Reach.Land.Walk(Reach.ArcOf(person), Reach.ArcOf(place));
            if (walk >= distance)
                continue;
            best = place;
            distance = walk;
        }
        return best;
    }

    static bool Vacant(Building place) => place != null && place.Ready && !place.IsOnFire
        && place is not (Bridge or AlienShip) && place.Occupants.Count == 0 && !place.IsUnderWork;

    public override void ExecuteAction()
    {
        if (actionPaused || Saving.CitySaver.IsLoading || CityInterior.IsOpen)
            return;
        if (hidden)
        {
            if (changing > 0)
            {
                changing -= Time.deltaTime;
                if (!Disaster.Active)
                    StopAction();
                else if (changing <= 0)
                {
                    Hideout = null;
                    identity.Change();
                }
                return;
            }
            quiet = Disaster.Active ? 0 : quiet + Time.deltaTime;
            if (identity.Avatar == null || quiet >= 2 && identity.Avatar.CanRetire)
                StopAction();
            return;
        }
        if (!Disaster.Active)
        {
            StopAction();
            return;
        }
        timer += Time.deltaTime;
        if (Hideout != null && !Vacant(Hideout))
            Hideout = EmptyBuilding(Self);
        if (timer < WaitForPrivacy && Hideout != null)
        {
            targetPosition = Hideout.transform;
            if (!ReachedTarget(Self.gameObject, targetPosition.position))
            {
                MoveToTarget(Self.CurrentMoveSpeed);
                return;
            }
            Self.transform.position = Hideout.transform.position;
            DoorstepWalk.In(Self, Hideout);
        }
        else
            Hideout = null;
        Hide();
        changing = .65f;
    }

    void Hide()
    {
        StopRunning();
        hidden = true;
        Self.inBuilding = true;
        Self.SetPersonActive(false);
        hostile.SetValidTarget(false);
        colliders = Self.GetComponentsInChildren<Collider2D>(true);
        enabled = new bool[colliders.Length];
        for (int i = 0; i < colliders.Length; i++)
        {
            enabled[i] = colliders[i].enabled;
            colliders[i].enabled = false;
        }
    }

    public override void StopAction()
    {
        StopRunning();
        if (hidden)
        {
            identity.Return();
            for (int i = 0; i < colliders.Length; i++)
                if (colliders[i] != null)
                    colliders[i].enabled = enabled[i];
            Self.inBuilding = false;
            Self.SetPersonActive(true);
            hostile.SetValidTarget(true);
            hidden = false;
        }
        base.StopAction();
    }
}
