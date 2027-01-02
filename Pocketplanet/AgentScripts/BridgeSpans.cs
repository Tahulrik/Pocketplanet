using System.Collections.Generic;
using System.Linq;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>How wide the seas are, on the planet of the game and on many others.</summary>
public static class BridgeSpans
{
    public static string Run()
    {
        var host = PlanetHost.Active != null ? PlanetHost.Active : Object.FindAnyObjectByType<PlanetHost>();
        var settings = Object.Instantiate(host.Planet.Settings);
        var field = typeof(PlanetSettings).GetFields(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)
            .First(one => one.Name.ToLowerInvariant().Contains("seed"));
        var widths = new List<float>();
        for (int seed = 0; seed < 300; seed++)
        {
            field.SetValue(settings, seed);
            widths.AddRange(Seas(PlanetGenerator.Generate(settings).Surface.Profile));
        }
        Object.DestroyImmediate(settings);
        widths.Sort();
        var shares = new[] { 0f, .1f, .25f, .33f, .5f, .67f, .75f, .9f, .999f };
        return $"this planet {string.Join(", ", Seas(host.Planet.Surface.Profile).Select(w => w.ToString("0.00")))}; {widths.Count} seas on 300 planets: "
            + string.Join(", ", shares.Select(s => $"{s:0%}={widths[(int)(s * widths.Count)]:0.00}"));
    }

    static IEnumerable<float> Seas(SurfaceProfile profile)
    {
        var land = new LandMap(profile);
        int count = profile.SampleCount, first = Enumerable.Range(0, count).First(i => !land.IsSea((i + .5f) * profile.Spacing)), run = 0;
        for (int step = 1; step <= count; step++)
        {
            if (land.IsSea((((first + step) % count) + .5f) * profile.Spacing)) { run++; continue; }
            if (run > 0) yield return run * profile.Spacing;
            run = 0;
        }
    }
}
