using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Plays the shared controls with a simulated finger: panning from the subway to space, building and tapping underground.
// The result goes to Temp/controls-check.txt, pictures to Temp/controls-*.png.
public static class ControlsCheck
{
    const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
    static readonly List<string> log = new();
    static LeanTouch touch;
    static Vector2 finger;

    static CameraController Rig => GameHandler.Instance.CameraController;
    static PlanetFrame Frame => PlanetHost.Active.Planet.Frame;
    static float Height => Frame.ToCoord(Camera.main.transform.position).Height;
    static object City => typeof(GameHandler).Assembly.GetType("PlanetDistricts").GetProperty("Current", Hidden).GetValue(null);
    static object Of(object target, string name) => target.GetType().GetProperty(name, Hidden)?.GetValue(target) ?? target.GetType().GetField(name, Hidden)?.GetValue(target);
    static object Tell(object target, string name, params object[] with) =>
        target.GetType().GetMethods(Hidden).First(m => m.Name == name && m.GetParameters().Length == with.Length).Invoke(target, with);

    public static string Run() => Begin(Play);
    public static string Underground() => Begin(Below);

    static string Begin(Func<Task> play)
    {
        System.IO.File.Delete("Temp/controls-check.txt");
        _ = Guarded(play);
        return "Started";
    }

    static async Task Guarded(Func<Task> play)
    {
        log.Clear();
        Application.logMessageReceived += Note;
        try { await play(); }
        catch (Exception problem) { log.Add("STOPPED " + problem); }
        finally
        {
            Application.logMessageReceived -= Note;
            if (touch != null) { LeanTouch.Instances.Remove(touch); touch.enabled = true; }
            System.IO.File.WriteAllLines("Temp/controls-check.txt", log);
        }
    }

    static void Note(string text, string trace, LogType type)
    {
        if (type is LogType.Error or LogType.Exception) log.Add("ERROR " + text + "\n" + trace);
    }

    static void Check(bool good, string what) => log.Add((good ? "ok    " : "WRONG ") + what);

    static async Task Step(bool down)
    {
        void Call(string method, params object[] with) => typeof(LeanTouch).GetMethod(method, Hidden).Invoke(touch, with);
        Call("BeginFingers");
        Call("AddFinger", 31, finger, 1f, down);
        Call("EndFingers");
        Call("UpdateEvents");
        await Awaitable.NextFrameAsync();
    }

    static async Task Lift() { await Step(false); await Step(false); }

    static async Task Drag(float share, int frames = 30)
    {
        finger = new Vector2(Screen.width * .5f, Screen.height * (.5f - share / 2));
        var from = finger;
        await Step(true);
        for (int i = 1; i <= frames; i++)
        {
            finger = from + Vector2.up * (Screen.height * share * i / frames);
            await Step(true);
        }
        await Lift();
    }

    static async Task Tap(Vector2 world)
    {
        LeanTouch.InactiveFingers.Clear();
        finger = Camera.main.WorldToScreenPoint(world);
        await Step(true);
        await Lift();
        await Awaitable.WaitForSecondsAsync(.6f);
    }

    static async Task Picture(string name)
    {
        ScreenCapture.CaptureScreenshot($"Temp/controls-{name}.png");
        await Awaitable.WaitForSecondsAsync(.3f);
    }

    static async Task PanTo(float target)
    {
        for (int i = 0; i < 14 && Mathf.Abs(Height - target) > .15f; i++)
        {
            float share = Mathf.Clamp((Height - target) / (2 * Camera.main.orthographicSize), -.6f, .6f);
            // Only a firm pull gets through the surface.
            if (target < -.1f != Height < -.1f)
                share = Mathf.Sign(share) * Mathf.Max(Mathf.Abs(share), .3f);
            await Drag(share, 12);
            await Awaitable.WaitForSecondsAsync(.5f);
        }
    }

