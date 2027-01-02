using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class HeroIntercept
{
    const float Speed = 5f;
    const float Punch = 8f;
    AlienShip target;
    float nextStrike;

    internal bool Pursue(Citizen_Blockman hero)
    {
        if (target == null || !target.IsThreat)
            target = AlienShip.NearestThreat(hero.transform.position);
        if (target == null)
            return StopZombie(hero) || Rescue(hero);
        var point = target.Centre;
        if (Time.time < nextStrike)
            point += target.transform.right * Mathf.Sin(Mathf.PI * (nextStrike - Time.time) / hero.AttackCooldown);
        if (FlyTo(hero.transform, point) && Time.time >= nextStrike)
        {
            nextStrike = Time.time + hero.AttackCooldown;
            ComicPunch.Show(target.Centre, hero.transform.up);
            target.Repel(Punch);
            if (!target.IsThreat)
                hero.Interventions.TryUse();
        }
        return true;
    }

    static bool StopZombie(Citizen_Blockman hero)
    {
        var patient = ZombieSickness.Nearest(hero.transform.position, float.PositiveInfinity);
        if (patient == null)
            return false;
        if (FlyTo(hero.transform, patient.transform.position) && hero.Interventions.TryUse())
            patient.Sickness.KnockOut();
        return true;
    }

    static bool Rescue(Citizen_Blockman hero)
    {
        if (MeteorImpact.Incoming is { } meteor)
        {
            if (FlyTo(hero.transform, meteor.transform.position) && hero.Interventions.TryUse())
                meteor.ShootDown();
            return true;
        }
        if (Disaster.Fire is not { } fire)
            return false;
        if (FlyTo(hero.transform, fire.Facade.bounds.center) && hero.Interventions.TryUse())
            fire.StopFire();
        return true;
    }

    internal static bool FlyTo(Transform hero, Vector3 point)
    {
        var frame = Reach.Frame;
        var here = frame.ToCoord(hero.position);
        var there = frame.ToCoord(point);
        float offset = ArcRange.SignedDelta(here.Arc, there.Arc, frame.Circumference);
        float step = Speed * Time.deltaTime;
        float arc = here.Arc + Mathf.Clamp(offset, -step, step);
        float height = Mathf.MoveTowards(here.Height, Mathf.Abs(offset) > 2 ? 2 : there.Height, step);
        hero.position = frame.ToWorld(new PlanetCoord(arc, height));
        hero.rotation = frame.UprightRotation(arc);
        return (hero.position - point).sqrMagnitude < .01f;
    }
}
