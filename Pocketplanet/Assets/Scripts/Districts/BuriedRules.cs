/// <summary>Everything to tune about the three levels underground. Lists start at level 1.</summary>
internal static class BuriedRules
{
    internal static readonly int[] Beds = { 4, 8, 12 };
    internal static readonly int[] VaultRoom = { Treasury.VaultRoom, 100, 150 };
    internal static readonly float[] Fuel = { 90f, 180f, 300f };
    /// <summary>How far a generator reaches to each side.</summary>
    internal static readonly float[] GeneratorReach = { 6f, 8f, 10f };
    /// <summary>How far away people still run to an entrance when danger comes.</summary>
    internal static readonly float[] AlarmRange = { 3.5f, 5f, 7f };
    /// <summary>How far the corridors of an entrance go.</summary>
    internal static readonly float[] CorridorSpan = { ShelterNetwork.MaxSpan, 4.2f, 5.2f };

    static readonly int[] Prices = { 0, 5, 8 };

    internal static int PriceOf(int level) => UpgradePrice.Today(Buildings.LevelRules.At(Prices, level));
}
