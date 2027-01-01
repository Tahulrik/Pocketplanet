using Buildings;
using UnityEngine;

/// <summary>Something being built underground, behind an open scaffold. A shaft of a building on the street has no picture of its own yet.</summary>
internal sealed class DigSite
{
    static readonly Color Shaft = new Color32(38, 42, 62, 255);

    readonly IWorkInProgress work;
    readonly RoomSite scaffold;

    public RectTransform Root { get; }
    public bool IsOver => IsFinished && !scaffold.enabled;
    /// <summary>Work that was given up just leaves the ground as it was.</summary>
    public bool IsFinished => work.Progress >= 1;

    public DigSite(RectTransform parent, IWorkInProgress work, Vector2 size, bool needsGround, Sprite art)
    {
        this.work = work;
        Root = OverlayFactory.CreateRect(parent, "Dig site");
        Root.sizeDelta = size;
        if (art != null || needsGround)
            HouseWidgets.Panel(Root, "Shaft", 0, 0, size.x, size.y, art != null ? Color.white : Shaft, art);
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
        scaffold.Show(!IsFinished, progress * 60, progress);
    }
}
