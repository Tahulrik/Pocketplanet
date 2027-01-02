using Buildings;
using UnityEngine;

internal abstract partial class BuriedBuilding : IWorkInProgress
{
    TimedWork construction;

    /// <summary>Until it is finished it shelters, stores and powers nothing.</summary>
    internal bool IsUnderConstruction => construction is { IsDone: false };
    internal bool HasCollapsed => Health <= 0;
    protected abstract float BuildSeconds { get; }
    public float Progress => construction?.Progress ?? 1;
    public float SecondsLeft => construction?.SecondsLeft ?? 0;

    internal void BeginConstruction(float progress = 0)
    {
        construction = new TimedWork(BuildSeconds, progress);
        Restored?.Invoke();
    }

    internal bool Rebuild()
    {
        if (!HasCollapsed)
            return false;
        BeginConstruction();
        return Repair();
    }

    protected virtual void Update()
    {
        if (Saving.CitySaver.IsLoading)
            return;
        WorkOnGrowth();
        if (!IsUnderConstruction)
            return;
        construction.Advance(Time.deltaTime);
        if (IsUnderConstruction)
            return;
        AudioManager.Active?.At(Cue.Build, transform.position, .42f);
        Restored?.Invoke();
    }
}
