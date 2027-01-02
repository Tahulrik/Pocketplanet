using System.Collections.Generic;
using Buildings;
using Citizens;
using UnityEngine;

/// <summary>Brings Blockman and Blockwoman to a city that is happy enough. They are the greatest reward in the game.</summary>
internal sealed class HeroArrival : MonoBehaviour
{
    /// <summary>Tests switch it off, so that nobody turns up in the middle of one.</summary>
    internal static bool IsOn { get; set; } = true;

    float untilCheck = HeroRules.CheckSeconds;
    bool earned;
    CityMood mood;
    WealthGrowth wealth;

    // What the debug menu pretends is not an achievement.
    bool IsPretending => GodMode.Enabled || GodMode.ProtectCity || mood.Fixed.HasValue || wealth.Fixed.HasValue;

    bool IsHappy => !IsPretending && mood.IsKnown && mood.Average >= HeroRules.Happiness;

    bool IsWatching => IsOn && !Saving.CitySaver.IsLoading && !CityInterior.IsOpen;

    void Start()
    {
        mood = GetComponent<CityMood>();
        wealth = GetComponent<WealthGrowth>();
    }

    void Update()
    {
        if (!IsWatching)
            return;
        // The average still holds a pretended happiness for a moment after it is released.
        if (!earned && IsPretending)
            untilCheck = HeroRules.CheckSeconds;
        untilCheck -= Time.deltaTime;
        if (untilCheck > 0f)
            return;
        untilCheck += HeroRules.CheckSeconds;
        Check();
    }

    internal void Check()
    {
        earned |= IsHappy;
        EnsureHeroes();
    }

    internal void Save(Saving.SavedValues to) => to.Set("earned", earned);

    internal void Load(Saving.SavedValues from)
    {
        earned = from.Flag("earned");
        EnsureHeroes();
    }

    void EnsureHeroes()
    {
        if (!earned)
            return;
        var arrived = new List<HeroIdentity>();
        while (HeroIdentity.Choose() is { } hero)
            arrived.Add(hero);
        if (arrived.Count > 0 && !Saving.CitySaver.IsLoading)
            ArrivalNotice.Show(null, arrived.Count == 1 ? arrived[0].Title + " is among us" : "Two heroes are among us",
                "Watch who changes during a disaster");
    }
}
