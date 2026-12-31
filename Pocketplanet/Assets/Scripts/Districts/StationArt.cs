using PocketPlanet.Planet;
using UnityEngine;

internal static class StationArt
{
    const float BerthDistance = .88f;
    // The core, then the docks to its left and right, above and below.
    static readonly Vector2[] Docks = { Vector2.zero, new(-1.56f, 0), new(1.56f, 0), new(0, .92f), new(0, -.92f) };

    internal static Sprite Picture(StationPart part) => Resources.Load<Sprite>($"StationParts/{part}");
    internal static Sprite Icon(StationPart part) => part == StationPart.Core ? Resources.Load<Sprite>("StationParts/CoreIcon") : Picture(part);
    internal static Vector2 Dock(int dock) => Docks[dock];
    // Planes hang below the wings. Only the top wing is reached from above.
    internal static Vector2 Berth(int dock) => Docks[dock] + (Docks[dock].y > 0 ? Vector2.up : Vector2.down) * BerthDistance;
    internal static string NameOf(StationPart part) => part == StationPart.Core ? "Core" : "Habitation wing";
}
