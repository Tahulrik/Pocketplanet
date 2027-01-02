using PocketPlanet.Planet;
using UnityEngine;

/// <summary>The sparks of one firework. They fly out from a flash, are stopped by the air, sink and go out, with their trails behind them.</summary>
internal sealed class Burst
{
    const float FlashSeconds = .16f;
    const float GlowSeconds = .9f;
    const float GlowStrength = .3f;
    const float WideGlow = 2.4f;
    const float NearGlow = 1f;
    const float FlashReach = .8f;
    const float WhiteHotShare = .12f;
    const float FadesFrom = .55f;
    const float FlickersPerSecond = 16f;
    const float InnerBall = .5f;
    const float RingTilt = .3f;
    const float GoldenAngle = 2.39996f;

    readonly BurstStyle style;
    readonly Vector2 centre, up, right;
    readonly float size;
    readonly Vector2[] directions;
    readonly float[] lives;
    // How far the sparks have flown and sunk now and at each step of their trails.
    readonly (float Flown, float Sunk)[] steps;
    float age;

    internal bool IsOver => age >= style.Seconds;

    internal Burst(BurstStyle style, Vector2 centre, Vector2 up, float size)
    {
        (this.style, this.centre, this.up, this.size) = (style, centre, up, size);
        right = -Vector2.Perpendicular(up);
        directions = new Vector2[style.Sparks];
        lives = new float[style.Sparks];
        steps = new (float, float)[style.TrailSteps + 1];
        Spread();
    }

    void Spread()
    {
        int inRing = Mathf.RoundToInt(style.Sparks * style.RingShare);
        float lean = Random.Range(-.6f, .6f);
        float turn = Random.value * 2f * Mathf.PI;
        for (int i = 0; i < directions.Length; i++)
        {
            directions[i] = i < inRing ? OnRing((float)i / inRing, lean) : OnBall(i - inRing, directions.Length - inRing, turn) * (inRing > 0 || IsInCore(i) ? InnerBall : 1f);
            lives[i] = Random.Range(.75f, 1f);
        }
    }

    // Taken from all over the ball, as sparks beside each other have numbers far apart.
    bool IsInCore(int index) => Mathf.Repeat(index * style.CoreShare, 1f) < style.CoreShare;

    static Vector2 OnRing(float share, float lean)
    {
        float angle = share * 2f * Mathf.PI;
        float x = Mathf.Cos(angle), y = Mathf.Sin(angle) * RingTilt;
        return new Vector2(x * Mathf.Cos(lean) - y * Mathf.Sin(lean), x * Mathf.Sin(lean) + y * Mathf.Cos(lean));
    }

    // Even over a ball and seen from the side, so that the middle is filled as well.
    static Vector2 OnBall(int index, int count, float turn)
    {
        float depth = 1f - 2f * (index + .5f) / count;
        float angle = index * GoldenAngle + turn;
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (Mathf.Sqrt(1f - depth * depth) * Random.Range(.88f, 1.06f));
    }

    internal void Advance(float seconds) => age += seconds;

    internal void Draw(EffectMesh mesh)
    {
        if (IsOver)
            return;
        DrawGlow(mesh);
        Measure();
        for (int i = 0; i < directions.Length; i++)
            DrawSpark(mesh, i);
        if (age < FlashSeconds)
            mesh.Glow(centre, size * FlashReach, Faded(Color.white, 1f - age / FlashSeconds));
    }

    void Measure()
    {
        for (int step = 0; step < steps.Length; step++)
        {
            float time = age - (float)step / steps.Length * style.TrailSeconds;
            float flown = 1f - Mathf.Exp(-style.Drag * time);
            steps[step] = time > 0f ? (flown * size, style.Fall * (time - flown / style.Drag) * size) : default;
        }
    }

    void DrawSpark(EffectMesh mesh, int index)
    {
        float life = age / (style.Seconds * lives[index]);
        if (life >= 1f || IsOut(index, life))
            return;
        var colour = ColourAt(life, IsInCore(index));
        float strength = 1f - Mathf.InverseLerp(FadesFrom, 1f, life);
        for (int step = style.TrailSteps; step >= 0; step--)
        {
            if (steps[step].Flown <= 0f)
                continue;
            float back = (float)step / steps.Length;
            float thin = step == 0 ? 1f : .75f - .35f * back;
            Blocks.Square(mesh, PlaceOf(directions[index], steps[step]), up, style.SparkSize * thin, Faded(colour, strength * (1f - back) * (step == 0 ? 1f : .8f)));
        }
    }

    bool IsOut(int index, float life) =>
        life > style.FlickersFrom && Mathf.Repeat(Mathf.Sin(index * 12.99f + Mathf.Floor(age * FlickersPerSecond) * 78.23f) * 43758.55f, 1f) < .5f;

    Color ColourAt(float life, bool inCore) => inCore ? style.Last : life < WhiteHotShare
        ? Color.Lerp(Color.white, style.First, life / WhiteHotShare)
        : Color.Lerp(style.First, style.Last, Mathf.InverseLerp(.35f, .65f, life));

    Vector2 PlaceOf(Vector2 direction, (float Flown, float Sunk) step) =>
        centre + right * (direction.x * step.Flown) + up * (direction.y * step.Flown - step.Sunk);

    // It lights up the sky and the roofs for a moment.
    void DrawGlow(EffectMesh mesh)
    {
        float left = 1f - age / GlowSeconds;
        if (left <= 0f)
            return;
        mesh.Glow(centre, size * WideGlow, Faded(style.First, GlowStrength * left));
        mesh.Glow(centre, size * NearGlow, Faded(style.First, GlowStrength * left * left));
    }

    static Color Faded(Color colour, float strength)
    {
        colour.a = strength;
        return colour;
    }
}
