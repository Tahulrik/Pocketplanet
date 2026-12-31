using System;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>Planes that fly over the surface between airports. In the air, meteors and Blockzilla can hit them.</summary>
internal sealed class Flights : PairService
{
    const float PlaneRadius = .2f;
    const float LookoutSeconds = 1f;
    BlockZillaBehaviour monster;
    float nextLookout;

    internal Flights(IPlanet planet, Predicate<CitizenBehaviour> mayRide) : base(planet, mayRide) { }

    protected override TransitSettings Settings { get; } = new()
    {
        Speed = 9f, StopSeconds = 10f, StairSeconds = 1f, Trains = 1, Carriages = 1, WindowsPerCarriage = 5
    };

    protected override bool Serves(Terminal terminal) => terminal is Airport;

    protected override Course Chart(Terminal from, Terminal to) =>
        FlightPath.Between(Planet.Frame, Reach.ArcOf(from), Reach.ArcOf(to));

    internal override void Tick(float seconds)
    {
        base.Tick(seconds);
        if (Time.time >= nextLookout)
        {
            nextLookout = Time.time + LookoutSeconds;
            monster = Object.FindAnyObjectByType<BlockZillaBehaviour>();
        }
        if (monster == null || !monster.IsThreat)
            return;
        foreach (var route in Routes)
            if (route.Underway is { } place && IsGrabbed(place))
            {
                route.Wreck();
                Explode(place);
            }
    }

    /// <summary>Whether a falling meteor hits a plane, which then explodes.</summary>
    internal bool Intercept(Vector2 from, Vector2 to, float radius)
    {
        var meteor = new MeteorPath(from, to, radius);
        foreach (var route in Routes)
            if (route.Underway is { } place && meteor.Meets(place, PlaneRadius))
            {
                route.Wreck();
                return true;
            }
        return false;
    }

    static void Explode(Vector2 place)
    {
        AudioManager.Active?.At(Cue.Impact, place, .46f);
        var blast = Object.Instantiate(Resources.Load<ParticleSystem>("Particles/Destruction"), place, Quaternion.identity);
        blast.Play();
        Object.Destroy(blast.gameObject, blast.main.duration + blast.main.startLifetime.constantMax);
    }

    bool IsGrabbed(Vector2 place)
    {
        foreach (var body in monster.GetComponentsInChildren<Collider2D>())
            if (body.OverlapPoint(place))
                return true;
        return false;
    }
}
