using PocketPlanet.Planet;
using UnityEngine;

/// <summary>The gust that Blockzilla's tail whips around it, low over the ground.</summary>
internal sealed class TailSweep : MonoBehaviour
{
    const float Seconds = .62f;
    const float TurnShare = .7f;
    const float Trail = 2.4f;
    const float Height = .42f;
    const int Pieces = 22;
    public const float Reach = 1.55f;
    static readonly Vector2 Size = new(Reach, .3f);
    static readonly Color Wind = new(1f, .97f, .82f, .85f);
    static readonly Color Dust = new(.85f, .68f, .5f, .6f);

    EffectMesh mesh;
    float age;

    public static void Play(Transform body)
    {
        if (!body.TryGetComponent(out TailSweep sweep))
        {
            sweep = body.gameObject.AddComponent<TailSweep>();
            sweep.mesh = EffectMesh.Create(body, "Tail sweep", 5);
        }
        sweep.age = 0;
        sweep.enabled = true;
    }

    void Update()
    {
        age += Time.deltaTime;
        float t = age / Seconds;
        if (t >= 1f)
            enabled = false;
        else
            Draw(t);
        mesh.Present();
    }

    void OnDisable() => mesh.Present();

    // The tail starts on the right, passes in front of the body to the left, and returns behind it.
    void Draw(float t)
    {
        float head = -Mathf.PI * 2f * Mathf.Min(1f, t / TurnShare);
        float fade = Mathf.Clamp01((1f - t) / (1f - TurnShare));
        for (int i = 0; i < Pieces; i++)
        {
            float near = 1f - i / (float)Pieces;
            float far = 1f - (i + 1) / (float)Pieces;
            float from = head + Trail * (1f - near);
            float to = head + Trail * (1f - far);
            if (from > 0f)
                break;
            Slice(from, Mathf.Min(to, 0f), near * fade, far * fade);
        }
        for (int i = 0; i < 12; i++)
            Puff(i, head, t);
    }

    void Slice(float from, float to, float near, float far)
    {
        if (Mathf.Sin((from + to) * .5f) > 0f)
            return;
        var color = Wind;
        color.a *= near;
        Ribbon(from, to, .2f * near, .2f * far, color);
        Ribbon(from, to, .07f * near, .07f * far, new Color(1f, 1f, 1f, near));
    }

    void Ribbon(float from, float to, float wide, float wider, Color color)
    {
        var a = Around(from);
        var b = Around(to);
        mesh.Quad(a - Vector2.up * wide, b - Vector2.up * wider, b + Vector2.up * wider, a + Vector2.up * wide, color);
    }

    void Puff(int index, float head, float t)
    {
        float angle = -Mathf.PI * (index + .5f) / 12f;
        if (angle < head)
            return;
        var place = Around(angle) * new Vector2(1f + .25f * t, 1f);
        place.y = .05f + .25f * t * (1 + index % 3);
        float size = .2f * (1f - t);
        mesh.Block(place, size, size * .7f, Dust);
    }

    static Vector2 Around(float angle) => new(Mathf.Cos(angle) * Size.x, Height + Mathf.Sin(angle) * Size.y);
}
