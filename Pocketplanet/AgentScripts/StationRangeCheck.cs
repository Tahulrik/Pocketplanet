using System.Collections;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using PocketPlanet.Planet;
using UnityEngine;

// Builds a hospital in the running game, opens its upgrade question and saves pictures of each step to Temp/.
public static class StationRangeCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

    public static async Task<string> Run()
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        string placing = await Placing();
        string question = await Question();
        await Shoot("question");
        string confirmed = await Confirm();
        await Shoot("upgraded");
        return string.Join(" | ", placing, question, confirmed);
    }

    // The preview reads the landing place from the spawner, so a held card is faked with a finger at rest.
    static async Task<string> Placing()
    {
        var frame = PlanetHost.Active.Planet.Frame;
        float arc = FreeSpot(frame, new LandMap(PlanetHost.Active.Planet.Surface.Profile));
        var place = new GameObject("Check focus").transform;
        place.position = frame.ToWorld(new PlanetCoord(arc, 0));
        GameHandler.Instance.CameraController.FocusOn(place);
        await Awaitable.WaitForSecondsAsync(2f);
        var prefab = Resources.LoadAll<GameObject>("Buildings").First(item => item.name == "Special_Building_Hospital_White");
        var card = Object.FindObjectsByType<DragObjectToWorld>(FindObjectsInactive.Include).First(item =>
            item.GetType().GetField("prefab", Any).GetValue(item) as GameObject == prefab);
        var spawner = Object.Instantiate((ObjectSpawner)card.GetType().GetField("spawner", Any).GetValue(card));
        spawner.currentType = EventCategory.Building;
        spawner.SpawnFinger = new Lean.Touch.LeanFinger { ScreenPosition = Camera.main.WorldToScreenPoint(place.position) };
        spawner.prefab = prefab;
        spawner.gameObject.AddComponent<PlacementShadow>();
        RangePreview.Attach(spawner, prefab);
        await Awaitable.WaitForSecondsAsync(.5f);
        await Shoot("placing");
        var band = Object.FindAnyObjectByType<RangeBand>();
        string result = $"placing {(band != null ? band.Current.ToString() : "no band")}";
        Object.Destroy(spawner.gameObject);
        await Awaitable.NextFrameAsync();
        await Awaitable.NextFrameAsync();
        return $"{result}, bands left {Object.FindObjectsByType<RangeBand>().Length}";
    }

    static async Task Shoot(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes($"Temp/station-range-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }

    static async Task<string> Question()
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        var frame = PlanetHost.Active.Planet.Frame;
        var land = new LandMap(PlanetHost.Active.Planet.Surface.Profile);
        float arc = FreeSpot(frame, land);
        var prefab = Resources.LoadAll<GameObject>("Buildings").First(item => item.name == "Special_Building_Hospital_White");
        var hospital = Object.Instantiate(prefab, frame.ToWorld(new PlanetCoord(arc, 0)), Quaternion.identity).GetComponent<EmergencyStation>();
        GameHandler.Instance.gamePoints = 50;
        await Awaitable.WaitForSecondsAsync(.5f);
        GameHandler.Instance.CameraController.FocusOn(hospital.transform);
        await Awaitable.WaitForSecondsAsync(2f);
        var selector = Object.FindAnyObjectByType<WorldTapSelector>();
        selector.Selection.Select(hospital.gameObject);
        await Awaitable.WaitForSecondsAsync(1f);
        await Shoot("menu");
        Press("primary", "Upgrade");
        await Awaitable.WaitForSecondsAsync(.5f);
        var band = Object.FindAnyObjectByType<RangeBand>();
        return $"arc {arc:0.0}, on foot {band.Current} grown {band.Grown}";
    }

    static async Task<string> Confirm()
    {
        Press("secondary", "Confirm");
        await Awaitable.WaitForSecondsAsync(1f);
        var hospital = Object.FindObjectsByType<Building_PublicService_Hospital>().Last();
        return $"upgraded {hospital.GetType().GetProperty("IsUpgraded", Any).GetValue(hospital)}, bands {Object.FindObjectsByType<RangeBand>().Length}, points {GameHandler.Instance.gamePoints}";
    }

    static float FreeSpot(PlanetFrame frame, LandMap land)
    {
        var footprint = PlanetFootprint.For(Resources.LoadAll<GameObject>("Buildings").First(item => item.name == "Special_Building_Hospital_White"));
        var row = BuildRowSelection.ActiveRow ?? SurfaceRow.Front;
        for (float inland = 9f; inland > 2f; inland -= 1f)
            for (float arc = 0; arc < frame.Circumference; arc += .2f)
                if (!land.IsSea(arc) && land.Within(arc, 5f).Length > inland
                    && PlanetHost.Active.Planet.Placement.Check(footprint, arc, row).IsValid)
                    return arc;
        return 12f;
    }

    static void Press(string ring, string label)
    {
        var view = Object.FindAnyObjectByType<ArcMenuView>();
        var arch = view.GetType().GetField("arch", Any).GetValue(view);
        var button = ((IEnumerable)arch.GetType().GetField(ring, Any).GetValue(arch)).Cast<object>().First(item =>
            ((ContextAction)item.GetType().GetProperty("Action").GetValue(item)).Label == label);
        arch.GetType().GetMethod("Press", Any).Invoke(arch, new[] { button });
    }
}
