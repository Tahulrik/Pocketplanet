using System;
using System.Linq;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>Brings Blockman to a city that has done very well for long enough. He is the greatest reward in the game.</summary>
internal sealed class HeroArrival : MonoBehaviour
{
    const float ArrivalHeight = 2f;

    /// <summary>Tests switch it off, so that nobody turns up in the middle of one.</summary>
    internal static bool IsOn { get; set; } = true;

    readonly HeroProgress progress = new();
    float untilCheck = HeroRules.CheckSeconds;
    CityMood mood;
    WealthGrowth wealth;

    // What the debug menu pretends is not an achievement.
    bool IsPretending => GodMode.Enabled || GodMode.ProtectCity || mood.Fixed.HasValue || wealth.Fixed.HasValue;

    bool IsFlourishing => !IsPretending && mood.IsKnown && wealth.Average is { } average
        && HeroRules.AreMet(wealth.Buildings.Count(building => building != null && building.Ready), mood.Average, average);

    bool IsWatching => IsOn && !progress.IsEarned && !Saving.CitySaver.IsLoading && !CityInterior.IsOpen;

    void Start()
    {
        mood = GetComponent<CityMood>();
        wealth = GetComponent<WealthGrowth>();
    }

    void Update()
    {
        if (!IsWatching)
            return;
        untilCheck -= Time.deltaTime;
        if (untilCheck > 0f)
            return;
        untilCheck += HeroRules.CheckSeconds;
        Check();
    }

    /// <summary>A day skipped in the debug menu can count like a real one, at once or at a later check.</summary>
    internal void BeginDay()
    {
        progress.BeginDay();
        if (IsWatching)
            Check();
    }

    void Check()
    {
        if (IsFlourishing)
            CountDay(DateTime.Today);
    }

    internal void CountDay(DateTime today)
    {
        progress.Count(today);
        if (progress.IsEarned)
            ArrivalNotice.Show(Hero(), "Blockman has come to stay", "Your city has earned its hero. Tap to see him");
    }

    internal void Save(Saving.SavedValues to) => progress.Save(to);

    internal void Load(Saving.SavedValues from)
    {
        progress.Load(from);
        if (progress.IsEarned)
            Hero();
    }

    // One that was placed in god mode stays on as the city's own.
    static Citizen_Blockman Hero()
    {
        var present = FindAnyObjectByType<Citizen_Blockman>();
        if (present != null)
            return present;
        var frame = PlanetHost.Active.Planet.Frame;
        var place = new PlanetCoord(Random.value * frame.Circumference, ArrivalHeight);
        return EventHandler.SpawnBlockman(GameHandler.Instance.Blockman, frame.ToWorld(place));
    }
}
