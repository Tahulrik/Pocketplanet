using System;
using Buildings;
using UnityEngine;

/// <summary>Hangs a sign on every entrance that leads to no bunker yet.</summary>
internal sealed class DeadEndSigns : IDisposable
{
    static readonly Color Board = new(.98f, .95f, .86f);
    static readonly Color Ink = new(.2f, .2f, .25f);
    static readonly Color Warning = new(.86f, .22f, .2f);
    static readonly DoorSign sign = new("Dead end sign", Paint);

    readonly EntranceRoutes entrances;

    internal DeadEndSigns(EntranceRoutes entrances)
    {
        this.entrances = entrances;
        entrances.Changed += Hang;
    }

    public void Dispose() => entrances.Changed -= Hang;

    void Hang()
    {
        foreach (var route in entrances.All)
            sign.Show(route.Entrance, route.Reached.Count == 0);
    }

    // A white board with a crossed out arrow down.
    static Color Paint(Vector2 point)
    {
        float side = Mathf.Abs(point.x), edge = Mathf.Max(side, Mathf.Abs(point.y));
        if (edge > .97f)
            return Color.clear;
        if (edge > .8f || Mathf.Abs(point.x - point.y) < .16f)
            return Warning;
        bool shaft = side < .17f && point.y is > -.1f and < .62f;
        bool tip = point.y is > -.62f and <= -.1f && side < (point.y + .62f) * .95f;
        return shaft || tip ? Ink : Board;
    }
}
