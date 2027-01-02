using Buildings;
using UnityEngine;

internal abstract partial class BuriedBuilding
{
    TimedWork growth;

    internal int Level { get; private set; } = 1;
    internal TimedWork Growth => growth;
    private protected virtual TimedWork Furnishing => null;
    internal bool CanGrow => Standing && Work == null && Level < LevelRules.Highest;
    /// <summary>What goes on here now, if anything.</summary>
    internal IWorkInProgress Work => IsUnderConstruction ? this : growth ?? Furnishing;

    /// <summary>What the next level brings, for the question that comes first.</summary>
    internal abstract string NextBenefit { get; }

    internal bool Grow()
    {
        if (!CanGrow)
            return false;
        BeginGrowth(0);
        return true;
    }

    void BeginGrowth(float progress) => growth = new TimedWork(LevelRules.SecondsFor(Level + 1), progress);

    void WorkOnGrowth()
    {
        if (growth == null)
            return;
        growth.Advance(Time.deltaTime);
        if (!growth.IsDone)
            return;
        growth = null;
        SetLevel(Level + 1);
        Health += LevelRules.HealthPerLevel;
        AudioManager.Active?.At(Cue.Build, transform.position, .42f);
        Restored?.Invoke();
    }

    void SetLevel(int level)
    {
        MaxHealth += (level - Level) * LevelRules.HealthPerLevel;
        Level = level;
    }

    void LoseLevels()
    {
        growth = null;
        SetLevel(1);
    }
}
