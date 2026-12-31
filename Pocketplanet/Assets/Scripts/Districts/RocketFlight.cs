using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class RocketFlight : IMeteorTarget
{
    internal const float ClimbSeconds = 4f;
    const float ShellSeconds = .8f;
    const float OrbitScale = 5f;

    readonly PlanetFrame frame;
    readonly RocketModel rocket;
    readonly RocketCourse course;
    readonly PlanetCoord launch;
    readonly float launchScale;
    float flight;
    float shell = 1;

    public Vector2 Position { get; private set; }
    internal bool Arrived => flight >= 1;
    internal IRocketLoad Load { get; }
    internal PlanetCoord Coord => course.At(launch, flight);

    internal RocketFlight(PlanetFrame frame, RocketModel rocket, RocketCourse course, IRocketLoad load)
    {
        this.frame = frame;
        this.rocket = rocket;
        this.course = course;
        Load = load;
        rocket.LiftOff();
        launchScale = rocket.Root.localScale.x;
        Position = rocket.Root.TransformPoint(Vector3.up * rocket.Height / 2);
        launch = frame.ToCoord(Position);
        AudioManager.Active?.At(Cue.Launch, Position, .49f);
    }

    internal void Climb(float delta)
    {
        flight = Mathf.Min(1, flight + delta / course.Seconds);
        Vector2 before = Position;
        Position = frame.ToWorld(Coord);
        var step = Position - before;
        if (step.sqrMagnitude > 1e-8f)
            rocket.Root.rotation = Quaternion.LookRotation(Vector3.forward, step);
        rocket.Brighten(flight);
        rocket.Burn(Mathf.Clamp01(flight * 10));
        Resize(Mathf.SmoothStep(launchScale, OrbitScale, flight));
        AudioManager.Active?.Fly(Position, flight, rocket: true);
    }

    // Returns false once the empty rocket is gone.
    internal bool FadeShell(float delta)
    {
        shell -= delta / ShellSeconds;
        if (shell <= 0)
        {
            Remove();
            return false;
        }
        rocket.Burn(0);
        Resize(OrbitScale * shell);
        return true;
    }

    void Resize(float scale)
    {
        rocket.Root.localScale = Vector3.one * scale;
        rocket.Root.position = Position - (Vector2)rocket.Root.up * (rocket.Height * scale / 2);
    }

    public void Remove() => rocket.Remove();
}
