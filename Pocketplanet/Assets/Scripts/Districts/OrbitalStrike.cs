using PocketPlanet.Planet;
using UnityEngine;

internal sealed class OrbitalStrike
{
    internal const float Approach = 4f;
    const float Warning = 1.5f;
    const float DebrisRadius = .24f;
    const float BurstSeconds = .7f;

    readonly PlanetFrame frame;
    readonly OrbitFleet fleet;
    readonly OrbitalEvent kind;
    readonly bool aimAtSatellite;
    PlanetCoord target;
    readonly OrbitalEffects effects = new();
    float age;
    float burst;
    Vector2 impact;

    internal string Result { get; private set; }
    internal bool Finished => burst >= BurstSeconds;

    internal OrbitalStrike(PlanetFrame frame, OrbitFleet fleet, OrbitalEvent kind, PlanetCoord target, bool aimAtSatellite)
    {
        this.frame = frame;
        this.fleet = fleet;
        this.kind = kind;
        this.target = target;
        this.aimAtSatellite = aimAtSatellite;
    }

    internal void DriftWithSatellite(float seconds)
    {
        if (aimAtSatellite)
            target = new PlanetCoord(ArcRange.Wrap(target.Arc + Satellite.Speed * seconds, frame.Circumference), target.Height);
    }

    internal void Advance(float seconds)
    {
        if (Result != null)
        {
            burst += seconds;
            effects.Burst(impact, Mathf.Clamp01(burst / BurstSeconds));
            return;
        }

        float previous = age;
        age = Mathf.Min(Approach, age + seconds);
        var point = frame.ToWorld(target);
        var up = frame.Outward(target.Arc);
        effects.Warning(point, up, age);
        if (kind == OrbitalEvent.SolarFlare)
        {
            effects.Flare(point, up, age / Approach);
            if (age >= Approach)
                Resolve(point, fleet.HitByFlare(point));
        }
        else if (age >= Warning)
            Sweep(previous);
        effects.Present();
    }

    void Sweep(float previous)
    {
        var point = DebrisAt(age);
        var before = DebrisAt(previous);
        var path = new MeteorPath(before, point, DebrisRadius);
        if (fleet.Lasers.BurnDebris(point))
            Explode(point, "Debris cleared");
        else if (fleet.HitByDebris(path))
            Resolve(point, true);
        else if (age >= Approach)
            Resolve(point, false);
        else
            effects.Debris(point, (point == before ? Vector2.Perpendicular(point - frame.Center) : before - point).normalized, age);
    }

    Vector2 DebrisAt(float time)
    {
        float progress = Mathf.InverseLerp(Warning, Approach, time);
        float arc = target.Arc + 5.5f * (1 - progress);
        float height = Mathf.SmoothStep(5.5f, target.Height, progress);
        return frame.ToWorld(new PlanetCoord(arc, height));
    }

    void Resolve(Vector2 point, bool hit)
    {
        if (hit)
            Explode(point, $"{fleet.LastLoss} lost");
        else
        {
            Result = kind == OrbitalEvent.SolarFlare ? "Flare passed" : "Debris passed";
            burst = BurstSeconds;
        }
    }

    void Explode(Vector2 point, string message)
    {
        Result = message;
        impact = point;
        AudioManager.Active?.At(Cue.Impact, point, .42f);
    }

    internal void Dispose() => effects.Dispose();
}
