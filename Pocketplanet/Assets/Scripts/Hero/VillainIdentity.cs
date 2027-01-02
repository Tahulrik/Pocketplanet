using Buildings;
using Citizens;
using UnityEngine;

internal sealed class VillainIdentity : SecretIdentity
{
    VillainLair lair;
    readonly VillainTargets targets = new();

    internal static VillainIdentity Current { get; private set; }
    internal override string Title => "Block Luthor";
    internal override bool Valid => lair != null && lair.Ready;
    internal override bool Called => Valid && Actions.Ready && lair.IsOperational && targets.Pick() != null;

    internal static void Choose(VillainLair home)
    {
        Citizen_Civilian choice = null;
        int seen = 0;
        foreach (var actor in WorldObjects.People)
            if (actor is Citizen_Civilian person && Eligible(person) && Random.Range(0, ++seen) == 0)
                choice = person;
        if (choice != null)
            Assign(home, choice, false);
    }

    internal static void Restore(Citizen_Civilian person, bool known)
    {
        foreach (var home in FindObjectsByType<VillainLair>())
            if (home.Ready)
            {
                Assign(home, person, known);
                return;
            }
    }

    static void Assign(VillainLair home, Citizen_Civilian person, bool known)
    {
        if (Current != null || person.RetiredIdentity || person.TryGetComponent<SecretIdentity>(out _))
            return;
        Current = person.gameObject.AddComponent<VillainIdentity>();
        Current.lair = home;
        Current.resident = person;
        Current.Known = known;
    }

    protected override Component Appear() =>
        VillainFlight.Launch(transform, targets,
            Known ? $"{Title} · {CivilianName}" : Title);

    internal void Revoke(VillainLair home)
    {
        if (home != lair)
            return;
        lair = null;
        Current = null;
        if (resident != null && resident.CurrentAction is HeroDuty duty)
            duty.StopAction();
        else
            Return();
        Destroy(this);
    }

    protected override void OnDestroy()
    {
        if (Current == this)
            Current = null;
        base.OnDestroy();
    }
}
