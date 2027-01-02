using Buildings;
using Citizens;
using UnityEngine;

internal static class StreetEvents
{
    internal static bool TryByChance()
    {
        if (GodMode.ProtectCity || WorldObjects.People.Count < 5 || Random.value >= .05f)
            return false;
        return Random.value < .4f ? Wolf() != null
            : ZombieSickness.Count == 0 && Outbreak(Random.value < .12f) > 0;
    }

    internal static string Summon(bool severe)
    {
        if (GodMode.ProtectCity)
            return "Turn off Protect city first";
        int cases = Outbreak(severe);
        return cases > 0 ? $"Infected residents · {cases}" : "No available pedestrians";
    }

    internal static string Moonrise() => GodMode.ProtectCity ? "Turn off Protect city first"
        : Wolf() != null ? "Watch the streets after sunset" : "No available resident";

    static Citizen_Civilian Wolf()
    {
        Citizen_Civilian selected = null;
        int seen = 0;
        foreach (var actor in WorldObjects.People)
        {
            if (actor is not Citizen_Civilian person || person == null)
                continue;
            if (person.Wolf != null)
                return null;
            if (person.Sickness == null && !person.TryGetComponent<SecretIdentity>(out _) && Random.Range(0, ++seen) == 0)
                selected = person;
        }
        if (selected == null)
            return null;
        selected.Wolf = new Werewolf(selected);
        EventJingles.Play(Jingle.Werewolf);
        ArrivalNotice.Show(null, "A werewolf lives here", "Watch the streets after sunset");
        return selected;
    }

    static int Outbreak(bool severe)
    {
        int added = 0;
        Citizen_Civilian first = null;
        foreach (var actor in WorldObjects.People)
        {
            if (actor is not Citizen_Civilian person || !ZombieSickness.Infect(person, severe))
                continue;
            first ??= person;
            if (++added >= (severe ? 3 : 1))
                break;
        }
        if (first != null)
        {
            EventJingles.Play(severe ? Jingle.Outbreak : Jingle.Zombie);
            ArrivalNotice.Show(first, severe ? "Severe zombie outbreak" : "Zombie outbreak", "Stop the spread and get them to a hospital");
        }
        return added;
    }
}
