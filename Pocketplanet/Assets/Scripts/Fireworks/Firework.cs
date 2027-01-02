using System;
using PocketPlanet.Planet;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>One rocket: it climbs on a tail of glowing embers, slows down and bursts.</summary>
internal sealed class Firework
{
    const float StraySeconds = 1.6f;
    const float StrayHeight = 3.6f;
    const float StraySize = .5f;
    const float HeadSize = .07f;
    const float EmberSize = .05f;
    const int Embers = 16;
    const float TailSeconds = .42f;
    const float EmberDrift = .09f;
    const float EmberFall = .25f;
    static readonly Vector2 ClimbSeconds = new(.95f, 1.25f);
    static readonly Vector2 Size = new(.95f, 1.6f);
    static readonly Color Head = new(1f, .97f, .82f);
    static readonly Color Hot = new(1f, .8f, .4f);
    static readonly Color Cold = new(.9f, .32f, .12f);

    readonly Vector2 start, bend, end, up;
    readonly float flight, slowing;
    readonly Burst burst;
    readonly Action<Vector2> onBurst;
    float age;
    bool hasBurst;

    internal bool IsOver => hasBurst && burst.IsOver;

    Firework(Vector2 start, Vector2 bend, Vector2 end, Vector2 up, float flight, float slowing, Burst burst, Action<Vector2> onBurst)
    {
        (this.start, this.bend, this.end, this.up) = (start, bend, end, up);
        (this.flight, this.slowing, this.burst, this.onBurst) = (flight, slowing, burst, onBurst);
    }

    internal static Firework Over(Vector2 start, Vector2 end, Vector2 up, Action<Vector2> onBurst) =>
        new(start, Vector2.Lerp(start, end, .5f) + up * .3f, end, up, Within(ClimbSeconds), 2f, new Burst(BurstStyle.Any(), end, up, Within(Size)), onBurst);

    /// <summary>Turns over in the air and comes down on something.</summary>
    internal static Firework Stray(Vector2 start, Vector2 target, Vector2 up, Action hit) =>
        new(start, Vector2.Lerp(start, target, .5f) + up * StrayHeight, target, up, StraySeconds, 1f, new Burst(BurstStyle.Small(), target, up, StraySize), _ => hit());

    internal void Advance(float seconds)
    {
        age += seconds;
        if (hasBurst)
            burst.Advance(seconds);
        if (hasBurst || age < flight)
            return;
        hasBurst = true;
        onBurst(end);
    }

    internal void Draw(EffectMesh tails, EffectMesh bursts)
    {
        if (age < flight + TailSeconds)
            DrawTail(tails);
        if (hasBurst)
            burst.Draw(bursts);
    }

    void DrawTail(EffectMesh mesh)
    {
        var aside = Vector2.Perpendicular(up);
        for (int i = Embers; i > 0; i--)
        {
            float old = (float)i / Embers;
            float then = age - old * TailSeconds;
            if (then <= 0f || then > flight)
                continue;
            float drift = Mathf.Sin(Mathf.Floor(then * 60f) * 12.9f) * EmberDrift * old;
            var place = PlaceAt(then) + aside * drift - up * (EmberFall * old * old);
            Blocks.Square(mesh, place, up, EmberSize * (1.1f - .6f * old), Faded(Color.Lerp(Hot, Cold, old), 1f - old * old));
        }
        if (age < flight)
            Blocks.Square(mesh, PlaceAt(age), up, HeadSize, Head);
    }

    Vector2 PlaceAt(float time)
    {
        float way = 1f - Mathf.Pow(1f - Mathf.Clamp01(time / flight), slowing);
        return Vector2.Lerp(Vector2.Lerp(start, bend, way), Vector2.Lerp(bend, end, way), way);
    }

    static float Within(Vector2 range) => Random.Range(range.x, range.y);

    static Color Faded(Color colour, float strength)
    {
        colour.a = strength;
        return colour;
    }
}
