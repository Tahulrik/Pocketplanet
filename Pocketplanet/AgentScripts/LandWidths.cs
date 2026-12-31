using System.Collections.Generic;
using System.Linq;
using PocketPlanet.Planet;
using UnityEngine;

public static class LandWidths
{
    public static string Run()
    {
        var host = PlanetHost.Active != null ? PlanetHost.Active : Object.FindAnyObjectByType<PlanetHost>();
        var profile = host.Planet.Surface.Profile;
        var land = new LandMap(profile);
        var widths = new SortedDictionary<int, float>();
        for (float arc = 0; arc < profile.Circumference; arc += .1f)
            if (!land.IsSea(arc))
                widths[land.LandAt(arc)] = widths.GetValueOrDefault(land.LandAt(arc)) + .1f;
        return $"around {profile.Circumference:0.0}; land widths {string.Join(", ", widths.Values.Select(width => width.ToString("0.0")))}";
    }
}
