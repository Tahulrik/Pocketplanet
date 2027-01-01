using System;
using Saving;
using UnityEngine;

/// <summary>The points for opening the game on a new day: one part for keeping the budget, one for the city.</summary>
internal readonly struct DailyAward
{
    internal int Economy { get; }
    internal int Buildings { get; }
    internal int Total => Economy + Buildings;

    DailyAward(int economy, int buildings)
    {
        Economy = economy;
        Buildings = buildings;
    }

    internal static DailyAward For(int morale, int worth)
    {
        float stability = Mathf.InverseLerp(-BankReplay.MoraleLimit, BankReplay.MoraleLimit, morale);
        int economy = Mathf.RoundToInt(Mathf.Lerp(PointRates.WorstEconomy, PointRates.BestEconomy, stability));
        return new DailyAward(economy, Math.Min(worth / PointRates.WorthPerAwardPoint, PointRates.MostFromBuildings));
    }

    public static DailyAward operator +(DailyAward a, DailyAward b) => new(a.Economy + b.Economy, a.Buildings + b.Buildings);

    internal void Save(SavedValues to)
    {
        to.Set("awardEconomy", Economy);
        to.Set("awardBuildings", Buildings);
    }

    internal static DailyAward Load(SavedValues from) => new(from.Whole("awardEconomy"), from.Whole("awardBuildings"));
}
