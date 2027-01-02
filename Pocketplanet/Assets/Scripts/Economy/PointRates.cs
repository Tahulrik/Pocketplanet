using System;

/// <summary>How many points the player earns, and how fast.</summary>
internal static class PointRates
{
    /// <summary>The part of the new day bonus that even the poorest city gets, enough to build something every day.</summary>
    internal const int Flat = 50;
    /// <summary>Keeping the budget pays more than being wealthy.</summary>
    internal const int BestEconomy = 15;
    internal const int BestWealth = 10;
    internal const int PerLaboratory = 1;

    internal const float MostSecondsAway = 3600f;
    const int LeastPerHour = 6;
    const int MostPerHour = 18;
    const int WorthPerHourlyPoint = 5;

    internal static int PerHour(int worth) => Math.Min(LeastPerHour + worth / WorthPerHourlyPoint, MostPerHour);
}
