using System.Collections.Generic;
using Citizens;
using UnityEngine;

internal sealed class HeroIdentity : SecretIdentity
{
    static readonly List<HeroIdentity> all = new();
    Citizen.Gender gender;
    internal override string Title => gender == Citizen.Gender.female ? "Blockwoman" : "Blockman";
    internal static int Count => all.Count;
    internal static bool CanChoose => Candidate(false) != null;

    internal static HeroIdentity Choose()
    {
        var person = Candidate(true);
        return person == null ? null : Assign(person, false);
    }

    static Citizen_Civilian Candidate(bool random)
    {
        if (all.Count >= 2)
            return null;
        Citizen_Civilian result = null;
        int seen = 0;
        foreach (var actor in WorldObjects.People)
        {
            if (actor is not Citizen_Civilian person || !Eligible(person)
                || Occupied(person.GetComponent<Citizen>().gender))
                continue;
            if (!random)
                return person;
            if (Random.Range(0, ++seen) == 0)
                result = person;
        }
        return result;
    }

    static bool Occupied(Citizen.Gender slot)
    {
        foreach (var hero in all)
            if (hero.gender == slot)
                return true;
        return false;
    }

    internal static bool ClaimedByAnother(Buildings.Building place, CitizenBehaviour person)
    {
        foreach (var hero in all)
            if (hero.Claims(place, person))
                return true;
        return VillainIdentity.Current != null && VillainIdentity.Current.Claims(place, person);
    }

    internal static HeroIdentity Assign(Citizen_Civilian person, bool known)
    {
        var slot = person.GetComponent<Citizen>().gender;
        if (person.RetiredIdentity || Occupied(slot) || person.TryGetComponent<SecretIdentity>(out _))
            return null;
        var identity = person.gameObject.AddComponent<HeroIdentity>();
        identity.gender = slot;
        identity.resident = person;
        identity.Known = known;
        all.Add(identity);
        return identity;
    }

    internal override bool Called => Actions.Ready && Disaster.Active;
    internal override bool CanRetire => Avatar is Citizen_Blockman hero && hero.CanRetire;

    protected override bool KeepRole()
    {
        var now = resident.GetComponent<Citizen>().gender;
        if (now != gender && Occupied(now))
            return false;
        gender = now;
        return true;
    }

    protected override Component Appear()
    {
        var hero = EventHandler.FlyOut(GameHandler.Instance.Blockman, transform.position, gender);
        hero.Identity = this;
        return hero;
    }

    protected override void OnDestroy()
    {
        all.Remove(this);
        base.OnDestroy();
    }
}
