using System.Linq;
using System.Text;
using PocketPlanet.Planet;
using UnityEditor;
using UnityEngine;

// Survey counts mountains per climate on many planets. Build and Look try the resort on them in Play Mode.
public static class MountainCheck
{
    public static string Survey()
    {
        var settings = Object.Instantiate(AssetDatabase.LoadAssetAtPath<PlanetSettings>("Assets/Planet/DefaultPlanetSettings.asset"));
        var log = new StringBuilder();
        for (int seed = 0; seed < 30; seed++)
        {
            settings.Seed = seed;
            var planet = PlanetGenerator.Generate(settings);
            var profile = planet.Surface.Profile;
            var snow = profile.Segments.Where(s => planet.Biomes[s.Biome].HasTag("Cold")).Select(s => s.Range.Length.ToString("0.0"));
            var snowy = planet.Surface.Mountains.Count(m => m.IsSnowy);
            log.AppendLine($"{seed}: snow [{string.Join(" ", snow)}] mountains {planet.Surface.Mountains.Count}, snowy {snowy}{(planet.Surface.Mountains.All(m => profile.IsAll(m.Range, s => planet.Biomes[s.Biome].HasTag(m.IsSnowy ? "Cold" : "Fertile"))) ? "" : " WRONG LAND")}");
        }
        Object.DestroyImmediate(settings);
        return log.ToString();
    }

    // Play Mode: builds a resort on a mountain in the snow and on one outside it. Pictures land in Temp/mountain-*.png.
    public static string Build()
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        var log = new StringBuilder();
        var planet = PlanetHost.Active.Planet;
        var prefab = Resources.Load<GameObject>("Buildings/Landmarks/Resort");
        foreach (var mountain in planet.Surface.Mountains)
        {
            var placement = planet.Placement.Check(PlanetFootprint.For(prefab), mountain.Range.Center, mountain.Row);
            log.AppendLine($"{mountain.Id} {mountain.Row} snowy {mountain.IsSnowy} at {mountain.Range.Center:0.0}: {placement.Reason}, " +
                $"shadow {prefab.GetComponent<Buildings.IPlacementPreview>().PictureAt(placement).name}");
            Object.Instantiate(prefab, planet.Frame.ToWorld(new PlanetCoord(mountain.Range.Center, 0f)), Quaternion.identity).name = "Check " + mountain.Id;
        }
        return log.ToString();
    }

    public static async System.Threading.Tasks.Task<string> Look()
    {
        var log = new StringBuilder();
        var planet = PlanetHost.Active.Planet;
        var camera = Object.FindAnyObjectByType<CameraController>();
        foreach (var mountain in planet.Surface.Mountains)
        {
            var resort = GameObject.Find("Check " + mountain.Id);
            log.AppendLine($"{mountain.Id}: {resort.GetComponentInChildren<SpriteRenderer>().sprite.name}, grounds " +
                string.Join(" ", resort.GetComponentsInChildren<Buildings.ResortGrounds>().Where(g => g.transform.childCount > 0).Select(g => g.GetType().Name)));
            BuildRowSelection.Active.Select(mountain.Row);
            typeof(CameraController).GetMethod("SetZoomLevel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Invoke(camera, new object[] { .75f });
            camera.FocusOn((Vector2)planet.Frame.ToWorld(new PlanetCoord(mountain.Range.Center, 0f)));
            await System.Threading.Tasks.Task.Delay(1800);
            ScreenCapture.CaptureScreenshot($"Temp/mountain-{(mountain.IsSnowy ? "snow" : "green")}-{mountain.Id.Split(' ')[1]}.png");
            await System.Threading.Tasks.Task.Delay(400);
        }
        return log.ToString();
    }
}
