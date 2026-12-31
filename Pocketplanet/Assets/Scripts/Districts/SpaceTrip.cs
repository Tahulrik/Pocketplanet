using System.Collections.Generic;
using Citizens;
using Citizens.Actions;
using UnityEngine;

/// <summary>Somebody who is up in space. They are hidden at the silo until the plane or a capsule brings them back.</summary>
internal sealed class SpaceTrip : CitizenAction
{
    readonly List<Collider2D> hidden = new();

    internal SpaceTrip(CitizenBehaviour person)
    {
        Self = person;
        animator = person.anim;
        person.CurrentAction = this;
        person.CurrentState = ActionState.Visiting;
        person.CurrentSubState = SubState.Waiting;
        person.inBuilding = true;
        foreach (var collider in person.GetComponentsInChildren<Collider2D>())
        {
            if (!collider.enabled)
                continue;
            collider.enabled = false;
            hidden.Add(collider);
        }
        SetTarget(false);
        person.SetPersonActive(false);
    }

    internal bool Exists => Self != null;

    void SetTarget(bool valid)
    {
        if (Self.TryGetComponent(out HostileCitizenTarget target))
            target.SetValidTarget(valid);
    }

    // A stun can bring a finished trip back.
    public override void ExecuteAction()
    {
        if (ActionCompleted && Self.CurrentAction == this)
            base.StopAction();
    }

    // Nobody gets off halfway. Only the plane or a capsule ends a trip.
    public override void StopAction() { }

    internal void End(int boost)
    {
        if (ActionCompleted)
            return;
        ActionCompleted = true;
        if (Self == null)
            return;
        foreach (var collider in hidden)
            if (collider != null)
                collider.enabled = true;
        Self.inBuilding = false;
        Self.SetPersonActive(true);
        SetTarget(true);
        if (Self.stats.CurrentStatus == Status.Incapacitated && Self.anim.isInitialized)
            Self.anim.SetBool("Stunned", true);
        if (Self.CurrentAction == this)
            base.StopAction();
        if (boost > 0)
            Self.mood.ReturnFromSpace(boost);
    }
}
