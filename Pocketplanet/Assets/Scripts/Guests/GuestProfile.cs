using System;
using System.Collections.Generic;

/// <summary>Somebody who can visit the city, and what the city gets out of it.</summary>
internal sealed class GuestProfile
{
    /// <summary>The pictures they may come in. Saved cities find them by these keys.</summary>
    internal IReadOnlyList<string> Keys { get; }
    internal string Detail { get; }
    /// <summary>The prefabs of the attractions of which one has to be there.</summary>
    internal IReadOnlyList<string> Requires { get; private set; } = Array.Empty<string>();
    /// <summary>What meeting them does to a person's happiness, once.</summary>
    internal int Happiness { get; private set; }
    /// <summary>After how many people they leave, or 0 when only their time counts.</summary>
    internal int MostMeetings { get; private set; }
    internal float NuisanceShare { get; private set; } = 1f;
    internal int PointsOnArrival { get; private set; }
    internal int PointsPerVisit { get; private set; }
    internal bool StopsCrimes { get; private set; }
    /// <summary>Every business they drop in at loses a level a while later, or closes for good at the first.</summary>
    internal bool BuysBusinesses { get; private set; }
    internal bool TurnsBackTime { get; private set; }
    internal bool Repairs { get; private set; }
    /// <summary>The prefab of the building they bring along and live in, or null for guests of a hotel.</summary>
    internal string Home { get; private set; }
    internal bool BringsHome => Home != null;
    /// <summary>What part of the price of an upgrade is left.</summary>
    internal float UpgradeShare { get; private set; } = 1f;
    /// <summary>How often they give a point, or 0 for never.</summary>
    internal float SecondsPerPoint { get; private set; }
    internal bool FoilsAttacks { get; private set; }
    internal bool SearchesHomes { get; private set; }
    internal bool CalmsVolcanoes { get; private set; }
    internal bool WalksFar { get; private set; }
    /// <summary>Each key is somebody else, so several of them can be here at once.</summary>
    internal bool IsGroup { get; private set; }
    /// <summary>All of them come together, share one suite and leave together.</summary>
    internal bool IsPair { get; private set; }
    /// <summary>All of them come at once, and each goes their own way.</summary>
    internal bool IsTroupe { get; private set; }
    internal bool ComesTogether => IsPair || IsTroupe;
    /// <summary>A building they drop in at gets wealthier, and one more for each attraction they saw.</summary>
    internal bool SpreadsWealth { get; private set; }
    internal bool IsBad => BuysBusinesses;

    GuestProfile(string detail, params string[] keys)
    {
        Detail = detail;
        Keys = keys;
    }

    internal static readonly IReadOnlyList<GuestProfile> All = new[]
    {
        new GuestProfile("Teleports to every crime and stops it", "Ninja_01", "Ninja_02", "Ninja_03") { StopsCrimes = true },
        new GuestProfile("Turns back time for destroyed buildings, and cheers people up", "Doctor Who 10", "Doctor Who 11", "Doctor Who 11.2", "Doctor Who 12") { TurnsBackTime = true, Happiness = 3, MostMeetings = 8, Home = "TimeMachine" },
        new GuestProfile("Sings for everybody they meet, which makes them happier", "Guest_Stella") { Happiness = 6, Requires = new[] { "ThemePark" } },
        new GuestProfile("Gives points, and more at each attraction", "Guest_Goldie")
            { PointsOnArrival = 1, PointsPerVisit = 2, Requires = new[] { "Casino" } },
        new GuestProfile("Walks to damaged buildings and mends them", "Guest_Bolt") { Repairs = true, Requires = new[] { "StarObservatory" } },
        new GuestProfile("Makes living near factories easier, and cheers people up", "Guest_Fern")
            { Happiness = 4, NuisanceShare = .5f, Requires = new[] { "Zoo", "GardenPyramid" } },
        new GuestProfile("Makes upgrades cost a fifth less", "Guest_Archie") { UpgradeShare = .8f, Requires = new[] { "GardenPyramid", "StarObservatory" } },
        new GuestProfile("Walks from shore to shore and keeps volcanoes quiet", "Guest_Pip") { Happiness = 5, CalmsVolcanoes = true, WalksFar = true },
        new GuestProfile("Explains her whole plan, so the next attack fails", "Guest_Baroness") { FoilsAttacks = true, Requires = new[] { "Casino" } },
        new GuestProfile("Smashes pots in homes and finds points", "Guest_PlayerOne") { SearchesHomes = true, Requires = new[] { "ThemePark" } },
        new GuestProfile("Made this city, and gives points now and then", "Special_Charector_Ulrik", "Special_Charector_Anders", "Special_Charector_Kim",
            "Special_Charector_Lasse", "Special_Charector_Utne", "Niklas Gedsted") { SecondsPerPoint = 90f, PointsPerVisit = 1, IsGroup = true },
        new GuestProfile("Cheer people up, and buildings they visit get wealthier", "Guest_Pingu", "Guest_Kanguu") { Happiness = 4, SpreadsWealth = true, IsPair = true },
        new GuestProfile("Performs for people on the street and makes them happier", "Circus_Ringmaster", "Circus_Clown", "Circus_Strongman",
            "Circus_Acrobat", "Circus_Mime", "Circus_Magician") { Happiness = 3, MostMeetings = 8, Home = "Circus", IsGroup = true, IsTroupe = true },
        new GuestProfile("Cheers up residents and defends the city with a laser pistol", "Alien_Luma", "Alien_Orbi", "Alien_Vela", "Alien_Pico")
            { Happiness = 5, Home = "AlienShip", IsGroup = true, IsTroupe = true },
        new GuestProfile("Uses \"The state of the art of the deal\" to buy businesses, which then lose a level", "Tronald Dump") { BuysBusinesses = true }
    };

    internal static GuestProfile Of(string key)
    {
        foreach (var profile in All)
            foreach (string own in profile.Keys)
                if (own == key)
                    return profile;
        return null;
    }
}
