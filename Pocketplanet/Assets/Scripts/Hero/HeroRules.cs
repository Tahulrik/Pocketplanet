/// <summary>Everything to tune about how a city earns Blockman.</summary>
internal static class HeroRules
{
    internal const int SmallestCity = 20;
    /// <summary>Of all residents, from 0 to 100. Without keeping the budget for a while it stays near 50.</summary>
    internal const float Happiness = 80f;
    /// <summary>Of all buildings, from 0 to 4. At 3.5 half of them are wealthy and the rest comfortable.</summary>
    internal const float Wealth = 3.5f;
    /// <summary>On how many different days the city has to be like that. They don't have to follow each other.</summary>
    internal const int Days = 7;

    internal const float CheckSeconds = 5f;

    internal static bool AreMet(int buildings, float happiness, float wealth) =>
        buildings >= SmallestCity && happiness >= Happiness && wealth >= Wealth;
}
