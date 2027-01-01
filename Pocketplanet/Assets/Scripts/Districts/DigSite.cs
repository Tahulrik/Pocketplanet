using Buildings;
using UnityEngine;

/// <summary>Something being built underground: first the hole is dug, then a scaffold with blue tarps goes up in it.</summary>
internal sealed class DigSite
{
    const float DugAt = .4f;
    const float CoveredAt = .65f;
    const float SecondsToCover = 4;

    readonly IWorkInProgress work;
    readonly DigFace hole;
    readonly RoomSite scaffold;

    public RectTransform Root { get; }
    public bool IsOver => IsFinished && !scaffold.enabled;
    /// <summary>Work that was given up just leaves the ground as it was.</summary>
    public bool IsFinished => work.Progress >= 1;

    public DigSite(RectTransform parent, IWorkInProgress work, Vector2 size)
    {
        this.work = work;
        Root = OverlayFactory.CreateRect(parent, "Dig site");
        Root.sizeDelta = size;
        hole = DigFace.Create(Root);
        scaffold = RoomSite.Create(Frame(size), true);
    }

    // The scaffold is drawn for the rooms of a house, which are shown half as big.
    RectTransform Frame(Vector2 size)
    {
        var frame = OverlayFactory.CreateRect(Root, "Scaffold");
        frame.sizeDelta = size / 2;
        frame.localScale = Vector3.one * 2;
        return frame;
    }

    public void Draw()
    {
        float progress = work.Progress;
        hole.enabled = !IsFinished;
        hole.Show(progress / DugAt);
        if (progress > DugAt)
            scaffold.Show(!IsFinished, Mathf.InverseLerp(DugAt, CoveredAt, progress) * SecondsToCover, progress);
    }
}
