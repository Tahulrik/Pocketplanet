using PocketPlanet.Planet;
using UnityEngine;

internal sealed class BlockmanTrail : MonoBehaviour
{
    const float Lifetime = .46f;
    const float Interval = 1f / 60;
    readonly Vector3[] positions = new Vector3[32];
    readonly float[] times = new float[32];
    readonly bool[] behind = new bool[32];
    int count;
    int samples;
    EffectMesh front;
    EffectMesh back;
    BlockmanDepth depth;
    Transform anchor;

    public void Follow(Transform body, BlockmanDepth layer)
    {
        anchor = body;
        depth = layer;
        front = EffectMesh.Create(transform, "Flight trail in front", BlockmanDepth.InFront - 1);
        back = EffectMesh.Create(transform, "Flight trail behind", BlockmanDepth.Behind - 1);
    }

    void OnDisable()
    {
        count = 0;
        if (front != null)
            Present();
    }

    void LateUpdate()
    {
        float now = Time.time;
        while (count > 0 && now - times[count - 1] > Lifetime)
            count--;
        Vector3 head = anchor.TransformPoint(Vector3.down * .036f);
        if (count > 0 && (head - positions[0]).sqrMagnitude > 1f)
            count = 0;
        if (count == 0 || (now - times[0] >= Interval && (head - positions[0]).sqrMagnitude > .000025f))
            Sample(head, now);

        if (count < 2)
        {
            Present();
            return;
        }

        var local = transform.worldToLocalMatrix;
        Vector2 start = local.MultiplyPoint3x4(head);
        Vector2 edge = Vector2.zero;
        for (int i = 0; i < count; i++)
        {
            var mesh = behind[i] ? back : front;
            Vector2 end = local.MultiplyPoint3x4(positions[i]);
            float width = Width(now - times[i]);
            if ((end - start).sqrMagnitude > .000001f)
            {
                var next = Vector2.Perpendicular((end - start).normalized) * width;
                Segment(mesh, start, end, edge == Vector2.zero ? next : edge, next, Mathf.Clamp01(width * 42));
                edge = next;
            }
            if ((samples - i) % 3 == 0)
                Spark(mesh, end, now - times[i], times[i]);
            start = end;
        }
        Present();
    }

    void Present()
    {
        front.Present();
        back.Present();
    }

    void Sample(Vector3 head, float now)
    {
        samples++;
        count = Mathf.Min(count + 1, positions.Length);
        for (int i = count - 1; i > 0; i--)
        {
            positions[i] = positions[i - 1];
            times[i] = times[i - 1];
            behind[i] = behind[i - 1];
        }
        positions[0] = head;
        times[0] = now;
        behind[0] = depth.IsBehind;
    }

    static float Width(float elapsed) => .047f * (1f - elapsed / Lifetime);

    static void Segment(EffectMesh mesh, Vector2 a, Vector2 b, Vector2 x, Vector2 y, float alpha)
    {
        mesh.Quad(a - x, b - y, b + y, a + x, new Color(.99f, .18f, .12f, alpha * .84f));
        mesh.Quad(a - x * .45f, b - y * .45f, b + y * .45f, a + x * .45f,
            new Color(1f, .66f, .15f, alpha));
        mesh.Quad(a - x * .2f, b - y * .2f, b + y * .2f, a + x * .2f,
            new Color(1f, 1f, .84f, alpha));
    }

    static void Spark(EffectMesh mesh, Vector2 point, float age, float seed)
    {
        float t = age / Lifetime;
        float size = .024f * (1f - t);
        point.y += Mathf.Sin(seed * 71f) * (.04f + .13f * t);
        mesh.Block(point, size * 1.8f, size, new Color(1f, .85f, .41f, 1f - t));
    }
}
