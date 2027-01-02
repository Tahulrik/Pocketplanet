using PocketPlanet.Planet;
using UnityEngine;

internal abstract class RocketCourse
{
    internal abstract float Seconds { get; }
    internal abstract PlanetCoord At(PlanetCoord launch, float flight);
}

// Climbs until it moves along with the satellites.
internal sealed class SatelliteCourse : RocketCourse
{
    readonly PlanetFrame frame;
    readonly float altitude;

    internal SatelliteCourse(PlanetFrame frame, float altitude)
    {
        this.frame = frame;
        this.altitude = altitude;
    }

    internal override float Seconds => RocketFlight.ClimbSeconds;

    internal override PlanetCoord At(PlanetCoord launch, float flight) => new(
        ArcRange.Wrap(launch.Arc + Satellite.Speed * Seconds * flight * flight / 2, frame.Circumference),
        Mathf.SmoothStep(launch.Height, altitude, flight));
}

// Straight up to a dock overhead. The farther away the dock is, the sooner it levels off to follow the planet.
internal sealed class DockCourse : RocketCourse
{
    const float LongestSeconds = 8f;
    const float EarliestLevelOff = .7f;
    const float TurnAt = .15f;

    readonly PlanetFrame frame;
    readonly PlanetCoord dock;
    readonly float levelOff;

    internal DockCourse(PlanetFrame frame, PlanetCoord dock, float launchArc)
    {
        this.frame = frame;
        this.dock = dock;
        float share = ArcRange.Distance(launchArc, dock.Arc, frame.Circumference) / (frame.Circumference / 2);
        Seconds = Mathf.Lerp(RocketFlight.ClimbSeconds, LongestSeconds, share);
        levelOff = Mathf.Lerp(1, EarliestLevelOff, share);
    }

    internal override float Seconds { get; }

    internal override PlanetCoord At(PlanetCoord launch, float flight)
    {
        float travelled = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(TurnAt, 1, flight));
        return new PlanetCoord(
            ArcRange.Wrap(launch.Arc + ArcRange.SignedDelta(launch.Arc, dock.Arc, frame.Circumference) * travelled, frame.Circumference),
            Mathf.SmoothStep(launch.Height, dock.Height, flight / levelOff));
    }
}
