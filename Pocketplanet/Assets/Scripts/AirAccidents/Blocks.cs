using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Rectangles that stand upright on the planet, for effects that lie anywhere around it.</summary>
internal static class Blocks
{
    internal static void Square(EffectMesh mesh, Vector2 centre, Vector2 up, float size, Color color) =>
        Box(mesh, centre, up, size, size, color);

    internal static void Box(EffectMesh mesh, Vector2 centre, Vector2 up, float width, float height, Color color)
    {
        var y = up * (height / 2f);
        var x = -Vector2.Perpendicular(up) * (width / 2f);
        mesh.Quad(centre - x - y, centre + x - y, centre + x + y, centre - x + y, color);
    }
}