    static async Task HoldCard(float arc, string name = "Bunker", float height = -.5f)
    {
        var card = Object.FindObjectsByType<DragObjectToWorld>(FindObjectsInactive.Include)
            .Where(one => Of(one, "prefab") is GameObject item && item.name.Contains(name)).OrderBy(one => ((GameObject)Of(one, "prefab")).name.Length).First();
        finger = Camera.main.WorldToScreenPoint(Frame.ToWorld(new PlanetCoord(arc, height)));
        await Step(true);
        if (!card.isActiveAndEnabled)
            card.gameObject.SetActive(true);
        card.BeginPlacement(LeanTouch.Fingers[0]);
        for (int i = 0; i < 25; i++) await Step(true);
        var spawner = Object.FindAnyObjectByType<ObjectSpawner>();
        log.Add($"      card active {card.isActiveAndEnabled}, spawner {spawner != null}, fits {(spawner != null ? spawner.Spot.Fits : false)}");
    }

    static async Task Play()
    {
        var game = GameHandler.Instance;
        game.AddGamePoints(60);
        var network = Of(City, "Network");
        bool Free(float a) => (bool)Tell(network, "Vacant", a);
        float arc = Enumerable.Range(0, 480).Select(i => i * .1f).First(a => Free(a) && Free(a - 1.4f) && Free(a + 1.4f));
        Rig.FocusOn(Frame.ToWorld(new PlanetCoord(arc, 0)));
        await Awaitable.WaitForSecondsAsync(1.9f);
        touch = LeanTouch.Instances[0];
        touch.enabled = false;
        LeanTouch.Instances.Add(touch);
        log.Add($"screen {Screen.width}x{Screen.height} zoom {Rig.CurrentZoomAmount:0.00} ortho {Camera.main.orthographicSize:0.00} height {Height:0.00}");

        finger = new Vector2(Screen.width * .5f, Screen.height * .4f);
        for (int i = 0; i <= 30; i++)
        {
            finger.x = Screen.width * (.5f + .45f * i / 30);
            await Step(true);
        }
        await Lift();
        await Awaitable.WaitForSecondsAsync(.8f);
        Check(Mathf.Abs(Height) < .05f, $"a sideways drag stays at the street: {Height:0.00}");
        Rig.FocusOn(Frame.ToWorld(new PlanetCoord(arc, 0)));
        await Awaitable.WaitForSecondsAsync(1.9f);
        float before = Height;
        await Drag(-.06f);
        await Awaitable.WaitForSecondsAsync(1);
        float rested = Height;
        await Awaitable.WaitForSecondsAsync(.5f);
        Check(rested > before + .05f && Mathf.Abs(Height - rested) < .02f, $"a small slow drag stays: {before:0.00} -> {rested:0.00} -> {Height:0.00}");
        foreach (var (name, target) in new[] { ("bunkers", -.6f), ("subway", -1.6f), ("sky", 3f), ("space", 7.5f), ("top", 10.4f) })
        {
            await PanTo(target);
            float at = Height;
            await Awaitable.WaitForSecondsAsync(1.2f);
            at = Height;
            await Awaitable.WaitForSecondsAsync(.3f);
            Check(Mathf.Abs(at - target) < .3f && Mathf.Abs(Height - at) < .05f, $"{name}: wanted {target}, rests at {Height:0.00}");
            await Picture(name);
        }

        await PanTo(-1.2f);
        await Drag(-.95f);
        await Awaitable.WaitForSecondsAsync(.8f);
        Check(Mathf.Abs(Height) < .05f, $"one long drag up from the subway stops at the street: {Height:0.00}");
        await Drag(-.6f);
        await Awaitable.WaitForSecondsAsync(.5f);
        Check(Height > .5f, $"the next drag goes on into the sky: {Height:0.00}");
        await PanTo(-.6f);
        int points = game.gamePoints;
        await HoldCard(arc);
        await Picture("holding");
        Object.FindAnyObjectByType<ObjectSpawner>().CancelPlacement();
        await Lift();
        int Bunkers() => ((System.Collections.IEnumerable)Of(network, "Shelters")).Cast<object>().Count();
        Check(Bunkers() == 0 && game.gamePoints == points, "a cancelled card builds nothing and costs nothing");
        foreach (float place in new[] { arc, arc + 1.4f })
        {
            await HoldCard(place);
            await Lift();
        }
        foreach (var bunker in (System.Collections.IEnumerable)Of(network, "Shelters"))
            Tell(bunker, "BeginConstruction", 1f);
        Check(Bunkers() == 2 && game.gamePoints == points - 4, $"two cards built {Bunkers()} bunkers for {points - game.gamePoints} points");

        await PanTo(-.6f);
        var selector = Object.FindAnyObjectByType<WorldTapSelector>();
        await Tap(Frame.ToWorld(new PlanetCoord(arc, -.57f)));
        var chosen = selector.Selection.Current;
        Check(chosen != null && chosen.name.Contains("bunker"), "tapping a bunker selects it: " + chosen);
        await Awaitable.WaitForSecondsAsync(.5f);
        await Picture("bunker-menu");
        var offered = chosen == null ? new List<ContextAction>() : selector.Actions.For(chosen);
        log.Add("      menu: " + string.Join(", ", offered.Select(one => one.Label + (one.Children == null ? "" : "(" + string.Join("/", one.Children.Select(child => child.Label)) + ")"))));
        offered.First(one => one.Label == "Link").Children[0].Execute(Object.FindAnyObjectByType<ArcMenuView>());
        await Awaitable.WaitForSecondsAsync(.3f);
        selector.Selection.Clear();
        await Tap(Frame.ToWorld(new PlanetCoord(arc + .7f, -.715f)));
        Check(selector.Selection.Current != null && selector.Selection.Current.name == "Tunnel", "tapping a tunnel selects it: " + selector.Selection.Current);
        await Picture("tunnel-menu");
        selector.Selection.Clear();

        var emergency = Of(City, "Emergency");
        Tell(emergency, "CallDrill", chosen.GetComponent("Bunker"));
        Tell(emergency, "Alert", 5f);
        Tell(emergency, "CallDrill", chosen.GetComponent("Bunker"));
        Check((bool)Of(emergency, "Active"), "calling shelter during an alarm keeps the alarm");
        Tell(emergency, "AllClear");
        Check(!(bool)Of(emergency, "Active"), "all clear ends it");
        log.Add("DONE");
    }

