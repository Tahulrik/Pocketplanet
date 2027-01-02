using System;
using Buildings;
using Citizens;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>Chooses one of the possible events when the city is happy enough.</summary>
internal sealed class HappinessEvents : MonoBehaviour
{
    /// <summary>The average of all residents, from -100 to 100, that brings an event.</summary>
    internal const float Threshold = 80f;
    const float CheckSeconds = 5f;

    /// <summary>Tests switch it off, so that nothing happens in the middle of one.</summary>
    internal static bool IsOn { get; set; } = true;

    IHappinessEvent[] events;
    CityMood mood;
    WealthGrowth wealth;
    float untilCheck = CheckSeconds;

    // What the debug menu pretends is not an achievement.
    bool IsPretending => GodMode.Enabled || GodMode.ProtectCity || mood.Fixed.HasValue || wealth.Fixed.HasValue;

    bool IsHappy => !IsPretending && mood.IsKnown && mood.Average >= Threshold;

    void Start()
    {
        events = GetComponents<IHappinessEvent>();
        mood = GetComponent<CityMood>();
        wealth = GetComponent<WealthGrowth>();
    }

    void Update()
    {
        if (!IsOn || Saving.CitySaver.IsLoading || CityInterior.IsOpen)
            return;
        // The average still holds a pretended happiness for a moment after it is released.
        if (IsPretending)
            untilCheck = CheckSeconds;
        untilCheck -= Time.deltaTime;
        if (untilCheck > 0f)
            return;
        untilCheck += CheckSeconds;
        Check();
    }

    internal void Check()
    {
        if (IsHappy && !Array.Exists(events, one => one.HasHappened))
            events[Random.Range(0, events.Length)].Begin();
    }
}
