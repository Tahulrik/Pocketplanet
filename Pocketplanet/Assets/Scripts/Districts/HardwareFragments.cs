using PocketPlanet.Planet;
using UnityEngine;

internal sealed class HardwareFragments
{
    const float BurnUpSeconds = 1.3f;
    const float Radius = .2f;
    readonly OrbitalEffects effects = new("Hardware fragments");
    readonly PlanetFrame frame;
    readonly PlanetCoord origin;
    readonly SpaceStation source;
    CrashDive chunk;
    float age;

    internal HardwareFragments(PlanetFrame frame, Vector2 point, float? glide, SpaceStation source)
    {
        this.frame = frame;
        this.source = source;
        origin = frame.ToCoord(point);
        if (glide.HasValue)
            chunk = new CrashDive(frame, point, glide.Value);
    }

    internal bool Falling => chunk != null;

    internal bool Advance(float seconds, OrbitFleet fleet)
    {
        age += seconds;
        if (Falling)
            Fall(seconds, fleet);
        return Falling || age < BurnUpSeconds;
    }

    internal void Draw()
    {
        if (age < BurnUpSeconds)
            effects.Scatter(frame.ToWorld(origin), frame.Outward(origin.Arc), age / BurnUpSeconds);
        if (Falling)
            effects.Debris(chunk.Place, -chunk.Heading, age);
        effects.Present();
    }

    void Fall(float seconds, OrbitFleet fleet)
    {
        var before = chunk.Place;
        chunk.Tick(seconds);
        var point = chunk.Place;
        var path = new MeteorPath(before, point, Radius);
        if (fleet.Lasers.BurnDebris(point) || fleet.HitByFragment(path, source))
            MonsterWatch.Explode(point);
        else if (chunk.HasLanded)
            CrashSite.Debris(point);
        else
            return;
        chunk = null;
    }

    internal void Dispose() => effects.Dispose();
}
