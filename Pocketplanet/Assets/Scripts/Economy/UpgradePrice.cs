/// <summary>What raising a building costs. The vault of a bank at level 1 can't hold enough for either level.</summary>
internal static class UpgradePrice
{
    internal static bool CanPay(GameHandler payer, int price) =>
        payer != null && (GodMode.Enabled || payer.gamePoints >= price);

    internal static void Pay(GameHandler payer, int price)
    {
        if (!GodMode.Enabled)
            payer.SpendGamePoint(price);
    }

    internal static string Label(int price) => GodMode.Enabled ? "Free" : GameHandler.Instance.PriceTag(price);

    internal const int SecondLevel = 25;
    internal const int ThirdLevel = 35;

    /// <summary>What is left of a price while somebody in the city makes upgrades cheaper.</summary>
    internal static int Today(int price) => UnityEngine.Mathf.RoundToInt(price * CityGuests.UpgradeShareNow);
}