    static async Task<float> Begin()
    {
        GameHandler.Instance.AddGamePoints(60);
        var network = Of(City, "Network");
        bool Free(float a) => (bool)Tell(network, "Vacant", a);
        float arc = Enumerable.Range(0, 480).Select(i => i * .1f).First(a => Free(a) && Free(a - 1.4f) && Free(a + 1.4f));
        Rig.FocusOn(Frame.ToWorld(new PlanetCoord(arc, -.6f)));
        await Awaitable.WaitForSecondsAsync(2.4f);
        touch = LeanTouch.Instances[0];
        touch.enabled = false;
        LeanTouch.Instances.Add(touch);
        return arc;
    }

    static async Task Below()
    {
        float arc = await Begin();
        var network = Of(City, "Network");
        var left = Tell(network, "Build", arc + 1.4f);
        var right = Tell(network, "Build", arc);
        Check((bool)Tell(network, "Link", right, left), "linked");
        await Awaitable.WaitForSecondsAsync(.5f);
        var selector = Object.FindAnyObjectByType<WorldTapSelector>();
        Vector2 middle = Frame.ToWorld(new PlanetCoord(arc + .7f, -.715f));
        var below = Of(City, "Below");
        log.Add($"      height {Height:0.00} covers {Tell(below, "Covers", middle)} pick {Tell(below, "Pick", middle)}");
        await Tap(middle);
        Check(selector.Selection.Current != null && selector.Selection.Current.name == "Tunnel", "tapping a tunnel selects it: " + selector.Selection.Current);
        await Picture("tunnel-menu");
        selector.Actions.For(selector.Selection.Current).First().Execute(null);
        await Picture("tunnel-sealed");
        selector.Selection.Clear();
        await Tap(Frame.ToWorld(new PlanetCoord(arc, -1.1f)));
        Check(selector.Selection.Current == null, "tapping bare ground selects nothing: " + selector.Selection.Current);

        Rig.FocusOn(Frame.ToWorld(new PlanetCoord(arc, 0)));
        await Awaitable.WaitForSecondsAsync(2.2f);
        foreach (var (card, height) in new[] { ("SubwayStation", -.4f), ("Building_Small_001", -.4f), ("Missile_Silo", .3f) })
        {
            await HoldCard(arc - 1.4f, card, height);
            await Picture("holding-" + card);
            Object.FindAnyObjectByType<ObjectSpawner>().CancelPlacement();
            await Lift();
            await Awaitable.WaitForSecondsAsync(.3f);
        }
        Rig.FocusOn(Frame.ToWorld(new PlanetCoord(arc, -.6f)));
        await Awaitable.WaitForSecondsAsync(2.2f);
        Vector2 room = Frame.ToWorld(new PlanetCoord(arc, -.57f));
        log.Add($"      height {Height:0.00} covers {Tell(below, "Covers", room)} pick {Tell(below, "Pick", room)} held {ObjectSpawner.Active} city {CameraRig.IsInCityView()} state {Rig.CurrentCameraState}");
        void Heard(LeanFinger one) => log.Add($"      tap {one.TapCount} gui {one.StartedOverGui}/{one.IsOverGui} at {one.ScreenPosition}");
        LeanTouch.OnFingerTap += Heard;
        await Tap(room);
        LeanTouch.OnFingerTap -= Heard;
        var chosen = selector.Selection.Current;
        Check(chosen != null, "tapping a bunker selects it: " + chosen);
        Rig.FocusOn(Frame.ToWorld(new PlanetCoord(arc + 6, 0)));
        await Awaitable.WaitForSecondsAsync(1.8f);
        typeof(OffscreenPointer).GetMethod("JumpToSelection", Hidden).Invoke(Object.FindAnyObjectByType<OffscreenPointer>(), null);
        await Awaitable.WaitForSecondsAsync(2.4f);
        Check(chosen != null && Height < -.5f, $"the arrow leads back down to the bunker: {Height:0.00}");
        Tell(network, "Remove", chosen.GetComponent("Bunker"));
        await Awaitable.WaitForSecondsAsync(.3f);
        Check(!selector.Selection.HasTarget, "removing the bunker clears the selection");
        Check(Object.FindObjectsByType<Transform>().All(one => one.name != "Tunnel" || one is RectTransform), "and its tunnel goes too");
        float deepest = 0;
        typeof(CameraController).GetMethod("SetZoomLevel", Hidden).Invoke(Rig, new object[] { .1f });
        await Awaitable.WaitForSecondsAsync(1.5f);
        Rig.FocusOn(Frame.ToWorld(new PlanetCoord(arc, 0)));
        for (float end = Time.time + 2; Time.time < end; await Awaitable.NextFrameAsync())
            deepest = Mathf.Max(deepest, (float)Of(Of(City, "Below"), "Sunk"));
        Check(deepest < .05f, $"zooming in from the planet never shows the underground: {deepest:0.00}");
        foreach (float height in new[] { 0f, -.6f, -1.6f })
        {
            Rig.FocusOn(Frame.ToWorld(new PlanetCoord(arc, height)));
            await Awaitable.WaitForSecondsAsync(2.2f);
            log.Add($"      height {Height:0.00}: {await Cost()}");
        }
        log.Add("DONE");
    }

    static async Task<string> Cost()
    {
        using var garbage = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame", 120);
        using var main = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Internal, "Main Thread", 120);
        for (int i = 0; i < 120; i++) await Awaitable.NextFrameAsync();
        double Middle(Unity.Profiling.ProfilerRecorder of) { var all = of.ToArray().Select(one => (double)one.Value).OrderBy(x => x).ToArray(); return all.Length == 0 ? -1 : all[all.Length / 2]; }
        return $"main thread {Middle(main) / 1e6:0.0} ms, garbage {Middle(garbage) / 1024:0.0} KB per frame";
    }
}
