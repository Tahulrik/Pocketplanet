using Saving;
using UnityEngine;

/// <summary>The points for opening the game on a new day: a flat part, one for keeping the budget and one for the city's wealth. Interest and the laboratories in space come on top.</summary>
internal readonly struct DailyAward
{
    internal int Flat { get; }
    internal int Economy { get; }
    internal int Wealth { get; }
    internal int Interest { get; }
    internal int Science { get; }
    internal int Total => Flat + Economy + Wealth + Interest + Science;

    DailyAward(int flat, int economy, int wealth, int interest = 0, int science = 0)
    {
        Flat = flat;
        Economy = economy;
        Wealth = wealth;
        Interest = interest;
        Science = science;
    }

    internal static DailyAward For(int morale, float wealth) => new(PointRates.Flat,
        Share(-BankReplay.MoraleLimit, BankReplay.MoraleLimit, morale, PointRates.BestEconomy),
        Share(CityScale.Lowest, CityScale.Highest, wealth, PointRates.BestWealth));

    static int Share(float worst, float best, float value, int most) =>
        Mathf.RoundToInt(Mathf.InverseLerp(worst, best, value) * most);

    internal static DailyAward OfInterest(int points) => new(0, 0, 0, points);

    internal static DailyAward OfScience(int laboratories) => new(0, 0, 0, 0, laboratories * PointRates.PerLaboratory);

    public static DailyAward operator +(DailyAward a, DailyAward b) => new(a.Flat + b.Flat, a.Economy + b.Economy,
        a.Wealth + b.Wealth, a.Interest + b.Interest, a.Science + b.Science);

    internal void Save(SavedValues to)
    {
        to.Set("awardFlat", Flat);
        to.Set("awardEconomy", Economy);
        to.Set("awardWealth", Wealth);
        to.Set("awardInterest", Interest);
        to.Set("awardScience", Science);
    }

    /// <summary>Older saves have a part for buildings in place of the flat one.</summary>
    internal static DailyAward Load(SavedValues from) => new(from.Whole("awardFlat", from.Whole("awardBuildings")),
        from.Whole("awardEconomy"), from.Whole("awardWealth"), from.Whole("awardInterest"), from.Whole("awardScience"));
}
