using PocketPlanet.Planet;
using UnityEngine;

/// <summary>A flock that crosses the way of a plane. Some of them hit an engine, the rest fly on.</summary>
internal sealed class BirdStrike : MonoBehaviour
{
    /// <summary>A plane that lands sooner than this is left alone.</summary>
    internal const float ShortestFlight = .8f;
    const float MeetingPoint = .6f;
    const float LongestApproach = 2.5f;
    const float FlyOnSeconds = 2.5f;
    const float Speed = 1.3f;
    const float Near = 1f;
    const int Order = 7;
    const int Birds = 7;
    const int Hits = 3;
    const int Feathers = 14;
    const float FlapsPerSecond = 3.5f;
    static readonly Color Body = new(.16f, .17f, .27f);
    static readonly Color Wing = new(.34f, .37f, .5f);
    static readonly Color Beak = new(.96f, .65f, .2f);
    static readonly Color Feather = new(.93f, .94f, .98f);

    readonly Vector2[] feathers = new Vector2[Feathers];
    Airliner plane;
    PlanetFrame frame;
    EffectMesh mesh;
    Vector2 meeting;
    Vector2 heading;
    float untilMeeting;
    bool hasHit;

    /// <summary>Null when the plane lands too soon for that.</summary>
    internal static BirdStrike Send(Airliner plane, PlanetFrame frame)
    {
        if (plane.SecondsLeft < ShortestFlight)
            return null;
        float approach = Mathf.Min(LongestApproach, plane.SecondsLeft * MeetingPoint);
        var flock = new GameObject("Bird flock").AddComponent<BirdStrike>();
        flock.plane = plane;
        flock.frame = frame;
        flock.mesh = EffectMesh.Create(flock.transform, "Birds", Order);
        flock.untilMeeting = approach;
        flock.meeting = plane.PlaceIn(approach);
        flock.heading = (plane.PlaceIn(approach - .1f) - flock.meeting).normalized;
        for (int i = 0; i < Feathers; i++)
            flock.feathers[i] = Random.insideUnitCircle;
        return flock;
    }

    void Update()
    {
        untilMeeting -= Time.deltaTime;
        if (untilMeeting <= 0f && !hasHit)
            Meet();
        if (untilMeeting < -FlyOnSeconds)
        {
            Destroy(gameObject);
            return;
        }
        CityAudio.Current?.At(CityCue.Gull, Middle, .2f, 2f);
        mesh.GetComponent<Renderer>().enabled = !PlanetDistricts.IsUnderground;
        for (int i = plane != null && hasHit ? Hits : 0; i < Birds; i++)
            DrawBird(i);
        if (hasHit)
            DrawFeathers();
        mesh.Present();
    }

    Vector2 Middle => meeting - heading * (untilMeeting * Speed);

    void Meet()
    {
        hasHit = true;
        if (plane != null && plane.InTheAir is { } place && Vector2.Distance(place, meeting) < Near)
            plane.Strike();
        else
            plane = null;
    }

    // In a V, with the first ones in front.
    void DrawBird(int index)
    {
        int row = (index + 1) / 2;
        float side = index % 2 == 0 ? 1f : -1f;
        var up = (Middle - frame.Center).normalized;
        var place = Middle - heading * (row * .2f) + up * (side * row * .13f);
        float fade = Mathf.Clamp01((FlyOnSeconds + untilMeeting) * 2f);
        float flap = Mathf.Sin((Time.time * FlapsPerSecond + index * .37f) * 2f * Mathf.PI);
        Blocks.Box(mesh, place, up, .14f, .05f, Faded(Body, fade));
        Blocks.Box(mesh, place + heading * .08f, up, .05f, .05f, Faded(Body, fade));
        Blocks.Box(mesh, place + heading * .115f, up, .03f, .02f, Faded(Beak, fade));
        Blocks.Box(mesh, place + up * (flap * .05f), up, .07f, .03f + Mathf.Abs(flap) * .07f, Faded(Wing, fade));
    }

    void DrawFeathers()
    {
        if (plane == null)
            return;
        float age = -untilMeeting / FlyOnSeconds;
        var up = (meeting - frame.Center).normalized;
        foreach (var feather in feathers)
            Blocks.Box(mesh, meeting + feather * (.15f + .6f * Mathf.Sqrt(age)) - up * (age * .5f), up, .06f, .03f, Faded(Feather, 1f - age));
    }

    static Color Faded(Color color, float strength)
    {
        color.a = strength;
        return color;
    }
}
