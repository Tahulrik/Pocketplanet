using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class OrbitWreckage
{
    readonly PlanetFrame frame;
    readonly OrbitFleet fleet;
    readonly List<SpaceplaneCrash> planes = new();
    readonly List<HardwareFragments> fragments = new();

    internal OrbitWreckage(PlanetFrame frame, OrbitFleet fleet)
    {
        this.frame = frame;
        this.fleet = fleet;
    }

    internal string Warning => planes.Count > 0 ? "Spaceplane falling"
        : fragments.Exists(group => group.Falling) ? "Falling debris" : null;

    internal SpaceplaneCrash BringDown(SpaceplaneModel plane, List<SpaceTrip> passengers, float glide)
    {
        var crash = new SpaceplaneCrash(frame, plane, passengers, glide);
        planes.Add(crash);
        Scatter(plane.Centre);
        return crash;
    }

    internal void Scatter(Vector2 point, float? glide = null, SpaceStation source = null) =>
        fragments.Add(new HardwareFragments(frame, point, glide, source));

    internal void Tick(float seconds)
    {
        if (seconds <= 0 || Saving.CitySaver.IsLoading)
            return;
        while (seconds > 0 && (planes.Count > 0 || fragments.Count > 0))
        {
            float step = Mathf.Min(.1f, seconds);
            Advance(step, seconds <= step);
            seconds -= step;
        }
    }

    void Advance(float seconds, bool draw)
    {
        for (int i = planes.Count - 1; i >= 0; i--)
        {
            planes[i].Fall(seconds);
            if (planes[i].Landed)
                planes.RemoveAt(i);
        }
        for (int i = fragments.Count - 1; i >= 0; i--)
        {
            var group = fragments[i];
            if (group.Advance(seconds, fleet))
            {
                if (draw)
                    group.Draw();
                continue;
            }
            group.Dispose();
            fragments.RemoveAt(i);
        }
    }

    internal void Dispose()
    {
        foreach (var plane in planes)
            plane.Dispose();
        foreach (var group in fragments)
            group.Dispose();
        planes.Clear();
        fragments.Clear();
    }
}
