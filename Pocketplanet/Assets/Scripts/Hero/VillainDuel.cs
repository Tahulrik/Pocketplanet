using UnityEngine;

internal sealed class VillainDuel
{
    internal const int ToWin = 3;
    const float Round = 1.4f;
    readonly Transform villain;
    readonly VillainWeapon weapon;
    float next;
    int attempts;
    bool heroAttacks;
    Vector3 anchor;

    internal Citizen_Blockman Rival { get; private set; }
    internal int HeroHits { get; private set; }
    internal int VillainHits { get; private set; }
    internal bool InRange { get; private set; }

    internal VillainDuel(Transform villain, VillainWeapon weapon)
    {
        this.villain = villain;
        this.weapon = weapon;
    }

    internal void Reset()
    {
        Rival = null;
        attempts = HeroHits = VillainHits = 0;
        InRange = false;
    }

    internal void Face(Citizen_Blockman hero)
    {
        if (Rival != hero)
        {
            Reset();
            heroAttacks = Random.value < .5f;
            Rival = hero;
            anchor = hero.transform.position;
        }
        var body = hero.transform;
        Vector3 point = anchor + body.right * .44f + body.up * .1f;
        if (!InRange)
        {
            if (!HeroIntercept.FlyTo(villain, point))
                return;
            InRange = true;
            hero.FindDirectionToTarget(villain.position);
            next = Time.time + Round;
        }
        float phase = Mathf.Clamp01((next - Time.time) / Round);
        float lunge = .25f * Mathf.Max(0, 1 - phase * 4);
        body.position = anchor + body.right * (heroAttacks ? lunge : 0);
        villain.position = point + body.up * (.045f * Mathf.Sin(phase * 2 * Mathf.PI));
        if (Time.time < next)
            return;
        next = Time.time + Round;
        Strike(hero);
    }

    void Strike(Citizen_Blockman hero)
    {
        var opponent = hero.transform.position + hero.transform.up * .07f;
        var result = attempts++ < 2 ? Outcome.Block : Clash.Roll();
        bool attacking = heroAttacks;
        heroAttacks = !heroAttacks;
        var from = attacking ? opponent : villain.position;
        var to = attacking ? villain.position : opponent;
        ClashEffect.Show(result, from, to, villain.up);
        if (!attacking || result == Outcome.Counter)
            weapon.Fire(opponent);
        if (result == Outcome.Block)
            return;
        if (attacking == (result == Outcome.Hit))
        {
            ComicPunch.Show(villain.position, villain.up);
            if (++HeroHits == ToWin)
            {
                hero.Interventions.TryUse();
                VillainIdentity.Current.Defeat();
            }
        }
        else if (++VillainHits == ToWin)
        {
            VillainIdentity.Current.Actions.TryUse();
            hero.LoseDuel();
        }
    }
}
