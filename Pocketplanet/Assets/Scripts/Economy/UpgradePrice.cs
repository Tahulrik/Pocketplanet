/// <summary>What raising a building costs. The vault of a bank at level 1 can't hold enough for either level.</summary>
internal static class UpgradePrice
{
    internal const int SecondLevel = 25;
    internal const int ThirdLevel = 35;

    /// <summary>What is left of a price while somebody in the city makes upgrades cheaper.</summary>
    internal static int Today(int price) => UnityEngine.Mathf.RoundToInt(price * CityGuests.UpgradeShareNow);
}
