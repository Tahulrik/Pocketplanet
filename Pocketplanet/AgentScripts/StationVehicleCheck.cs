using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Gives a hospital a garage and a helipad, and follows both to patients near and far.
public static class StationVehicleCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly List<string> report = new();
    static float arc;

    // The command line gives up after 30 seconds, so the result goes to a file.
    public static string Run()
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        System.IO.File.Delete(Result);
        _ = Pulse();
        _ = Record();
        return "started";
    }

    const string Result = "Temp/station-vehicles-result.txt";

    // Tells the shell script that this Play session is still the one it started.
    static bool crewsOnly;

    /// <summary>Only the police and fire crews, without the ambulances.</summary>
    public static string RunCrews()
    {
        crewsOnly = true;
        return Run();
    }

    static async Task Pulse()
    {
        while (Application.isPlaying)
        {
            System.IO.File.WriteAllText(Result.Replace("result", "pulse"), $"{DateTime.Now:HH:mm:ss} game time {Time.time:0} scale {Time.timeScale} | {string.Join(" | ", report)}");
            await Task.Delay(1000);
        }
    }

    static async Task Record()
    {
        string outcome;
        try { outcome = await Watch(); }
        catch (Exception problem) { outcome = "FAILED " + problem; }
        System.IO.File.WriteAllText(Result, outcome);
    }

    static async Task<string> Watch()
    {
        typeof(CitizenStats).Assembly.GetType("Citizens.Jobs.LabourMarket").GetProperty("StaffNeeded", Any).SetValue(null, false);
        Application.logMessageReceived += Listen;
        var land = new LandMap(PlanetHost.Active.Planet.Surface.Profile);
        var home = PlanetHost.Active.Planet.Frame.ToCoord(Object.FindObjectsByType<Building_Normal_Residence>().First().transform.position).Arc;
        arc = Enumerable.Range(0, 480).Select(i => i * .1f).First(a => !land.IsSea(a) && !land.SameLand(a, home) && land.Within(a, 4.4f).Length > 8f);
        float overseas = Enumerable.Range(0, 480).Select(i => i * .1f).First(a => !land.IsSea(a) && !land.SameLand(a, home) && !land.SameLand(a, arc));
        var hospital = Build("Special_Building_Hospital_White", arc);
        hospital.MaxWorkers = 2;
        await Awaitable.WaitForSecondsAsync(1f);
        typeof(EmergencyStation).GetMethod("EnlargeCore", Any).Invoke(hospital, null);
        typeof(EmergencyStation).GetMethod("EnlargeCore", Any).Invoke(hospital, null);
        GameHandler.Instance.CameraController.FocusOn(hospital.transform);
        GameHandler.Instance.gamePoints = 50;
        await Awaitable.WaitForSecondsAsync(2f);
        Object.FindAnyObjectByType<WorldTapSelector>().Selection.Select(hospital.gameObject);
        await Awaitable.WaitForSecondsAsync(1f);
        Press("primary", "Upgrade");
        await Awaitable.WaitForSecondsAsync(.5f);
        await Shoot("menu");
        Press("secondary", "Helipad");
        await Awaitable.WaitForSecondsAsync(.5f);
        await Shoot("question");
        Object.FindAnyObjectByType<WorldTapSelector>().Selection.Clear();
        Time.timeScale = 4;
        if (!crewsOnly)
            await Ambulances(hospital, overseas);
        Time.timeScale = 1;
        var police = Equipped("Special_Building_Politi", arc - 1.4f);
        var fire = Equipped("Special_Building_BrandStation", arc + 1.4f);
        await Awaitable.WaitForSecondsAsync(1f);
        await Shoot("all");
        BuildRowSelection.Active.PushBack();
        await Awaitable.WaitForSecondsAsync(2f);
        await Shoot("layer");
        BuildRowSelection.Active.PushForward();
        var robber = (CitizenBehaviour)typeof(Building_Normal_Residence).GetMethod("SpawnRobber", Any).Invoke(Object.FindObjectsByType<Building_Normal_Residence>().First(), null);
        await Awaitable.NextFrameAsync();
        robber.transform.position = At(land.Shore(arc - 4f));
        robber.CurrentAction = new WaitAction(robber, robber.gameObject, 9999);
        robber.committedCrime = true;
        await Until("robber fetched by car", () => Count(police) == 1);
        var shop = Object.Instantiate(Resources.LoadAll<GameObject>("Buildings").First(item => item.name == "Building_Normal_Store_Donut"), At(land.Shore(arc + 3.4f)), Quaternion.identity).GetComponent<Building>();
        await Awaitable.WaitForSecondsAsync(.5f);
        shop.StartFire();
        await Until("fire crew at work", () => Object.FindObjectsByType<Citizen_PublicServant_FireFighter>().Any(one => !one.inBuilding && one.CurrentSubState == SubState.ExecutingAction), 40);
        GameHandler.Instance.CameraController.FocusOn(shop.transform);
        await Awaitable.WaitForSecondsAsync(1f);
        await Shoot("fire");
        await Until("fire out", () => !shop.IsOnFire);
        await Until("all vehicles home", () => Vehicles().All(v => (bool)Get(v, "IsFree")));
        if (crewsOnly)
            return string.Join(" | ", report);
        var last = Patient(overseas);
        await Until("last patient on board", () => last.inBuilding);
        await Until("over the sea", () => land.IsSea(PlanetHost.Active.Planet.Frame.ToCoord(last.transform.position).Arc));
        hospital.Kill();
        await Until("last patient set down", () => !last.inBuilding, 30);
        float down = PlanetHost.Active.Planet.Frame.ToCoord(last.transform.position).Arc;
        report.Add($"after demolition: on land {!land.IsSea(down)}, height {Height(last):0.00}, visible {last.transform.GetChild(0).gameObject.activeSelf}, vehicles left {Vehicles().Count()}");
        Application.logMessageReceived -= Listen;
        return string.Join(" | ", report);
    }

    static async Task Ambulances(EmergencyStation hospital, float overseas)
    {
        foreach (string module in new[] { "Garage", "Helipad" })
        {
            GameHandler.Instance.gamePoints = 50;
            var add = typeof(EmergencyStation).GetMethod("TryAddModule", Any);
            bool paid = (bool)add.Invoke(hospital, new object[] { Enum.Parse(add.GetParameters()[0].ParameterType, module), GameHandler.Instance });
            await Until($"{module} (paid {paid}, points {GameHandler.Instance.gamePoints})", () => (int)Get(Get(hospital, "Fleet"), "Count") == (module == "Garage" ? 1 : 2));
        }
        Time.timeScale = 1;
        await Awaitable.WaitForSecondsAsync(2f);
        await Shoot("home");
        var near = Patient(arc + 4f);
        await Until("car out", () => Riding(near.HomeBuilding, false), 20);
        await Awaitable.WaitForSecondsAsync(.35f);
        await Shoot("car");
        await Until("near patient in bed", () => Count(hospital) == 1);
        await Until("near patient released", () => Count(hospital) == 0);
        var far = Patient(overseas);
        await Until("helicopter out", () => Riding(null, true), 20);
        await Awaitable.WaitForSecondsAsync(.25f);
        await Shoot("helicopter");
        await Until("far patient on board", () => far.inBuilding);
        await Until("far patient in bed", () => Count(hospital) == 1);
        report.Add($"far patient {far.stats.CurrentStatus}, height {Height(far):0.00}");
        await Until("far patient released", () => Count(hospital) == 0);
        await Until("helicopter on its pad", () => !Vehicles().Any(v => (bool)Get(v, "IsMoving")) && Vehicles().All(v => (bool)Get(v, "IsFree")));
    }

    static void Listen(string message, string trace, LogType kind)
    {
        if (kind is LogType.Exception or LogType.Error)
            report.Add($"ERROR {message} {trace.Split('\n')[0]}");
    }

    static CitizenBehaviour Patient(float at)
    {
        var person = WorldObjects.People.OfType<Citizen_Civilian>().First();
        person.CurrentAction?.StopAction();
        person.SetPersonActive(true);
        person.inBuilding = false;
        person.transform.position = At(at);
        person.CurrentAction = new WaitAction(person, person.gameObject, 9999);
        person.stats.TakeDamage(80);
        return person;
    }

    static string State()
    {
        var frame = PlanetHost.Active.Planet.Frame;
        var lines = Vehicles().Cast<Component>().Select(v => $"{v.name} at {frame.ToCoord(v.transform.position).Arc:0.00}/{Height(v):0.00} moving {Get(v, "IsMoving")} free {Get(v, "IsFree")} exit {Get(v, "ExitArc")}").ToList();
        lines.AddRange(WorldObjects.People.Where(p => p != null).Select(p => $"{p.GetType().Name} at {frame.ToCoord(p.transform.position).Arc:0.00}/{Height(p):0.00} {p.stats.CurrentStatus} {p.stats.Health} in {p.inBuilding} action {p.CurrentAction} stage {(p.CurrentAction == null ? null : p.CurrentAction.GetType().GetField("stage", Any)?.GetValue(p.CurrentAction))} riding {Get(p, "Travel") is { } t && (bool)Get(t, "Riding")} stunned {p.isStunned}"));
        lines.AddRange(Object.FindObjectsByType<EmergencyStation>().Select(b => $"{b.name} at {frame.ToCoord(b.transform.position).Arc:0.00} health {b.Health} fire {b.IsOnFire} operational {b.IsOperational} beds {(Guests(b) == null ? "-" : $"{Count(b)}/{Places(b)}")}"));
        return string.Join("\n", lines);
    }

    static EmergencyStation Equipped(string name, float at)
    {
        var station = Build(name, at);
        typeof(EmergencyStation).GetMethod("EnlargeCore", Any).Invoke(station, null);
        var end = typeof(EmergencyStation).GetMethod("EndModule", Any);
        foreach (string module in new[] { "Garage", "Helipad" })
            end.Invoke(station, new object[] { Enum.Parse(end.GetParameters()[0].ParameterType, module), true });
        return station;
    }

    static void Press(string ring, string label)
    {
        var view = Object.FindAnyObjectByType<ArcMenuView>();
        var arch = view.GetType().GetField("arch", Any).GetValue(view);
        var button = ((System.Collections.IEnumerable)arch.GetType().GetField(ring, Any).GetValue(arch)).Cast<object>().First(item =>
            ((ContextAction)item.GetType().GetProperty("Action").GetValue(item)).Label == label);
        arch.GetType().GetMethod("Press", Any).Invoke(arch, new[] { button });
    }

    static IEnumerable<object> Vehicles() => Object.FindObjectsByType(typeof(CitizenStats).Assembly.GetType("Citizens.Vehicle")).Cast<object>();
    static bool Riding(Building _, bool flies) => Vehicles().Any(v => (bool)Get(v, "IsMoving") && (bool)Get(Get(v, "Model"), "Flies") == flies);
    static object Get(object target, string name)
    {
        for (var type = target.GetType(); type != null; type = type.BaseType)
            if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property)
                return property.GetValue(target);
        return null;
    }
    static float Height(Component thing) => PlanetHost.Active.Planet.Frame.ToCoord(thing.transform.position).Height;

    static async Task Until(string step, Func<bool> done, float limit = 90)
    {
        float start = Time.time;
        float realStart = Time.realtimeSinceStartup;
        while (!done())
        {
            if (Time.time - start > limit || Time.realtimeSinceStartup - realStart > limit + 30)
                throw new Exception(string.Join(" | ", report) + $" | STUCK at {step}\n{State()}");
            await Awaitable.NextFrameAsync();
        }
        report.Add($"{step} after {Time.time - start:0}s");
    }

    static bool AtWork(EmergencyStation station)
    {
        var staff = typeof(Building).GetProperty("Staff", Any).GetValue(station);
        return staff != null && (bool)staff.GetType().GetProperty("AnyoneAtWork", Any).GetValue(staff);
    }

    static EmergencyStation Build(string name, float at) => Object.Instantiate(
        Resources.LoadAll<GameObject>("Buildings").First(item => item.name == name), At(at), Quaternion.identity).GetComponent<EmergencyStation>();

    static Vector3 At(float at) => PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(at, 0));
    static object Guests(EmergencyStation station) => typeof(EmergencyStation).GetProperty("Guests", Any).GetValue(station);
    static int Count(EmergencyStation station) => (int)Guests(station).GetType().GetProperty("Count", Any).GetValue(Guests(station));
    static int Places(EmergencyStation station) => (int)Guests(station).GetType().GetProperty("Places", Any).GetValue(Guests(station));

    static IEnumerable<object> Rooms(EmergencyStation station) =>
        ((System.Collections.IEnumerable)typeof(Building).GetProperty("InteriorRooms", Any).GetValue(station)).Cast<object>();

    static async Task Shoot(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes($"Temp/station-vehicles-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
