using Buildings;
using UnityEngine;

/// <summary>Something being built underground.</summary>
internal sealed class DigSite
{
    readonly IWorkInProgress work;
    readonly DigView view;
    float secondsSince;

    public RectTransform Root { get; }
    public bool IsOver => Schedule.IsCleared;
    /// <summary>Work that was given up just leaves the ground as it was.</summary>
    public bool IsFinished => Schedule.IsFinished;
    DigSchedule Schedule => new(work.Progress, secondsSince);

    public DigSite(RectTransform parent, IWorkInProgress work, Vector2 size)
    {
        this.work = work;
        Root = OverlayFactory.CreateRect(parent, "Dig site");
        Root.sizeDelta = size;
        view = DigView.Create(Root);
    }

    public void Draw()
    {
        if (IsFinished)
            secondsSince += Time.deltaTime;
        view.Show(Schedule);
    }
}
