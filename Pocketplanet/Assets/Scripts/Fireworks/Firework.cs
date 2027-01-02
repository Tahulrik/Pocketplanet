using System;
using PocketPlanet.Planet;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>One rocket: it climbs with a trail of sparks and bursts into a ball of coloured blocks that sinks and fades.</summary>
internal sealed class Firework
{
    const float FlightSeconds = 1f;
    const float StraySeconds = 1.6f;
    const float GlowSeconds = 1.5f;
    const float FlashShare = .12f;
    const int Sparks = 48;
    const int TrailSparks = 6;
    const float TrailStep = .035f;
    const float Sink = .45f;
    const float StrayHeight = 3.2f;
    const float SparkSize = .06f;
    static readonly float[] Rings = { 1f, .7f, .4f };
    static readonly Color TrailColour = new(1f, .82f, .45f);
    static readonly Color[] Colours =
    {
        new(1f, .36f, .36f), new(1f, .8f, .3f), new(.45f, .95f, .5f), new(.4f, .75f, 1f), new(.85f, .5f, 1f), new(1f, .6f, .85f)
    };

    readonly Vector2 start, bend, end, up;
    readonly Color outer, inner;
    readonly float flight, size;
    readonly Action<Vector2> burst;
    float age;
    bool hasBurst;

    internal bool IsOver => age >= flight + GlowSeconds;

    Firework(Vector2 start, Vector2 bend, Vector2 end, Vector2 up, float flight, float size, Action<Vector2> burst)
    {
        (this.start, this.bend, this.end, this.up) = (start, bend, end, up);
        (this.flight, this.size, this.burst) = (flight, size, burst);
        outer = Colours[Random.Range(0, Colours.Length)];
        inner = Colours[Random.Range(0, Colours.Length)];
    }

    internal static Firework Over(Vector2 start, Vector2 end, Vector2 up, Action<Vector2> burst) =>
        new(start, Vector2.Lerp(start, end, .5f) + up * .3f, end, up, FlightSeconds, Random.Range(.6f, 1f), burst);

    /// <summary>Turns over in the air and comes down on something.</summary>
    internal static Firework Stray(Vector2 start, Vector2 target, Vector2 up, Action hit) =>
        new(start, Vector2.Lerp(start, target, .5f) + up * StrayHeight, target, up, StraySeconds, .4f, _ => hit());

    internal void Advance(float seconds)
    {
        age += seconds;
        if (hasBurst || age < flight)
            return;
        hasBurst = true;
        burst(end);
    }

    internal void Draw(EffectMesh mesh)
    {
        if (age < flight)
            DrawTrail(mesh, age / flight);
        else if (!IsOver)
            DrawBurst(mesh, (age - flight) / GlowSeconds);
    }

    void DrawTrail(EffectMesh mesh, float way)
    {
        for (int i = 0; i < TrailSparks; i++)
        {
            float back = way - i * TrailStep;
            if (back > 0f)
                Blocks.Square(mesh, PlaceAt(back), up, SparkSize, Faded(TrailColour, 1f - (float)i / TrailSparks));
        }
    }

    void DrawBurst(EffectMesh mesh, float glow)
    {
        if (glow < FlashShare)
            Blocks.Square(mesh, end, up, size * .5f, Faded(Color.white, 1f - glow / FlashShare));
        float spread = size * (1f - (1f - glow) * (1f - glow) * (1f - glow));
        var fall = up * (Sink * glow * glow);
        for (int i = 0; i < Sparks; i++)
        {
            int ring = i % Rings.Length;
            float angle = i * 2f * Mathf.PI / Sparks;
            var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Blocks.Square(mesh, end + direction * (spread * Rings[ring]) - fall, up, SparkSize, Faded(ring == 0 ? outer : inner, 1f - glow * glow));
        }
    }

    Vector2 PlaceAt(float way) => Vector2.Lerp(Vector2.Lerp(start, bend, way), Vector2.Lerp(bend, end, way), way);

    static Color Faded(Color color, float strength)
    {
        color.a = strength;
        return color;
    }
}
