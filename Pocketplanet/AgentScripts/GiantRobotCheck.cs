using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Lets the giant robot arrive, fight Blockzilla and go home, and pictures it on the way.
public static class GiantRobotCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/robot-result.txt";
    static readonly List<string> report = new();
    static readonly Assembly Game = typeof(Building).Assembly;

    // The command line gives up after 30 seconds, so the result goes to a file.
    public static string Run() => Start(Watch);

    /// <summary>The card in god mode, the menu of the hangar and its rooms.</summary>
    public static string RunMenus() => Start(Look);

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
        Time.timeScale = 1;
        System.IO.File.WriteAllText(Result, outcome + "\n" + string.Join("\n", report));
    }

    static void Listen(string message, string trace, LogType kind)
    {
        if (kind is LogType.Exception or LogType.Error)
            report.Add($"ERROR {message} {trace.Split('\n')[0]}");
    }

    static async Task<Building> Arrive(bool pictured)
    {
        report.Add("arrived: " + Game.GetType("BuildingArrival").GetMethod("TryArrive", Any)
            .Invoke(null, new[] { Field(Game.GetType("ArrivalGroup"), "Robot") }));
        var hangar = Object.FindAnyObjectByType<RobotHangar>();
        var notice = Object.FindAnyObjectByType(Game.GetType("ArrivalNotice"));
        await Awaitable.WaitForSecondsAsync(.5f);
        if (pictured)
            await Shoot("0notice");
        notice.GetType().GetMethod("Visit", Any).Invoke(notice, null);
        await Awaitable.WaitForSecondsAsync(2f);
        if (pictured)
            await Shoot("1rising");
        await Awaitable.WaitForSecondsAsync(6f);
        return hangar;
    }

    static async Task<string> Watch()
    {
        var hangar = await Arrive(true);
        await Shoot("2asleep");
        float arc = ArcOf(hangar);
        ShineOn(hangar.transform.position);
        EventHandler.TriggerBlockZilla(EventCategory.Blockzilla, PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(arc + 4f, 0)),
            Resources.Load<GameObject>("Events/Blockzilla"), true);
        await Awaitable.NextFrameAsync();
        var monster = Object.FindAnyObjectByType<BlockZillaBehaviour>();
        await Until("awake", () => Robot != null, 15);
        await Awaitable.WaitForSecondsAsync(.9f);
        await Shoot("3waking");
        await Awaitable.WaitForSecondsAsync(.9f);
        await Shoot("4takeoff");
        GameHandler.Instance.CameraController.Follow(Robot.transform);
        await Awaitable.WaitForSecondsAsync(.9f);
        await Shoot("5flying");
        await Until("fighting", () => Standing, 20);
        GameHandler.Instance.CameraController.Follow(monster.transform);
        float started = Time.time;
        var seen = new HashSet<string>();
        int shots = 0;
        float health = monster.Health;
        while (monster != null && monster.Health > 0 && Time.time - started < 60f)
        {
            if (Robot == null || Field(Robot, "duel") is not { } duel)
            {
                await Awaitable.NextFrameAsync();
                continue;
            }
            float age = (float)Field(duel, "age");
            float lands = (float)Property(Field(duel, "blow"), "Lands");
            string moment = $"{Array.IndexOf((Array)Field(Field(duel, "blow").GetType(), "All"), Field(duel, "blow"))}-{(age < lands - .15f ? "a" : age < lands + .1f ? "b" : "c")}";
            if (age > .3f && age < lands + .45f && seen.Add(moment) && shots++ < 14)
                await Shoot("6blow" + moment);
            if (monster != null && monster.Health < health - .01f)
            {
                health = monster.Health;
                report.Add($"{Time.time - started:0.0}s monster {health:0} robot {Property(Property(hangar, "Robot"), "Health"):0}");
            }
            await Awaitable.NextFrameAsync();
        }
        report.Add($"fight took {Time.time - started:0.0}s");
        if (Robot != null)
        {
            GameHandler.Instance.CameraController.Follow(Robot.transform);
            await Awaitable.WaitForSecondsAsync(1.5f);
            await Shoot("7leaving");
        }
        await Until("home", () => Robot == null, 40);
        GameHandler.Instance.CameraController.FocusOn(hangar.transform);
        await Awaitable.WaitForSecondsAsync(1.5f);
        await Shoot("8home");
        if (monster != null)
            Object.Destroy(monster.gameObject);
        EventHandler.TriggerBlockZilla(EventCategory.Blockzilla, PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(arc - 3f, 0)),
            Resources.Load<GameObject>("Events/Blockzilla"), true);
        Property(hangar, "Robot").GetType().GetMethod("Restore", Any).Invoke(Property(hangar, "Robot"), new object[] { 1000f });
        await Until("fighting again", () => Standing, 25);
        GameHandler.Instance.CameraController.FocusOn(Robot.transform);
        await Awaitable.WaitForSecondsAsync(1f);
        Robot.GetType().GetMethod("TakeHit", Any).Invoke(Robot, new object[] { 1000f });
        await Awaitable.WaitForSecondsAsync(2f);
        await Shoot("9fallen");
        await Until("home after the fall", () => Robot == null, 40);
        return "done";
    }

    static void ShineOn(Vector2 place)
    {
        var sun = GameObject.Find("Sun").transform;
        sun.parent.RotateAround(Vector3.zero, Vector3.forward, Vector2.SignedAngle(sun.position, place));
    }

    static async Task<string> Look()
    {
        var hangar = await Arrive(false);
        var selection = Object.FindAnyObjectByType<WorldTapSelector>().Selection;
        selection.Select(hangar.gameObject);
        await Awaitable.WaitForSecondsAsync(1f);
        await Shoot("m1selected");
        selection.Clear();
        await Awaitable.WaitForSecondsAsync(.5f);
        report.Add(Property(hangar, "Workplace") + " " + Game.GetType("CityInterior").GetMethod("Open", Any).Invoke(null, new object[] { hangar.gameObject }));
        await Awaitable.WaitForSecondsAsync(2f);
        await Shoot("m2inside");
        return "done";
    }

    static Component Robot => (Component)Object.FindAnyObjectByType(Game.GetType("Military.GiantRobot"));
    static bool Standing => Robot is { } robot && (bool)Property(robot, "IsStanding");
    static object Field(object target, string name) => (target as Type ?? target.GetType()).GetField(name, Any).GetValue(target is Type ? null : target);
    static object Property(object target, string name) => target.GetType().GetProperty(name, Any).GetValue(target);
    static float ArcOf(Component thing) => PlanetHost.Active.Planet.Frame.ToCoord(thing.transform.position).Arc;

    static async Task Until(string step, Func<bool> done, float limit)
    {
        float start = Time.time;
        while (!done())
        {
            if (Time.time - start > limit)
                throw new Exception($"STUCK at {step}");
            await Awaitable.NextFrameAsync();
        }
        report.Add($"{step} after {Time.time - start:0.0}s");
    }

    static async Task Shoot(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes($"Temp/robot-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
