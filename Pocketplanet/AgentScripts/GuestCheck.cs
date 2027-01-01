using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using UnityEngine;
using Object = UnityEngine.Object;

// Lets every attraction and the clean factory arrive, takes the theme park through its levels, lets each guest come, and saves pictures.
public static class GuestCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/guest-result.txt";
    static readonly Assembly Game = typeof(Building).Assembly;
    static readonly List<string> report = new();

    public static string Run()
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        report.Clear();
        System.IO.File.Delete(Result);
        _ = Record(Watch);
        return "started";
    }

    public static string Guests()
    {
        report.Clear();
        System.IO.File.Delete(Result);
        _ = Record(Invite);
        return "started";
    }

    static async Task Record(Func<Task> watch)
    {
        Application.logMessageReceived += Listen;
        try { await watch(); report.Add("done"); }
        catch (Exception problem) { report.Add("FAILED " + problem); }
        Application.logMessageReceived -= Listen;
        System.IO.File.WriteAllText(Result, string.Join("\n", report));
    }

    static void Listen(string message, string trace, LogType kind)
    {
        if (kind is LogType.Exception or LogType.Error)
            report.Add($"ERROR {message} {string.Join(" | ", trace.Split('\n').Take(3))}");
    }

    static object Call(string type, string method, params object[] with) => Game.GetType(type).GetMethod(method, Any).Invoke(null, with);

    static async Task Watch()
    {
        foreach (string name in new[] { "Attractions", "CleanFactories" })
        {
            var group = Game.GetType("ArrivalGroup").GetField(name, Any).GetValue(null);
            for (int i = 0; i < (name == "Attractions" ? 5 : 1); i++)
                if (Object.FindAnyObjectByType<Resort>() == null)
                    await Arrive(group);
                else
                    Call("BuildingArrival", "TryArrive", group);
        }
        if (Object.FindAnyObjectByType<ThemePark>() is { } park)
            await Raise(park);
        await Invite();
    }

    static async Task Arrive(object group)
    {
        var before = Object.FindObjectsByType<Building>();
        Call("BuildingArrival", "TryArrive", group);
        var building = Object.FindObjectsByType<Building>().Except(before).FirstOrDefault();
        if (building == null)
        {
            report.Add("nothing arrived");
            return;
        }
        var notice = Object.FindAnyObjectByType(Game.GetType("ArrivalNotice"));
        await Awaitable.WaitForSecondsAsync(.3f);
        notice.GetType().GetMethod("Visit", Any).Invoke(notice, null);
        ShineOn(building.transform.position);
        await Awaitable.WaitForSecondsAsync(6f);
        string name = building.name.Replace("(Clone)", "");
        await Shoot(name);
        report.Add($"{name} works {building.IsOperational}, rooms {((System.Collections.ICollection)typeof(Building).GetProperty("InteriorRooms", Any).GetValue(building)).Count}, opens {Call("HouseInterior", "Supports", building)}");
    }

    static async Task Raise(ThemePark park)
    {
        foreach (int level in new[] { 2, 3 })
        {
            typeof(ThemePark).GetInterface("Buildings.IGrows").GetMethod("Grow", Any).Invoke(park, null);
            await GoTo(park);
            await Shoot("ThemePark-level" + level);
        }
    }

    static async Task GoTo(Component target)
    {
        ShineOn(target.transform.position);
        Call("ArrivalNotice", "Show", target, "Check", "Check");
        await Awaitable.NextFrameAsync();
        foreach (var notice in Object.FindObjectsByType(Game.GetType("ArrivalNotice")))
            notice.GetType().GetMethod("Visit", Any).Invoke(notice, null);
        await Awaitable.WaitForSecondsAsync(7f);
    }

    static async Task Invite()
    {
        var resort = Object.FindAnyObjectByType<Resort>();
        if (resort == null)
        {
            report.Add("no resort in this town");
            return;
        }
        var game = Object.FindAnyObjectByType<GameHandler>();
        game.gamePoints = 200;
        for (int i = 0; i < 2; i++)
            typeof(Resort).GetMethod("Rise", Any).Invoke(resort, null);
        await Awaitable.WaitForSecondsAsync(.5f);
        var suites = typeof(Resort).GetProperty("Suites", Any).GetValue(resort);
        var rooms = ((System.Collections.IEnumerable)typeof(Building).GetProperty("InteriorRooms", Any).GetValue(resort)).Cast<object>().ToList();
        int made = rooms.Count(room => (bool)suites.GetType().GetMethod("TryConvert", Any).Invoke(suites, new[] { room, game }));
        report.Add($"suites started {made} of {rooms.Count} rooms, points left {game.gamePoints}");
        Time.timeScale = 20f;
        await Awaitable.WaitForSecondsAsync(75f);
        Time.timeScale = 1f;
        var all = ((System.Collections.IEnumerable)suites.GetType().GetProperty("All", Any).GetValue(suites)).Cast<object>().ToList();
        report.Add("suites free: " + all.Count(suite => (bool)suite.GetType().GetProperty("IsFree", Any).GetValue(suite)));
        for (int i = 0; i < 2; i++)
        {
            report.Add("guest came: " + Call("GuestArrival", "TryArrive"));
            await Awaitable.WaitForSecondsAsync(1f);
        }
        ShineOn(resort.transform.position);
        foreach (var notice in Object.FindObjectsByType(Game.GetType("ArrivalNotice")))
            notice.GetType().GetMethod("Visit", Any).Invoke(notice, null);
        await Awaitable.WaitForSecondsAsync(3f);
        await Shoot("arrived");
        for (int round = 0; round < 4; round++)
        {
            Time.timeScale = 12f;
            await Awaitable.WaitForSecondsAsync(60f);
            Time.timeScale = 1f;
            foreach (var guest in Object.FindObjectsByType<Citizen_Guest>())
                report.Add($"{round}: {guest.name} {Describe(guest)}");
            await Awaitable.WaitForSecondsAsync(.5f);
            await Shoot("round" + round);
        }
    }

    static string Describe(object guest) => string.Join(", ", new[] { "secondsLeft", "IsStaying", "CurrentAction" }
        .Select(name => name + " " + Member(guest, name)));

    static object Member(object from, string name)
    {
        for (var type = from.GetType(); type != null; type = type.BaseType)
        {
            if (type.GetField(name, Any | BindingFlags.DeclaredOnly) is { } field)
                return field.GetValue(from);
            if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property)
                return property.GetValue(from);
        }
        return "?";
    }

    static void ShineOn(Vector2 place)
    {
        var sun = GameObject.Find("Sun").transform;
        sun.parent.RotateAround(Vector3.zero, Vector3.forward, Vector2.SignedAngle(sun.position, place));
    }

    static async Task Shoot(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes($"Temp/guest-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
