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

// Places a vault with a simulated finger, fills it with gold and lets it collapse.
// The result goes to Temp/vault-check.txt, pictures to Temp/vault-*.png.
public static class VaultCheck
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
    public static string RunGenerator() => Begin(PowerCut);
    public static string RunCommute() => Begin(DarkHome);

    static string Begin(Func<Task> play)
    {
        System.IO.File.Delete("Temp/vault-check.txt");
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
            System.IO.File.WriteAllLines("Temp/vault-check.txt", log);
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
        ScreenCapture.CaptureScreenshot($"Temp/vault-{name}.png");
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
        for (int i = 0; i < 45; i++) await Step(true);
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
        object vaults = Of(City, "Vaults"), treasury = Of(game, "Treasury"), network = Of(City, "Network");
        int Cap() => (int)Of(treasury, "Capacity");
        int Bars() => (int)Of(Of(City, "Gold"), "Bars");
        log.Add($"      starts with {game.pointsText.text}");
        Check(Cap() == 20, $"the bank holds {Cap()}");
        var bank = (Component)Of(City, "Bank");
        float bankArc = Frame.ToCoord(bank.transform.position).Arc;
        await Look(bankArc, 0);
        touch = LeanTouch.Instances[0];
        touch.enabled = false;
        LeanTouch.Instances.Add(touch);
        await PanTo(-.35f);
        await Picture("bank");
        float arc = Enumerable.Range(0, 200).Select(i => bankArc + (i % 2 == 0 ? 1 : -1) * i * .05f).First(a => (bool)Tell(network, "Vacant", a));
        await Look(arc, -.45f);
        await HoldCard(arc, "Vault");
        Check(Held.Spot.Fits, "the vault fits: " + Held.Spot.Reason);
        await Picture("held");
        int points = game.gamePoints;
        await Lift();
        await Awaitable.WaitForSecondsAsync(.3f);
        Check(points - game.gamePoints == 5, $"it cost {points - game.gamePoints}");
        Check(Cap() == 20, $"an unfinished vault adds nothing: {Cap()}");
        var vault = ((System.Collections.IEnumerable)Of(vaults, "All")).Cast<Component>().Single();
        Tell(vault, "BeginConstruction", 1f);
        Check(Cap() == 30, $"with a vault {Cap()}, counter {game.pointsText.text}");
        game.AddGamePoints(27 - game.gamePoints);
        await Awaitable.WaitForSecondsAsync(1.5f);
        int early = Bars();
        Check(early < 27, $"the gold is still growing: {early} of {game.gamePoints}");
        await Awaitable.WaitForSecondsAsync(12f);
        Check(Bars() == 27, $"the gold caught up: {Bars()}");
        await Picture("filled");
        Check((int)Tell(game, "EarnGamePoints", 5) == 3 && game.gamePoints == 30, $"earning stops at {game.pointsText.text}");
        await Tap(Frame.ToWorld(new PlanetCoord(arc, -.6f)));
        await Awaitable.WaitForSecondsAsync(1f);
        var selection = Of(Object.FindAnyObjectByType<WorldTapSelector>(), "Selection");
        object below = Of(City, "Below");
        log.Add($"      picked {Tell(below, "Pick", Frame.ToWorld(new PlanetCoord(arc, -.6f)))}, covers {Tell(below, "Covers", Frame.ToWorld(new PlanetCoord(arc, -.6f)))}, finger {finger}, screen {Screen.width}x{Screen.height}");
        Check((bool)Of(selection, "HasTarget"), "a tap selects the vault");
        await Picture("menu");
        Tell(vault, "TakeDamage", 1000f);
        await Awaitable.WaitForSecondsAsync(6f);
        Check(Cap() == 20 && game.gamePoints == 30, $"a collapsed vault leaves {game.pointsText.text}");
        await Picture("collapsed");
        var home = Object.FindObjectsByType<Buildings.Building_Normal_Residence>().First(h => h.buildingSize == Buildings.BuildingSize.Small);
        game.SpendGamePoint(20);
        var catalog = typeof(GameHandler).Assembly.GetType("BuildingActionProvider");
        var provider = (IContextActionProvider)Activator.CreateInstance(catalog, true);
        log.Add("      home upgrade: " + provider.ActionsFor(home.gameObject).First(a => a.Label == "Upgrade").Detail);
        var store = Object.FindObjectsByType<Building_Normal_Service_Store>().First();
        var menu = Object.FindAnyObjectByType<WorldTapSelector>();
        menu.Selection.Select(store.gameObject);
        await Awaitable.WaitForSecondsAsync(1.5f);
        await Picture("shop");
        foreach (var button in Object.FindObjectsByType<Button>().Where(b => b.name == "Upgrade")) button.onClick.Invoke();
        await Awaitable.WaitForSecondsAsync(1f);
        await Picture("shop-choices");
        menu.Selection.Select(home.gameObject);
        await Awaitable.WaitForSecondsAsync(1.5f);
        await Picture("home");
        Tell(vault, "Repair");
        await Awaitable.WaitForSecondsAsync(.5f);
        string label = Object.FindObjectsByType<Button>().First(b => b.name == "Upgrade").GetComponentsInChildren<Text>().Last().text;
        Check(label.StartsWith("25"), "the open menu follows a new vault: " + label);
    }

    static void TakeOver()
    {
        touch = LeanTouch.Instances[0];
        touch.enabled = false;
        LeanTouch.Instances.Add(touch);
    }

    static Buildings.UtilityPlant Plant(Buildings.UtilityKind kind) => Object.FindObjectsByType<Buildings.UtilityPlant>().First(p => p.Service == kind);

    // Places a backup generator with a simulated finger, then takes the power plant away.
    static async Task PowerCut()
    {
        var game = GameHandler.Instance;
        object yard = Of(City, "Generators"), network = Of(City, "Network");
        var power = Plant(Buildings.UtilityKind.Power);
        float middle = Frame.ToCoord(((Component)Of(City, "Bank")).transform.position).Arc;
        float arc = Enumerable.Range(0, 200).Select(i => middle + (i % 2 == 0 ? 1 : -1) * i * .05f).First(a => (bool)Tell(network, "Vacant", a));
        await Look(arc, 0);
        TakeOver();
        await PanTo(-.45f);
        await HoldCard(arc, "Generator");
        Check(Held.Spot.Fits, "the generator fits: " + Held.Spot.Reason);
        await Picture("generator-held");
        int points = game.gamePoints;
        await Lift();
        await Awaitable.WaitForSecondsAsync(.3f);
        Check(points - game.gamePoints == 2, $"it cost {points - game.gamePoints}");
        var generator = ((System.Collections.IEnumerable)Of(yard, "All")).Cast<Component>().Single();
        Tell(generator, "BeginConstruction", 1f);
        float Fuel() => (float)Of(generator, "Fuel");
        await Tap(Frame.ToWorld(new PlanetCoord(arc, -.6f)));
        await Awaitable.WaitForSecondsAsync(1f);
        foreach (var button in Object.FindObjectsByType<Button>().Where(b => b.name == "Info")) button.onClick.Invoke();
        await Awaitable.WaitForSecondsAsync(.5f);
        await Picture("generator-info");
        string info = Object.FindObjectsByType<Text>().First(t => t.text.Contains("in reach")).text;
        Check(!info.EndsWith(" 0"), info.Replace("\n", ", "));
        var others = Object.FindObjectsByType<Buildings.Building>().Where(b => b is not Buildings.UtilityPlant && b.IsOperational).ToArray();
        bool Near(Component b) => (bool)Tell(yard, "Reaches", generator, Frame.ToCoord(b.transform.position).Arc);
        power.Kill();
        int near = others.Count(Near), lit = others.Count(b => b.IsOperational);
        Check(others.All(b => b.IsOperational == Near(b)), $"right after the plant is lost {lit} of {others.Length} buildings work, {near} are in reach");
        string Hud() => Object.FindObjectsByType<Text>().First(t => t.name == "Power").text;
        await Awaitable.WaitForSecondsAsync(3f);
        Check(Hud() == "Backup power", "the panel says " + Hud());
        Check(Fuel() is > 85 and < 89, $"fuel after 3 seconds: {Fuel():0.0}");
        await Picture("generator-running");
        Tell(generator, "AddFuel", 2 - Fuel());
        await Until(() => Fuel() == 0, 4, "the fuel runs out");
        await Awaitable.WaitForSecondsAsync(.5f);
        Check(others.All(b => b == null || !b.IsOperational) && Hud() == "No power", "then everything is dark: " + Hud());
        await Picture("generator-empty");
        Tell(generator, "AddFuel", 50f);
        Plant(Buildings.UtilityKind.Water).Kill();
        float saved = Fuel();
        await Awaitable.WaitForSecondsAsync(1.5f);
        Check(Fuel() == saved && others.All(b => b == null || !b.IsOperational), "without water nothing works and the fuel is saved");
        Check(Hud() == "No power", "and the panel says " + Hud());
        Tell(generator, "TakeDamage", 1000f);
        Check(!(bool)Of(generator, "CanSupply"), "a collapsed one gives nothing");
        await Awaitable.WaitForSecondsAsync(.5f);
        await Picture("generator-collapsed");
        Check((bool)Tell(generator, "Repair") && Fuel() == 90, $"a rebuilt one is full: {Fuel()}");
    }

    // The home stands at one shore and the generator at the other, with a shop between them that only the generator reaches.
    static async Task DarkHome()
    {
        var land = new LandMap(PlanetHost.Active.Planet.Surface.Profile);
        object yard = Of(City, "Generators"), ground = Of(City, "Ground");
        float ArcOf(Component b) => Frame.ToCoord(b.transform.position).Arc;
        var homes = Object.FindObjectsByType<Buildings.Building_Normal_Residence>();
        var arcs = Enumerable.Range(0, (int)(Frame.Circumference * 10)).Select(i => i * .1f)
            .Where(a => !land.IsSea(a) && land.LandAt(a) == land.LandAt(ArcOf(homes[0]))).ToArray();
        foreach (var other in homes) other.Kill();
        foreach (var other in Object.FindObjectsByType<Building_Normal_Service>()) other.Kill();
        await Awaitable.WaitForSecondsAsync(3f);
        foreach (var person in Object.FindObjectsByType<Citizens.CitizenBehaviour>()) Object.Destroy(person.gameObject);
        await Awaitable.NextFrameAsync();
        Buildings.Building Put(GameObject prefab, float arc)
        {
            return Object.Instantiate(prefab, Frame.ToWorld(new PlanetCoord(arc, 0)), Quaternion.identity).GetComponent<Buildings.Building>();
        }
        var small = ((GameObject[])Of(GameHandler.Instance, "SmallHouses"))[0];
        var home = Put(small, arcs.First() + .7f);
        var shop = Put(Resources.LoadAll<GameObject>("Buildings").First(b => b.name == "Building_Normal_Store_Donut"), arcs.First() + 3);
        await Awaitable.WaitForSecondsAsync(.5f);
        float under = arcs.Last(a => (bool)Tell(ground, "Vacant", a));
        Check(Tell(yard, "Build", under) != null, $"land {arcs.First():0.0} to {arcs.Last():0.0}, home {ArcOf(home):0.0}, shop {ArcOf(shop):0.0}, generator {under:0.0}");
        Plant(Buildings.UtilityKind.Power).Kill();
        Check(shop.IsOperational && !home.IsOperational, "the shop is lit and the home is dark");
        Time.timeScale = 4;
        await Until(() => (bool)Of(shop, "Trading"), 80, "someone came to work");
        var post = ((System.Collections.IEnumerable)Of(Of(shop, "Staff"), "Posts")).Cast<object>().First();
        var worker = (Citizens.CitizenBehaviour)Of(Of(post, "Worker"), "Person");
        Check(worker.HomeBuilding == home && !home.IsOperational, $"their home is {(worker.HomeBuilding != null ? worker.HomeBuilding.name : "gone")}, dark {!home.IsOperational}");
        Time.timeScale = 1;
    }
}
