/// <summary>How many points the player earns, and how fast.</summary>
internal static class PointRates
{
    internal const int WorstEconomy = 1;
    internal const int BestEconomy = 10;
    internal const int WorthPerAwardPoint = 2;
    internal const int MostFromBuildings = 10;
    internal const int PerLaboratory = 1;

    /// <summary>A city worth 8 earns a point every 2 minutes.</summary>
    internal const float WorthMinutesPerPoint = 16f;
    /// <summary>Less than a good budget adds to the award, so leaving the game open never beats keeping it.</summary>
    internal const int MostWhilePlaying = 5;
}
