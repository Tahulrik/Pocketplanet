using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Sends a full military base after Blockzilla, and pictures the tank, the soldiers and the jet in front of and behind it.
public static class MilitaryBaseCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/military-result.txt";
    static readonly List<string> report = new();

    // The command line gives up after 30 seconds, so the result goes to a file.
    public static string Run() => Start(Watch);

    /// <summary>Only the looks: the upgrade menu, the armory on every level and the card.</summary>
    public static string RunLooks() => Start(Look);

    static string Start(Func<Task<string>> check)
    {
        report.Clear();
        if (!Application.isPlaying)
            return "Needs Play mode";
        System.IO.File.Delete(Result);
        _ = Record(check);
        return "started";
    }

    static async Task Record(Func<Task<string>> check)
    {
        string outcome;
        Application.logMessageReceived += Listen;
        try { outcome = await check(); }
        catch (Exception problem) { outcome = "FAILED " + problem; }
        Application.logMessageReceived -= Listen;
        System.IO.File.WriteAllText(Result, outcome + "\n" + string.Join("\n", report));
    }

    static EmergencyStation BuildBase(out LandMap land, out float arc)
    {
        typeof(CitizenStats).Assembly.GetType("Citizens.Jobs.LabourMarket").GetProperty("StaffNeeded", Any).SetValue(null, false);
        var ground = new LandMap(PlanetHost.Active.Planet.Surface.Profile);
        float middle = Enumerable.Range(0, 480).Select(i => i * .1f).OrderByDescending(a => Room(ground, a)).First();
        foreach (var plant in Resources.LoadAll<GameObject>("Buildings").Where(item => item.GetComponent<UtilityPlant>() != null))
            Object.Instantiate(plant, At(middle + (plant.GetComponent<UtilityPlant>().Service == UtilityKind.Power ? -3f : 1.6f)), Quaternion.identity);
        land = ground;
        arc = middle;
        return Object.Instantiate(Resources.LoadAll<GameObject>("Buildings").First(item => item.name == "Special_Building_MilitaryBase"), At(middle), Quaternion.identity).GetComponent<EmergencyStation>();
    }

    static async Task<string> Look()
    {
        var home = BuildBase(out _, out _);
        await Awaitable.WaitForSecondsAsync(1f);
        BringForward(home);
        typeof(EmergencyStation).GetMethod("EnlargeCore", Any).Invoke(home, null);
        typeof(EmergencyStation).GetMethod("EnlargeCore", Any).Invoke(home, null);
        GameHandler.Instance.gamePoints = 50;
        GameHandler.Instance.CameraController.FocusOn(home.transform);
        await Awaitable.WaitForSecondsAsync(1.5f);
        var selection = Object.FindAnyObjectByType<WorldTapSelector>().Selection;
        selection.Select(home.gameObject);
        await Awaitable.WaitForSecondsAsync(1f);
        BringForward(home);
        await Shoot("look-selected");
        var view = Object.FindAnyObjectByType<ArcMenuView>();
        var arch = view.GetType().GetField("arch", Any).GetValue(view);
        var upgrade = ((System.Collections.IEnumerable)arch.GetType().GetField("primary", Any).GetValue(arch)).Cast<object>()
            .First(item => ((ContextAction)item.GetType().GetProperty("Action").GetValue(item)).Label == "Upgrade");
        arch.GetType().GetMethod("Press", Any).Invoke(arch, new[] { upgrade });
        await Awaitable.WaitForSecondsAsync(.6f);
        await Shoot("look-upgrades");
        selection.Clear();
        typeof(CitizenStats).Assembly.GetType("CityInterior").GetMethod("Open", Any).Invoke(null, new object[] { home.gameObject });
        await Awaitable.WaitForSecondsAsync(2f);
        await Shoot("look-inside");
        report.Add("rooms: " + string.Join(", ", home.InteriorRoomNames()));
        return "done";
    }

    static void BringForward(Building building)
    {
        foreach (SurfaceRow row in Enum.GetValues(typeof(SurfaceRow)))
        {
            BuildRowSelection.Active.Select(row);
            if (RowDepthStyle.IsInteractiveObject(building.gameObject))
                return;
        }
    }

    static IEnumerable<string> InteriorRoomNames(this EmergencyStation home) =>
        ((System.Collections.IEnumerable)typeof(Building).GetProperty("InteriorRooms", Any).GetValue(home)).Cast<object>()
            .Select(room => $"{room.GetType().GetProperty("Name", Any)?.GetValue(room)}");

    static async Task<string> Watch()
    {
        var home = BuildBase(out var land, out float arc);
        home.MaxWorkers = 4;
        await Awaitable.WaitForSecondsAsync(1f);
        GameHandler.Instance.CameraController.FocusOn(home.transform);
        await Awaitable.WaitForSecondsAsync(1.5f);
        await Shoot("base");
        typeof(EmergencyStation).GetMethod("EnlargeCore", Any).Invoke(home, null);
        var end = typeof(EmergencyStation).GetMethod("EndModule", Any);
        foreach (string module in new[] { "Garage", "Helipad" })
            end.Invoke(home, new object[] { Enum.Parse(end.GetParameters()[0].ParameterType, module), true });
        await Awaitable.WaitForSecondsAsync(1f);
        await Shoot("equipped");

        float side = land.IsSea(arc + 3.5f) ? -1f : 1f;
        EventHandler.TriggerBlockZilla(EventCategory.Blockzilla, At(arc + side * 3.5f), Resources.Load<GameObject>("Events/Blockzilla"), true);
        await Awaitable.NextFrameAsync();
        var monster = Object.FindAnyObjectByType<BlockZillaBehaviour>();
        await Until("jet off the roof", () => Order("MilitaryJet") == 4000, 15);
        await Awaitable.WaitForSecondsAsync(.3f);
        await Shoot("take-off");
        GameHandler.Instance.CameraController.FocusOn(monster.transform);
        await Until("tank out", () => Machine("MilitaryTank") != null && Machine("MilitaryTank").enabled, 15);
        float started = Time.time;
        float health = monster.Health;
        bool front = false, behind = false;
        int shots = 0;
        float next = Time.time + 1f;
        while (monster != null && monster.Health > 0 && Time.time - started < 25f)
        {
            int order = Order("MilitaryJet");
            bool near = monster != null && Mathf.Abs(ArcOf(Machine("MilitaryJet")) - ArcOf(monster)) < .5f;
            bool first = near && (order == 4000 && !front || order == 0 && !behind);
            front |= near && order == 4000;
            behind |= near && order == 0;
            if (first)
                await Shoot(order == 4000 ? "jet-front" : "jet-behind");
            if (Time.time >= next && shots < 8)
            {
                next = Time.time + 1.5f;
                await Shoot("fight" + shots++);
                report.Add($"{Time.time - started:0.0}s health {monster.Health:0.0} {State()}");
            }
            await Awaitable.NextFrameAsync();
        }
        report.Add($"jet in front {front}, behind {behind}; took {health - monster.Health:0.0} health in {Time.time - started:0}s");
        monster.Health = 0;
        Time.timeScale = 4;
        await Until("everyone home", () => Object.FindObjectsByType<Citizen_PublicServant_Soldier>().All(one => one.inBuilding && one.CurrentAction == null), 90);
        Time.timeScale = 1;
        report.Add(State());
        GameHandler.Instance.CameraController.FocusOn(home.transform);
        await Awaitable.WaitForSecondsAsync(1.5f);
        await Shoot("home");
        return "done";
    }

    static float Room(LandMap land, float arc)
    {
        var surface = PlanetHost.Active.Planet.Surface;
        bool flat = Enum.GetValues(typeof(SurfaceRow)).Cast<SurfaceRow>().All(row => surface.Slopes(row).IsFree(ArcRange.Centered(arc, 2.4f, PlanetHost.Active.Planet.Frame.Circumference)));
        return land.IsSea(arc) || !flat ? 0f : land.Within(arc, 6f).Length;
    }

    static string State() => string.Join(" | ", new[] { "MilitaryTank", "MilitaryJet" }.Select(Machine).Where(m => m != null)
        .Select(m => $"{m.name} {Place(m)} order {m.sortingOrder} shown {m.enabled}")
        .Concat(Object.FindObjectsByType<Citizen_PublicServant_Soldier>().Select(s => $"soldier {Place(s)} inside {s.inBuilding} {s.CurrentAction?.GetType().Name} {s.stats.CurrentStatus}")));

    static SpriteRenderer Machine(string name) => GameObject.Find(name) is { } found ? found.GetComponent<SpriteRenderer>() : null;
    static int Order(string name) => Machine(name) is { } picture ? picture.sortingOrder : -99;
    static float ArcOf(Component thing) => PlanetHost.Active.Planet.Frame.ToCoord(thing.transform.position).Arc;
    static string Place(Component thing) => $"{ArcOf(thing):0.0}/{PlanetHost.Active.Planet.Frame.ToCoord(thing.transform.position).Height:0.00}";
    static Vector3 At(float arc) => PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(arc, 0));

    static void Listen(string message, string trace, LogType kind)
    {
        if (kind is LogType.Exception or LogType.Error)
            report.Add($"ERROR {message} {trace.Split('\n')[0]}");
    }

    static async Task Until(string step, Func<bool> done, float limit)
    {
        float start = Time.time;
        while (!done())
        {
            if (Time.time - start > limit)
                throw new Exception($"STUCK at {step}\n{State()} operational {Object.FindAnyObjectByType<Building_PublicService_MilitaryBase>().IsOperational}");
            await Awaitable.NextFrameAsync();
        }
        report.Add($"{step} after {Time.time - start:0.0}s");
        System.IO.File.WriteAllLines("Temp/military-progress.txt", report);
    }

    static async Task Shoot(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes($"Temp/military-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
