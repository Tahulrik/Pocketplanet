using Buildings;
using Citizens;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>One draw per visit to either end of the happiness scale.</summary>
internal sealed class HappinessEvents : MonoBehaviour
{
    /// <summary>The average of all residents, from -100 to 100, that brings an event.</summary>
    internal const float Threshold = 80f;
    const float SettleSeconds = 5f;

    /// <summary>Tests switch it off, so that nothing happens in the middle of one.</summary>
    internal static bool IsOn { get; set; } = true;

    IHappinessEvent[] happy;
    IHappinessEvent[] unhappy;
    int lastBand;
    CityMood mood;
    WealthGrowth wealth;
    float untilCheck = SettleSeconds;

    // What the debug menu pretends is not an achievement.
    bool IsPretending => GodMode.Enabled || GodMode.ProtectCity || mood.Fixed.HasValue || wealth.Fixed.HasValue;

    void Start()
    {
        happy = new IHappinessEvent[] { GetComponent<HeroArrival>(), new LandmarkArrival(ArrivalGroup.Robot) };
        unhappy = new IHappinessEvent[] { new LandmarkArrival(ArrivalGroup.Villain), new MonsterArrival() };
        mood = GetComponent<CityMood>();
        wealth = GetComponent<WealthGrowth>();
    }

    void LateUpdate()
    {
        if (!IsOn || Saving.CitySaver.IsLoading || CityInterior.IsOpen)
            return;
        // The average still holds a pretended happiness for a moment after it is released.
        if (IsPretending)
        {
            untilCheck = SettleSeconds;
            return;
        }
        if (untilCheck > 0f)
        {
            untilCheck -= Time.deltaTime;
            return;
        }
        Check();
    }

    internal void Check()
    {
        if (IsPretending || !mood.IsKnown)
            return;
        int band = mood.Average >= Threshold ? 1 : mood.Average <= -Threshold ? -1 : 0;
        if (band == lastBand)
            return;
        lastBand = band;
        if (band != 0)
            Draw(band > 0 ? happy : unhappy, Random.Range(0, 2));
    }

    static void Draw(IHappinessEvent[] choices, int first)
    {
        if (!choices[first].TryBegin())
            choices[1 - first].TryBegin();
    }

    internal void Save(Saving.SavedValues to) => to.Set("happinessBand", lastBand);
    internal void Load(Saving.SavedValues from) => lastBand = from.Whole("happinessBand");
}
