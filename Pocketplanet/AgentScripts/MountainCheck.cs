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
            var desert = planet.Surface.Mountains.Count(m => m.Climate == MountainKind.Desert);
            bool valid = planet.Surface.Mountains.All(m => profile.IsAll(m.Range, s =>
                planet.Biomes[s.Biome].HasTag(m.IsSnowy ? "Cold" : m.Climate == MountainKind.Desert ? "Arid" : "Fertile")));
            log.AppendLine($"{seed}: snow [{string.Join(" ", snow)}] mountains {planet.Surface.Mountains.Count}, snowy {snowy}, desert {desert}{(valid ? "" : " WRONG LAND")}");
        }
        Object.DestroyImmediate(settings);
        return log.ToString();
    }

    // Runs the mountain tests' planets and names what stands too close. The city is a stand-in of three units.
    public static string Distances()
    {
        var log = new StringBuilder();
        foreach (var cityStart in new[] { 0f, 7f, 23.9f, 47.5f })
            for (int seed = 1; seed <= 20; seed++)
            {
                var settings = ScriptableObject.CreateInstance<PlanetSettings>();
                settings.Seed = seed;
                settings.BiomeTable = AssetDatabase.LoadAssetAtPath<PlanetSettings>("Assets/Planet/DefaultPlanetSettings.asset").BiomeTable;
                settings.MountainsPerLandUnit = 0.15f;
                var city = new ArcRange(cityStart, 3f, settings.Circumference);
                var near = new ArcRange(cityStart - settings.MountainToCity + .01f, 3f + 2f * settings.MountainToCity - .02f, settings.Circumference);
                var free = PlanetGenerator.Generate(settings);
                var planet = PlanetGenerator.Generate(settings, city: new[] { city });
                var margin = settings.MountainToCoast - planet.Surface.Profile.Spacing;
                if (cityStart == 0f)
                    log.Append($"{seed}:{free.Surface.Mountains.Count} ");
                foreach (var mountain in planet.Surface.Mountains.Concat(free.Surface.Mountains))
                    if (!planet.Surface.Profile.IsAll(ArcRange.Centered(mountain.Range.Center, mountain.Range.Length + 2f * margin, settings.Circumference), s => s.Terrain == TerrainKind.Land))
                        log.AppendLine($"seed {seed} {mountain.Id} COAST");
                foreach (var mountain in planet.Surface.Mountains)
                    if (mountain.Range.Overlaps(near))
                        log.AppendLine($"seed {seed} {mountain.Id} CITY");
                Object.DestroyImmediate(settings);
            }
        return log.Append("done").ToString();
    }

    // Play Mode: builds a resort on a mountain in the snow and on one outside it. Pictures land in Temp/mountain-*.png.
    public static string Build()
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        // These resorts must not end up in the player's saved city.
        System.Type.GetType("Saving.CitySaver, Assembly-CSharp", true).GetMethod("Stop").Invoke(null, new object[] { "mountain check" });
        var log = new StringBuilder();
        var planet = PlanetHost.Active.Planet;
        var prefab = Resources.Load<GameObject>("Buildings/Landmarks/Resort");
        foreach (var mountain in planet.Surface.Mountains)
        {
            var placement = planet.Placement.Check(PlanetFootprint.For(prefab), mountain.Range.Center, mountain.Row);
            log.AppendLine($"{mountain.Id} {mountain.Row} {mountain.Climate} at {mountain.Range.Center:0.0}: {placement.Reason}, " +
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
            ScreenCapture.CaptureScreenshot($"Temp/mountain-{mountain.Climate}-{mountain.Id.Split(' ')[1]}.png");
            await System.Threading.Tasks.Task.Delay(400);
        }
        return log.ToString();
    }
}
