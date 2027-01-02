using Citizens;
using Citizens.Actions;
using Military;
using UnityEngine;

internal sealed class VillainFlight : MonoBehaviour
{
    const float Reload = 5f;
    VillainTargets targets;
    VillainWeapon weapon;
    VillainDuel duel;
    float nextShot;

    internal static VillainFlight Launch(Transform origin, VillainTargets targets, string title)
    {
        var flyer = new GameObject("Block Luthor").AddComponent<VillainFlight>();
        flyer.gameObject.AddComponent<WorldActor>().Introduce(title, airborne: true);
        flyer.transform.SetPositionAndRotation(origin.position, origin.rotation);
        flyer.targets = targets;
        var body = flyer.gameObject.AddComponent<SpriteRenderer>();
        body.sprite = Resources.Load<Sprite>("Night/Villain");
        body.sortingOrder = 4010;
        flyer.weapon = new VillainWeapon(flyer.transform);
        flyer.duel = new VillainDuel(flyer.transform, flyer.weapon);
        return flyer;
    }

    internal static bool Engages(Citizen_Blockman hero) =>
        VillainIdentity.Current != null && VillainIdentity.Current.Avatar is VillainFlight flyer
        && flyer != null && flyer.isActiveAndEnabled && VillainIdentity.Current.Actions.Ready && flyer.targets.Pick() == hero;

    void Update()
    {
        if (Saving.CitySaver.IsLoading || CityInterior.IsOpen || Time.deltaTime <= 0f
            || VillainIdentity.Current == null || !VillainIdentity.Current.Actions.Ready)
            return;
        var target = targets.Pick();
        if (target is Citizen_Blockman hero)
        {
            duel.Face(hero);
            return;
        }
        duel.Reset();
        if (target == null)
            return;
        var victim = target.transform;
        Vector3 point = victim.position + victim.up * .55f + victim.right * .32f;
        HeroIntercept.FlyTo(transform, point);
        if (Time.time < nextShot || (transform.position - point).sqrMagnitude > .45f)
            return;
        if (targets.Recheck() != target || !VillainIdentity.Current.Actions.TryUse())
            return;
        nextShot = Time.time + Reload;
        weapon.Fire(victim.position + victim.up * .08f);
        if (target is WarMachine machine)
            machine.DisableByRay();
        else if (target is Citizen_PublicServant_PoliceOfficer officer)
            officer.CurrentAction = new StunAction(officer, officer.gameObject, 4f, transform.position, officer.CurrentAction);
    }

    void LateUpdate() => weapon.Draw(duel);
}
