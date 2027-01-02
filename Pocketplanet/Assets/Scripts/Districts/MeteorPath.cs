using UnityEngine;

internal readonly struct MeteorPath
{
    readonly Vector2 start;
    readonly Vector2 step;
    readonly float radius;

    internal MeteorPath(Vector2 before, Vector2 after, float radius)
    {
        start = before;
        step = after - before;
        this.radius = radius;
    }

    internal bool Meets(Vector2 point, float targetRadius)
    {
        float reach = radius + targetRadius;
        float length = step.sqrMagnitude;
        Vector2 offset = point - start;
        float t = length == 0 ? 0 : Mathf.Clamp01(Vector2.Dot(offset, step) / length);
        return (offset - step * t).sqrMagnitude <= reach * reach;
    }
}
