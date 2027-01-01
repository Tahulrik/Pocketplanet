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

// Places a bunker and its entrance with a simulated finger, runs a drill and traps the people inside.
// The result goes to Temp/entrance-check.txt, pictures to Temp/entrance-*.png.
public static class EntranceCheck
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
    public static string RunNowhere() => Begin(Nowhere);

    static string Begin(Func<Task> play)
    {
        System.IO.File.Delete("Temp/entrance-check.txt");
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
            System.IO.File.WriteAllLines("Temp/entrance-check.txt", log);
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
        finger = Camera.main.WorldToScreenPoint(world);
        await Step(true);
        await Lift();
        await Awaitable.WaitForSecondsAsync(.6f);
    }

    static async Task Picture(string name)
    {
        ScreenCapture.CaptureScreenshot($"Temp/entrance-{name}.png");
        await Awaitable.WaitForSecondsAsync(.3f);
    }

    static async Task PanTo(float target)
    {
        for (int i = 0; i < 14 && Mathf.Abs(Height - target) > .15f; i++)
        {
            float share = Mathf.Clamp((Height - target) / (2 * Camera.main.orthographicSize), -.6f, .6f);
            await Drag(share, 12);
            await Awaitable.WaitForSecondsAsync(.5f);
        }
    }

    static async Task HoldCard(float arc, string name = "Bunker", float height = -.5f)
    {
        var card = Object.FindObjectsByType<DragObjectToWorld>(FindObjectsInactive.Include).First(one => one.transform.name.Contains(name) || one.transform.parent.name.Contains(name));
        finger = Camera.main.WorldToScreenPoint(Frame.ToWorld(new PlanetCoord(arc, height)));
        await Step(true);
        if (!card.isActiveAndEnabled)
            card.gameObject.SetActive(true);
        card.BeginPlacement(LeanTouch.Fingers[0]);
        for (int i = 0; i < 25; i++) await Step(true);
        var spawner = Object.FindAnyObjectByType<ObjectSpawner>();
        log.Add($"      card active {card.isActiveAndEnabled}, spawner {spawner != null}, fits {(spawner != null ? spawner.Spot.Fits : false)}");
    }

    static async Task Until(Func<bool> done, float seconds, string what)
    {
        float limit = Time.time + seconds;
        while (!done() && Time.time < limit) await Awaitable.NextFrameAsync();
        Check(done(), what);
    }

    static async Task Look(float arc, float height)
    {
        Rig.FocusOn(Frame.ToWorld(new PlanetCoord(arc, 0)));
        await Awaitable.WaitForSecondsAsync(2f * Time.timeScale);
        if (height < 0) await PanTo(height);
    }

    static ObjectSpawner Held => Object.FindAnyObjectByType<ObjectSpawner>();

    static async Task Play()
    {
        var game = GameHandler.Instance;
        game.AddGamePoints(60);
        object network = Of(City, "Network"), entrances = Of(City, "Entrances"), emergency = Of(City, "Emergency");
        var all = (System.Collections.IEnumerable)typeof(GameHandler).Assembly.GetType("Buildings.BunkerEntrance").GetProperty("All", Hidden).GetValue(null);
        var land = new LandMap(PlanetHost.Active.Planet.Surface.Profile);
        var footprint = PlanetFootprint.For(Resources.Load<GameObject>("Buildings/Landmarks/BunkerEntrance"));
        bool Room(float a) => (BuildRowSelection.ActiveRow is { } row ? PlanetHost.Active.Planet.Placement.Check(footprint, a, row) : PlanetHost.Active.Planet.Placement.Check(footprint, a)) is { Reason: PlacementReason.None } found
            && ArcRange.Distance(found.Range.Center, a, Frame.Circumference) < .05f;
        await Look(0, 0);
        float town = Frame.ToCoord(Object.FindAnyObjectByType<Citizens.Citizen_Civilian>().transform.position).Arc;
        float far = -1, spot = -1;
        float arc = Enumerable.Range(0, 480).Select(i => i * .1f).First(a =>
        {
            if (!land.SameLand(a, town) || !(bool)Tell(network, "Vacant", a) || !(bool)Tell(network, "Vacant", a + 1.3f)) return false;
            spot = Enumerable.Range(6, 14).Select(i => a - i * .1f).FirstOrDefault(s => Room(s) && land.SameLand(s, a));
            far = Enumerable.Range(58, 200).Select(i => a - i * .1f).FirstOrDefault(Room);
            return spot != 0 && far != 0;
        });
        var bunker = (Component)Tell(network, "Build", arc);
        var second = (Component)Tell(network, "Build", arc + 1.3f);
        Check(!(bool)Tell(entrances, "HasEntrance", bunker), "a new bunker has no entrance");
        await Look(arc, 0);
        touch = LeanTouch.Instances[0];
        touch.enabled = false;
        LeanTouch.Instances.Add(touch);
        await PanTo(-.45f);
        await Picture("none");
        await Look(spot, 0);
        int points = game.gamePoints;
        await HoldCard(spot, "BunkerEntrance", .2f);
        Check(Held.Spot.Fits, "the entrance fits near a bunker: " + Held.Spot.Reason);
        await Picture("held");
        await Lift();
        Check(points - game.gamePoints == 1, $"it cost {points - game.gamePoints}");
        await Look(far, 0);
        points = game.gamePoints;
        await HoldCard(far, "BunkerEntrance", .2f);
        Check(Held.Spot.Fits, "it fits out of reach of a bunker too: " + Held.Spot.Reason);
        await Picture("nowhere");
        await Lift();
        Check(points - game.gamePoints == 1, "that one costs 1 as well");
        Time.timeScale = 6;
        await Until(() => (bool)Tell(entrances, "HasEntrance", bunker), 120, "the finished entrance reaches the bunker");
        Check((bool)Tell(entrances, "HasEntrance", second), "it reaches the second, unjoined bunker too");
        var beds = (System.Collections.IList)Of(bunker, "Beds");
        int Inside() => beds.Cast<object>().Count(one => (bool)Of(one, "Inside"));
        Tell(emergency, "CallDrill", bunker);
        await Until(() => Inside() >= 1, 90, "people come in by the entrance");
        Check(((System.Collections.IList)Of(second, "Beds")).Count == 0, "the drill fills only the chosen bunker");
        Time.timeScale = 1;
        await Look(arc, -.45f);
        await Picture("full");
        var people = beds.Cast<object>().Where(one => (bool)Of(one, "Inside")).Select(one => (Citizens.CitizenBehaviour)Of(one, "Self")).ToArray();
        var entrance = all.Cast<Component>().First(one => (bool)Of(one, "Open"));
        entrance.GetComponent<Buildings.Building>().TakeDamage(10000);
        Tell(emergency, "AllClear");
        await Awaitable.WaitForSecondsAsync(3f);
        Check(people.All(one => beds.Cast<object>().Any(stay => (Citizens.CitizenBehaviour)Of(stay, "Self") == one)), $"{Inside()} of {people.Length} stay trapped while the bunker is in view");
        await Picture("trapped");
        await Look(arc + Frame.Circumference / 2, 0);
        await Awaitable.WaitForSecondsAsync(1.5f);
        Check(Inside() == 0, "nobody is left inside once we look away");
        foreach (var one in people)
            Check(one != null && one.inBuilding && one.HomeBuilding != null && Vector2.Distance(one.transform.position, one.HomeBuilding.transform.position) < .1f,
                $"{(one != null ? one.name + " home " + (one.HomeBuilding != null) + " indoors " + one.inBuilding : "gone")}");
        log.Add("DONE");
    }

    // Places an entrance with no bunker on the planet, then builds one below and takes it away again. Needs Starting Town.
    static async Task Nowhere()
    {
        var game = GameHandler.Instance;
        game.AddGamePoints(20);
        object network = Of(City, "Network"), entrances = Of(City, "Entrances"), emergency = Of(City, "Emergency");
        foreach (var old in ((System.Collections.IEnumerable)Of(network, "Shelters")).Cast<object>().ToArray()) Tell(network, "Remove", old);
        var planet = PlanetHost.Active.Planet;
        var footprint = PlanetFootprint.For(Resources.Load<GameObject>("Buildings/Landmarks/BunkerEntrance"));
        await Until(() => Object.FindAnyObjectByType<Citizens.Citizen_Civilian>() != null, 60, "someone lives here");
        float town = Frame.ToCoord(Object.FindAnyObjectByType<Citizens.Citizen_Civilian>().transform.position).Arc;
        float spot = Enumerable.Range(0, 100).Select(i => town + (i % 2 == 0 ? .05f : -.05f) * i).First(a =>
            (bool)Tell(network, "Vacant", a) && (BuildRowSelection.ActiveRow is { } row ? planet.Placement.Check(footprint, a, row) : planet.Placement.Check(footprint, a)).IsValid);
        await Look(spot, 0);
        touch = LeanTouch.Instances[0];
        touch.enabled = false;
        LeanTouch.Instances.Add(touch);
        int points = game.gamePoints;
        await HoldCard(spot, "BunkerEntrance", .2f);
        for (int i = 0; i < 90; i++) await Step(true);
        Check(Held.Spot.Fits, "the entrance fits without any bunker: " + Held.Spot.Reason);
        Check(Object.FindObjectsByType<UnityEngine.UI.Text>().Any(t => t.text.Contains("No bunker yet")), "the preview says so");
        Check(!Object.FindObjectsByType<UnityEngine.UI.Text>().Any(t => t.text.Contains("Shelter +")), "and promises no shelter");
        await Picture("nowhere-held");
        await Lift();
        Check(points - game.gamePoints == 1, $"it cost {points - game.gamePoints}");
        Time.timeScale = 6;
        Buildings.BunkerEntrance Made() => Object.FindAnyObjectByType<Buildings.BunkerEntrance>();
        await Until(() => Made() != null && Made().IsOperational, 200, "it gets finished");
        Time.timeScale = 1;
        var entrance = Made();
        await Awaitable.WaitForSecondsAsync(.3f);
        bool Sign() => entrance.GetComponentsInChildren<Transform>().Any(part => part.name == "Dead end sign");
        bool Runs() => Object.FindObjectsByType<Citizens.Citizen_Civilian>().Any(one => one.CurrentAction?.GetType().Name == "SeekShelter");
        Check(Sign(), "a sign hangs on its door");
        float arc = Frame.ToCoord(entrance.transform.position).Arc;
        await Look(arc, 0);
        await Picture("nowhere-sign");
        var selection = Object.FindAnyObjectByType<WorldTapSelector>().Selection;
        selection.Select(entrance.gameObject);
        await Awaitable.WaitForSecondsAsync(1.5f);
        foreach (var button in Object.FindObjectsByType<UnityEngine.UI.Button>().Where(b => b.name == "Info")) button.onClick.Invoke();
        await Awaitable.WaitForSecondsAsync(.5f);
        await Picture("nowhere-info");
        Tell(emergency, "Alert", 8f);
        await Awaitable.WaitForSecondsAsync(6f);
        Check(!Runs(), "in danger nobody runs to it");
        await Awaitable.WaitForSecondsAsync(3f);
        object bunker = null;
        for (float step = 0; bunker == null && step < 3; step += .1f) bunker = Tell(network, "Build", arc + step) ?? Tell(network, "Build", arc - step);
        await Awaitable.WaitForSecondsAsync(.3f);
        Check((bool)Tell(entrances, "HasEntrance", bunker) && !Sign(), "with a bunker below it works by itself and the sign is gone");
        await Picture("nowhere-works");
        Time.timeScale = 6;
        Tell(emergency, "CallDrill", bunker);
        var beds = (System.Collections.IList)Of(bunker, "Beds");
        await Until(() => beds.Cast<object>().Any(one => (bool)Of(one, "Inside")), 120, "people come in");
        Time.timeScale = 1;
        Tell(network, "Remove", bunker);
        await Awaitable.WaitForSecondsAsync(1f);
        Check(Sign() && !Runs(), "once the bunker is gone the sign is back and nobody heads there");
        log.Add("DONE");
    }
}
