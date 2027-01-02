using UnityEngine;

internal sealed class AirborneSound
{
    float strength;
    float pan;
    float pitch = 1;
    float lastHeard = float.NegativeInfinity;

    internal void TrackPlanes(Camera camera, Flights flights)
    {
        const float climbDistance = 4f;
        if (flights == null)
            return;
        var routes = flights.Routes;
        for (int i = 0; i < routes.Count; i++)
        {
            var route = routes[i];
            if (route.Underway is not { } position)
                continue;
            float nearby = LocalAmbience.Proximity(camera, position, out float stereo);
            float distance = route.Course.Fold(route.Vehicle.Arc);
            Track(nearby, stereo, Mathf.Min(distance, route.Course.Length - distance) / climbDistance);
        }
    }

    // A volley shares one engine voice. Follow the most audible moving object each frame.
    internal void Track(float proximity, float stereo, float speed)
    {
        if (proximity <= strength)
            return;
        strength = proximity;
        pan = stereo;
        pitch = Mathf.Lerp(.85f, 1.18f, speed);
    }

    internal void Mix(PlanetSound loop, float gain, PlanetSound flyby = null)
    {
        if (strength >= .38f)
        {
            if (Time.time - lastHeard > 1)
                flyby?.Play(2 * gain * Mathf.Sqrt(strength), pan, 1.5f);
            lastHeard = Time.time;
        }
        loop.Fade(gain * strength, .95f, pan, pitch);
        strength = 0;
    }
}
