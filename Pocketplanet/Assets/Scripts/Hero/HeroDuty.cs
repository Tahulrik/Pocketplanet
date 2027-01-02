using Buildings;
using Citizens;
using Citizens.Actions;
using UnityEngine;

internal sealed class HeroDuty : CitizenAction
{
    const float ChangeSeconds = 2;
    readonly SecretIdentity identity;
    internal Building Hideout { get; private set; }
    readonly HostileCitizenTarget hostile;
    Collider2D[] colliders;
    bool[] enabled;
    bool hidden;
    DoorstepWalk entering;
    float changing;
    float quiet;

    internal HeroDuty(Citizen_Civilian person, SecretIdentity identity, Building hideout)
    {
        Self = person;
        this.identity = identity;
        hostile = person.GetComponent<HostileCitizenTarget>();
        Hideout = hideout;
        animator = person.anim;
        StartRunning();
    }

    public override void ExecuteAction()
    {
        if (actionPaused || Saving.CitySaver.IsLoading || CityInterior.IsOpen)
            return;
        if (identity == null || !identity.Valid)
        {
            StopAction();
            return;
        }
        if (hidden && changing <= 0)
        {
            quiet = identity.Called ? 0 : quiet + Time.deltaTime;
            if (identity.Avatar == null || quiet >= 2 && identity.CanRetire)
                StopAction();
            return;
        }
        if (!identity.Called || !HeroHideout.Usable(Hideout) || !Reach.SameLand(Self, Hideout))
        {
            StopAction();
            return;
        }
        if (!hidden)
        {
            Approach();
            return;
        }
        if (!Self.inBuilding || !Reach.StandsAt(Self, Reach.ArcOf(Hideout)))
        {
            StopAction();
            return;
        }
        if (entering != null)
            return;
        changing -= Time.deltaTime;
        if (changing <= 0)
        {
            Hideout = null;
            identity.Change();
        }
    }

    void Approach()
    {
        targetPosition = Hideout.transform;
        if (!ReachedTarget(Self.gameObject, targetPosition.position))
        {
            MoveToTarget(Self.CurrentMoveSpeed);
            return;
        }
        if (!HeroHideout.Private(Hideout, Self) && HeroHideout.Find(Self) is { } alternative
            && alternative != Hideout && HeroHideout.Private(alternative, Self))
        {
            Hideout = alternative;
            return;
        }
        Self.transform.position = targetPosition.position;
        entering = DoorstepWalk.In(Self, Hideout);
        Hide();
        changing = ChangeSeconds;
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
            if (entering != null)
                Object.Destroy(entering.gameObject);
            if (identity != null)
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
