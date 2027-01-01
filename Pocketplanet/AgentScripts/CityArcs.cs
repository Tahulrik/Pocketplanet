using System.Linq;
using PocketPlanet.Planet;
using UnityEngine;

// Lists where the buildings and the mountains of the open scene stand along the rim. Changes nothing.
public static class CityArcs
{
    public static string Run()
    {
        var planet = PlanetHost.Active.Planet;
        var buildings = Object.FindObjectsByType<Buildings.Building>().OrderBy(b => planet.Frame.ToCoord(b.transform.position).Arc)
            .Select(b => $"{b.name} {planet.Frame.ToCoord(b.transform.position).Arc:0.0} w{PlanetFootprint.For(b.gameObject).Width:0.0} parent {(b.transform.parent ? b.transform.parent.name : "-")}");
        var land = planet.Surface.Profile.Segments.Select(s => $"{planet.Biomes[s.Biome].Id} {s.Range}");
        var mountains = planet.Surface.Mountains.Select(m => $"{m.Id} snowy {m.IsSnowy} {m.Row} {m.Range}");
        return $"playing {Application.isPlaying}\n" + string.Join("\n", buildings.Concat(mountains).Concat(land));
    }
}
