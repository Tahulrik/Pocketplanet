using UnityEngine;

/// <summary>What stands at a moment of building underground. Every layer of dirt is dug out and held up by beams before the next one.
/// Then tarps are hung. When the work is done the tarps go first and the beams after them.</summary>
internal readonly struct DigSchedule
{
    internal const int Layers = 4;
    const float LayersDoneAt = .72f;
    const float TarpsHungAt = .84f;
    const float DiggingShare = .6f;
    const float SecondsToUncover = .9f;
    const float SecondsToClear = .9f;

    readonly float progress;
    readonly float secondsSince;

    internal bool IsFinished => progress >= 1;
    internal bool IsCleared => IsFinished && secondsSince >= SecondsToUncover + SecondsToClear;

    /// <param name="progress">Of the work, from 0 to 1.</param>
    /// <param name="secondsSince">How long ago the work was finished.</param>
    internal DigSchedule(float progress, float secondsSince)
    {
        this.progress = progress;
        this.secondsSince = secondsSince;
    }

    internal float Dug(int layer) => Mathf.Clamp01(In(layer) / DiggingShare);

    internal float Beams(int layer) => IsFinished
        ? Mathf.Clamp01((1 - (secondsSince - SecondsToUncover) / SecondsToClear) * Layers - layer)
        : Mathf.Clamp01((In(layer) - DiggingShare) / (1 - DiggingShare));

    internal float Tarps => IsFinished
        ? 1 - Mathf.Clamp01(secondsSince / SecondsToUncover)
        : Mathf.InverseLerp(LayersDoneAt, TarpsHungAt, progress);

    float In(int layer) => progress / LayersDoneAt * Layers - layer;
}
