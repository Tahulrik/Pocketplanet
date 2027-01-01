using Buildings;
using UnityEngine;

internal abstract partial class BuriedBuilding : IWorkInProgress
{
    float secondsNeeded;
    float worked;

    /// <summary>Until it is finished it shelters, stores and powers nothing.</summary>
    internal bool IsUnderConstruction => worked < secondsNeeded;
    internal bool HasCollapsed => Health <= 0;
    protected abstract float BuildSeconds { get; }
    public float Progress => IsUnderConstruction ? worked / secondsNeeded : 1;
    public float SecondsLeft => Mathf.Max(0, secondsNeeded - worked) / WorkTimes.Pace(secondsNeeded);

    internal void BeginConstruction(float progress = 0)
    {
        secondsNeeded = BuildSeconds;
        worked = Mathf.Clamp01(progress) * secondsNeeded;
        Restored?.Invoke();
    }

    internal bool Rebuild()
    {
        if (!HasCollapsed)
            return false;
        BeginConstruction();
        return Repair();
    }

    void Update()
    {
        if (!IsUnderConstruction || Saving.CitySaver.IsLoading)
            return;
        worked += Time.deltaTime * WorkTimes.Pace(secondsNeeded);
        if (IsUnderConstruction)
            return;
        AudioManager.Active?.At(Cue.Build, transform.position, .42f);
        Restored?.Invoke();
    }
}
