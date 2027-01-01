using UnityEngine;

/// <summary>What stands at a moment of building underground. Every layer of dirt is dug out and held up by beams before the next one.
/// Then tarps are hung. When the work is done the tarps go first and the beams after them.</summary>
internal readonly struct DigSchedule
{
    const int MostLayers = 4;
    const float LayersDoneAt = .72f;
    const float TarpsHungAt = .84f;
    const float DiggingShare = .6f;
    const float SecondsToUncover = .9f;
    const float SecondsToClear = .9f;

    readonly float progress;
    readonly float secondsSince;

    internal int Layers { get; }

    internal bool IsFinished => progress >= 1;
    internal bool IsCleared => IsFinished && secondsSince >= SecondsToUncover + SecondsToClear;

    /// <param name="progress">Of the work, from 0 to 1.</param>
    /// <param name="secondsSince">How long ago the work was finished.</param>
    internal DigSchedule(float progress, float secondsSince) : this(progress, secondsSince, MostLayers) { }

    /// <param name="layers">A low floor is dug in fewer.</param>
    internal DigSchedule(float progress, float secondsSince, int layers)
    {
        Layers = layers;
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
