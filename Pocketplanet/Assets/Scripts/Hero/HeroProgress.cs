using System;
using Saving;

/// <summary>On how many days the city did well enough for Blockman, and whether he has come. Once earned he stays.</summary>
internal sealed class HeroProgress
{
    int lastDay;

    internal int Days { get; private set; }
    internal bool IsEarned => Days >= HeroRules.Days;
    internal int Heroes => Math.Min(2, Days / HeroRules.Days);

    internal void Count(DateTime today)
    {
        int day = today.Year * 10000 + today.Month * 100 + today.Day;
        if (Heroes == 2 || day == lastDay)
            return;
        lastDay = day;
        Days++;
    }

    /// <summary>Lets the same real date count once more.</summary>
    internal void BeginDay() => lastDay = 0;

    internal void Save(SavedValues to)
    {
        to.Set("days", Days);
        to.Set("lastDay", lastDay);
        to.Set("earned", IsEarned);
    }

    // A city that has earned him keeps him, also when the rules get harder later.
    internal void Load(SavedValues from)
    {
        int days = Math.Max(0, from.Whole("days"));
        Days = from.Flag("earned") ? Math.Max(days, HeroRules.Days) : days;
        lastDay = from.Whole("lastDay");
    }
}
