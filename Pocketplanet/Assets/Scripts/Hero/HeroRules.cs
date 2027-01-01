/// <summary>Everything to tune about how a city earns Blockman.</summary>
internal static class HeroRules
{
    internal const int SmallestCity = 20;
    /// <summary>Of all residents, from -100 to 100. It takes many different buffs, or a budget that was kept for a while.</summary>
    internal const float Happiness = 80f;
    /// <summary>Of all buildings, from -100 to 100. They are wealthy from 60.</summary>
    internal const float Wealth = 75f;
    /// <summary>On how many different days the city has to be like that. They don't have to follow each other.</summary>
    internal const int Days = 7;

    internal const float CheckSeconds = 5f;

    internal static bool AreMet(int buildings, float happiness, float wealth) =>
        buildings >= SmallestCity && happiness >= Happiness && wealth >= Wealth;
}
