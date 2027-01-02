using Citizens;
using Citizens.Actions;
using Military;
using UnityEngine;

internal sealed class VillainTargets
{
    float next;
    Component target;

    internal Component Pick()
    {
        if (GodMode.ProtectCity || Saving.CitySaver.IsLoading)
            return null;
        if (target is Citizen_Blockman hero && hero != null && hero.CanDuel)
            return hero;
        if (Time.time >= next)
            return Recheck();
        return target != null && Available(target) ? target : null;
    }

    internal Component Recheck()
    {
        next = Time.time + .25f;
        target = Find();
        return target;
    }

    static bool Available(Component actor) => actor switch
    {
        Citizen_Blockman hero => hero.CanDuel,
        WarMachine machine => machine.Exposed,
        Citizen_PublicServant_PoliceOfficer officer => officer.isActiveAndEnabled && !officer.inBuilding
            && !officer.Travel.Riding && !officer.isStunned && officer.stats.CurrentStatus == Status.Alive
            && officer.CurrentAction is CatchCriminal { Pursuing: true, actionPaused: false },
        _ => false
    };

    static Component Find()
    {
        Citizen_PublicServant_PoliceOfficer chasing = null;
        foreach (var actor in WorldObjects.People)
        {
            if (actor is Citizen_Blockman hero && hero != null && hero.CanDuel)
                return hero;
            if (actor is Citizen_PublicServant_PoliceOfficer officer && officer != null && Available(officer))
                chasing = officer;
        }
        if (AirTraffic.DeployedWeapon() is { } machine)
            return machine;
        return chasing;
    }
}
