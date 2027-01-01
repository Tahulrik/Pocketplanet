using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// In the Emergency Services level: fills the orbit with four satellites and two stations, and pictures the full Launch menu.
public static class StationLimitCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly List<string> report = new();
    static object city;

    public static string Run()
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        report.Clear();
        System.IO.File.Delete("Temp/station-limit.txt");
        _ = Record();
        return "started";
    }

    static async Task Record()
    {
        Application.logMessageReceived += Listen;
        try { await Watch(); report.Add("DONE"); }
        catch (Exception problem) { report.Add("FAILED " + problem); }
        Application.logMessageReceived -= Listen;
        System.IO.File.WriteAllLines("Temp/station-limit.txt", report);
    }

    static void Listen(string text, string trace, LogType kind)
    {
        if (kind is LogType.Error or LogType.Exception)
            report.Add($"{kind} {text} {trace}");
    }

    static async Task Watch()
    {
        var game = GameHandler.Instance;
        game.AddGamePoints(300);
        var silo = Object.FindAnyObjectByType<Building_PublicService_MissileSilo>();
        typeof(Citizens.CitizenStats).Assembly.GetType("Citizens.Jobs.LabourMarket").GetProperty("StaffNeeded", Any).SetValue(null, false);
        for (float end = Time.time + 20f; !silo.IsOperational && Time.time < end;)
            await Awaitable.NextFrameAsync();
        report.Add($"pad {Call(silo, "TryInstall", SiloPart.RocketPad, game)}");
        Finish(silo);
        report.Add($"bay {Call(silo, "TryUpgradeCore", game)}");
        Finish(silo);
        await Awaitable.WaitForSecondsAsync(.3f);
        report.Add($"missiles {Call(silo, "TryInstall", SiloPart.Missiles, game)}");
        Finish(silo);
        city = typeof(Building).Assembly.GetType("PlanetDistricts").GetProperty("Current", Any).GetValue(null);
        var orbit = Get(city, "Orbit");
        var stations = Get(orbit, "Stations");
        var all = ((System.Collections.IEnumerable)Get(stations, "All")).Cast<object>().ToArray();
        for (int i = 0; i < 5; i++)
        {
            Ready(silo, game);
            report.Add($"satellite {i + 1} launched {Call(orbit, "Launch", silo)}");
            Call(orbit, "Move", 5f);
        }
        for (int i = 0; i < 3; i++)
        {
            Ready(silo, game);
            report.Add($"core {i + 1} launched {Call(orbit, "LaunchPart", silo, StationPart.Core)}, stations {Get(stations, "Count")}");
            Call(orbit, "Move", 9f);
        }
        for (int i = 0; i < 6; i++)
        {
            Ready(silo, game);
            report.Add($"wing {i + 1} launched {Call(orbit, "LaunchPart", silo, StationPart.Habitation)}, wings {string.Join(" + ", all.Select(station => Get(station, "Wings")))}");
            Call(orbit, "Move", 9f);
        }
        Ready(silo, game);
        foreach (var station in all)
            report.Add($"station at {Get(station, "Arc"):0.00}, {Get(station, "Position")}: {Call(station, "Describe")}".Replace("\n", " / "));

        BuildRowSelection.Active.Select(silo.GetComponent<RowDepthStyle>().Row);
        game.CameraController.FocusOn(silo.transform);
        await Awaitable.WaitForSecondsAsync(2f);
        Object.FindAnyObjectByType<WorldTapSelector>().Selection.Select(silo.gameObject);
        await Awaitable.WaitForSecondsAsync(1f);
        Press("Launch");
        await Awaitable.WaitForSecondsAsync(1f);
        await Shoot("menu");
        report.Add("launch menu " + string.Join(", ", new BuildingActionProvider().ActionsFor(silo.gameObject).First(action => action.Label == "Launch")
            .Children.Select(action => $"{action.Label} [{action.Detail}] {action.IsAvailable}")));
        report.Add("info " + ((string)typeof(BuildingActionProvider).GetMethod("Describe", Any).Invoke(null, new object[] { silo })).Replace("\n", " / "));
        Press("Find station");
        await Awaitable.WaitForSecondsAsync(2.5f);
        await Shoot("found-first");
        var first = Get(Get(stations, "Shown"), "Arc");
        Call(stations, "ShowNext");
        Call(city, "FaceStation");
        await Awaitable.WaitForSecondsAsync(2.5f);
        await Shoot("found-second");
        report.Add($"find station turns from {first:0.00} to {Get(Get(stations, "Shown"), "Arc"):0.00}");
    }

    static void Press(string text)
    {
        var button = Object.FindObjectsByType<Button>().FirstOrDefault(option => option.isActiveAndEnabled && option.interactable
            && option.GetComponentsInChildren<Text>().Any(label => label.text.StartsWith(text)));
        report.Add($"button {text} {(button != null ? "pressed" : "missing")}");
        button?.onClick.Invoke();
    }

    static void Ready(Building silo, GameHandler game)
    {
        Call(silo, "TryBuildRocket", game);
        Call(Get(silo, "Pads"), "Advance", RocketYard.BuildSeconds);
    }

    static void Finish(Building silo) => Call(Get(silo, "Work"), "End", true);
    static object Get(object target, string name) => target.GetType().GetProperty(name, Any).GetValue(target);
    static object Call(object target, string name, params object[] arguments) => target.GetType().GetMethod(name, Any).Invoke(target, arguments);

    static async Task Shoot(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes($"Temp/station-limit-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
