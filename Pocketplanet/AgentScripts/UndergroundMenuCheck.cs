using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Opens the arc menu on a house, a bunker, a vault, a tunnel and a train in Play Mode and presses through its buttons.
// Pictures go to Temp/arc-*.png.
public static class UndergroundMenuCheck
{
    const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
    static readonly List<string> log = new();
    static string prefix;

    static CameraController Rig => GameHandler.Instance.CameraController;
    static PlanetFrame Frame => PlanetHost.Active.Planet.Frame;
    static WorldTapSelector Selector => Object.FindAnyObjectByType<WorldTapSelector>();
    static Transform Menu => Selector.transform.Find("ArcMenuCanvas/ArcMenu");
    static object City => typeof(GameHandler).Assembly.GetType("PlanetDistricts").GetProperty("Current", Hidden).GetValue(null);
    static object Of(object target, string name) => target.GetType().GetProperty(name, Hidden).GetValue(target);
    static object Tell(object target, string name, params object[] with) =>
        target.GetType().GetMethods(Hidden).First(m => m.Name == name && m.GetParameters().Length == with.Length).Invoke(target, with);

    public static Task<string> Run() => Play("");

    public static async Task<string> RunLandscape()
    {
        UnityEditor.PlayModeWindow.GetRenderingResolution(out uint width, out uint height);
        UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1600, 900, "Landscape check");
        await Task.Delay(500);
        try { return await Play("wide-"); }
        finally { UnityEditor.PlayModeWindow.SetCustomRenderingResolution(width, height, "Portrait"); }
    }

    static async Task<string> Play(string name)
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        prefix = name;
        log.Clear();
        try { await Steps(); }
        catch (Exception problem) { log.Add("STOPPED " + problem); }
        return string.Join("\n", log);
    }

    static async Task Steps()
    {
        GameHandler.Instance.AddGamePoints(60);
        var network = Of(City, "Network");
        bool Free(float a) => (bool)Tell(network, "Vacant", a);
        float arc = Enumerable.Range(0, 480).Select(i => i * .1f).First(a => Free(a) && Free(a + 1.4f) && Free(a + 2.8f));
        var home = Object.FindObjectsByType<Building>().First(b => WorldPicker.IsPickable(b.gameObject) && RowDepthStyle.IsInteractiveObject(b.gameObject));
        await Show("house", home.gameObject, home.transform.position);

        var bunker = (Component)Tell(network, "Build", arc);
        var other = Tell(network, "Build", arc + 1.4f);
        Tell(network, "Link", bunker, other);
        await Show("bunker", bunker.gameObject, At(arc, -.6f));
        await Press("Upgrade");
        await Picture("bunker-upgrade");
        await Press("Demolish");
        await Picture("bunker-demolish");
        await Press("Demolish");
        await Press("Info");
        await Picture("bunker-info");

        var vault = (Component)Tell(Of(City, "Vaults"), "Build", arc + 2.8f);
        await Show("vault", vault.gameObject, At(arc + 2.8f, -.6f));
        var tunnel = Object.FindObjectsByType<Transform>().First(one => one.name == "Tunnel");
        await Show("tunnel", tunnel.gameObject, At(arc + .7f, -.7f));

        var station = Resources.LoadAll<GameObject>("Buildings").First(prefab => prefab.name == "SubwayStation");
        var stops = (TransitNetwork)Of(Of(City, "Subway"), "Network");
        for (float at = 0; at < Frame.Circumference && stops.Stops.Count < 2; at += Frame.Circumference / 12)
        {
            Object.Instantiate(station, Frame.ToWorld(new PlanetCoord(at, 0)), Frame.UprightRotation(at));
            await Awaitable.WaitForSecondsAsync(.3f);
        }
        for (int i = 0; i < 20 && stops.Trains.Count == 0; i++)
            await Awaitable.WaitForSecondsAsync(.5f);
        var train = stops.Trains[0];
        Selector.Selection.Clear();
        Rig.FocusOn(At(train.Arc, -1.6f));
        await Awaitable.WaitForSecondsAsync(2f);
        var spot = At(train.Arc, train.Direction > 0 ? -1.45f : -1.95f);
        var found = (GameObject)Tell(Of(City, "Below"), "Pick", spot);
        Rig.Follow(found.transform);
        Selector.Selection.Select(found);
        await Awaitable.WaitForSecondsAsync(1.2f);
        await Report("train");
        await Press("Info");
        await Picture("train-info");
    }

    static Vector2 At(float arc, float height) => Frame.ToWorld(new PlanetCoord(arc, height));

    static async Task Show(string name, GameObject target, Vector2 focus)
    {
        Selector.Selection.Clear();
        Rig.FocusOn(focus);
        await Awaitable.WaitForSecondsAsync(2f);
        Selector.Selection.Select(target);
        await Awaitable.WaitForSecondsAsync(.7f);
        await Report(name);
    }

    static async Task Report(string name)
    {
        var buttons = Menu.GetComponentsInChildren<Button>();
        float height = Frame.ToCoord(Camera.main.transform.position).Height;
        log.Add($"{name}: menu {Menu.gameObject.activeInHierarchy}, camera height {height:0.00}, " + string.Join(", ", buttons.Select(b => $"{b.name}{(Hit(b) ? "" : " NOT HIT")}")));
        await Picture(name);
    }

    static bool Hit(Button button)
    {
        var hits = new List<RaycastResult>();
        EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current) { position = button.transform.position }, hits);
        return hits.Count > 0 && hits[0].gameObject == button.gameObject;
    }

    static async Task Press(string label)
    {
        var button = Menu.GetComponentsInChildren<Button>().First(b => b.name == label);
        if (!button.interactable)
            log.Add($"{label} is not available");
        button.onClick.Invoke();
        await Awaitable.WaitForSecondsAsync(.3f);
    }

    static async Task Picture(string name)
    {
        ScreenCapture.CaptureScreenshot($"Temp/arc-{prefix}{name}.png");
        await Awaitable.WaitForSecondsAsync(.2f);
    }
}
