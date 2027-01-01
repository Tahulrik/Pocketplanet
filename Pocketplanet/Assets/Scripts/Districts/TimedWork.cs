using Buildings;
using UnityEngine;

/// <summary>Work underground that only takes time.</summary>
internal sealed class TimedWork : IWorkInProgress
{
    readonly float needed;
    float worked;

    internal TimedWork(float seconds, float progress)
    {
        needed = seconds;
        worked = Mathf.Clamp01(progress) * seconds;
    }

    internal bool IsDone => worked >= needed;
    public float Progress => IsDone ? 1 : worked / needed;
    public float SecondsLeft => Mathf.Max(0, needed - worked) / WorkTimes.Pace(needed);

    internal void Advance(float seconds) => worked += seconds * WorkTimes.Pace(needed);
}
