using Buildings;
using UnityEngine;

/// <summary>What the bank pays for saved points when a new day starts.</summary>
internal static class Interest
{
    const int Step = 10;

    internal static int On(int saved, Building_Normal_Service_Bank bank) => bank == null ? 0
        : Mathf.Clamp(saved / Step * LevelRules.At(LevelRules.InterestPerTen, bank.Growth.Level), 0, Most(bank.Growth.Level));

    internal static string Describe(int level) => $"{LevelRules.At(LevelRules.InterestPerTen, level)} for every {Step} saved, at most {Most(level)}";

    internal static string Report(Building_Normal_Service_Bank bank) =>
        Most(bank.Growth.Level) > 0 ? $"\nInterest {Describe(bank.Growth.Level)}" : "";

    static int Most(int level) => LevelRules.At(LevelRules.MostInterest, level);
}
