using System;
using Saving;
using UnityEngine;

/// <summary>The points for opening the game on a new day: one part for keeping the budget, one for the city, one for saving, one for the laboratories in space.</summary>
internal readonly struct DailyAward
{
    internal int Economy { get; }
    internal int Buildings { get; }
    internal int Interest { get; }
    internal int Science { get; }
    internal int Total => Economy + Buildings + Interest + Science;

    DailyAward(int economy, int buildings, int interest = 0, int science = 0)
    {
        Science = science;
        Interest = interest;
        Economy = economy;
        Buildings = buildings;
    }

    internal static DailyAward For(int morale, int worth)
    {
        float stability = Mathf.InverseLerp(-BankReplay.MoraleLimit, BankReplay.MoraleLimit, morale);
        int economy = Mathf.RoundToInt(Mathf.Lerp(PointRates.WorstEconomy, PointRates.BestEconomy, stability));
        return new DailyAward(economy, Math.Min(worth / PointRates.WorthPerAwardPoint, PointRates.MostFromBuildings));
    }

    internal static DailyAward OfInterest(int points) => new(0, 0, points);

    internal static DailyAward OfScience(int laboratories) => new(0, 0, 0, laboratories * PointRates.PerLaboratory);

    public static DailyAward operator +(DailyAward a, DailyAward b) =>
        new(a.Economy + b.Economy, a.Buildings + b.Buildings, a.Interest + b.Interest, a.Science + b.Science);

    internal void Save(SavedValues to)
    {
        to.Set("awardEconomy", Economy);
        to.Set("awardBuildings", Buildings);
        to.Set("awardInterest", Interest);
        to.Set("awardScience", Science);
    }

    internal static DailyAward Load(SavedValues from) => 
        new(from.Whole("awardEconomy"), from.Whole("awardBuildings"), from.Whole("awardInterest"), from.Whole("awardScience"));
}
