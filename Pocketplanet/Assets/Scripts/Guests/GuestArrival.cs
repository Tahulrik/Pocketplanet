using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;

/// <summary>Brings special guests to hotels that have a suite for them, and the time traveler to their own home.</summary>
internal static class GuestArrival
{
    const float Chance = .25f;
    const float BadChance = 1f / 6f;
    const int MostLeaving = 2;

    internal static bool TryByChance() => Random.value < Chance && TryArrive();

    /// <summary>For the events menu.</summary>
    internal static void Summon()
    {
        if (GodMode.Enabled)
            TryArrive();
    }

    internal static bool TryArrive()
    {
        if (CityGuests.Current.All.Count(guest => !guest.IsStaying && !guest.Profile.BringsHome) >= MostLeaving)
            return false;
        var suites = FreeSuites().ToList();
        if (suites.Count == 0)
            return false;
        var suite = suites[Random.Range(0, suites.Count)];
        var choices = GuestProfile.All.Where(profile => !profile.BringsHome && MayCome(profile, suite.Resort)).ToList();
        if (choices.Count == 0)
            return false;
        bool bad = Random.value < BadChance;
        var wanted = choices.Where(profile => profile.IsBad == bad).ToList();
        if (wanted.Count == 0)
            wanted = choices;
        Receive(wanted[Random.Range(0, wanted.Count)], suite);
        return true;
    }

    static IEnumerable<GuestSuite> FreeSuites() =>
        Resort.ActiveResorts.SelectMany(resort => resort.Suites.All).Where(suite => suite.IsFree);

    internal static bool MayCome(GuestProfile profile, Resort resort) => FreeKeys(profile).Any()
        && (profile.Requires.Count == 0 || AttractionBuilding.Active.Any(attraction => attraction.TakesVisitors
            && profile.Requires.Contains(attraction.Key) && Reach.Connected(resort, attraction)));

    /// <summary>Who of them can come. It is only one person in different clothes unless they are a group.</summary>
    static IEnumerable<string> FreeKeys(GuestProfile profile)
    {
        var here = WorldObjects.People.Where(person => person != null).Select(person => person.name).ToHashSet();
        var free = profile.Keys.Where(key => !here.Contains(key)).ToList();
        return profile.IsGroup || free.Count == profile.Keys.Count ? free : Enumerable.Empty<string>();
    }

    /// <summary>Whoever lives in a building that has just turned up. The notice about it has told that they are here.</summary>
    internal static void ReceiveOwners(IGuestHome home)
    {
        string key = BuildingCatalog.NameOf(home.Building.gameObject);
        var profile = GuestProfile.All.First(profile => profile.Home == key);
        if (home is AlienShip ship)
        {
            foreach (string name in profile.Keys)
                if (!ship.HasExplorer(name))
                    Begin(name, profile, home);
            return;
        }
        Bring(profile, home);
    }

    internal static Citizen_Guest Receive(GuestProfile profile, GuestSuite suite)
    {
        var guest = Bring(profile, suite);
        EventJingles.Play(profile.IsBad ? Jingle.Trouble : Jingle.Guest);
        string verb = suite.Guests.Count > 1 ? "are" : "is";
        ArrivalNotice.Show(guest, $"{suite.Describe()} {verb} visiting", profile.Detail);
        return guest;
    }

    static Citizen_Guest Bring(GuestProfile profile, IGuestHome home)
    {
        var keys = FreeKeys(profile).DefaultIfEmpty(profile.Keys[0]).ToList();
        if (!profile.ComesTogether)
            return Begin(keys[Random.Range(0, keys.Count)], profile, home);
        var first = Begin(keys[0], profile, home);
        foreach (string key in keys.Skip(1))
            Begin(key, profile, home);
        return first;
    }

    static Citizen_Guest Begin(string key, GuestProfile profile, IGuestHome home)
    {
        var guest = Citizen_Guest.Create(key, profile, home);
        guest.BeginStay();
        return guest;
    }
}
