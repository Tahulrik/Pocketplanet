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

// In the Emergency Services level: builds both stations with every wing, and follows their crews, patients, laser and power.
public static class StationSaveCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly List<string> report = new();
    static object city;

    public static string Run()
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        report.Clear();
        System.IO.File.Delete("Temp/station-save.txt");
        _ = Record();
        return "started";
    }

    static async Task Record()
    {
        Application.logMessageReceived += Listen;
        try { await Watch(); report.Add("DONE"); }
        catch (Exception problem) { report.Add("FAILED " + problem); }
        Application.logMessageReceived -= Listen;
        System.IO.File.WriteAllLines("Temp/station-save.txt", report);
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
        for (float end = Time.time + 60f; !silo.IsOperational && Time.time < end;)
            await Awaitable.NextFrameAsync();
        Note($"silo works {silo.IsOperational}, pad {Call(silo, "TryInstall", SiloPart.RocketPad, game)}");
        Finish(silo);
        Call(silo, "TryUpgradeCore", game);
        Finish(silo);
        Note($"second pad {Call(silo, "TryInstall", SiloPart.RocketPad, game)}");
        Finish(silo);
        Note($"plane {Call(silo, "TryFitSpaceplane", game)}");
        Finish(silo);
        city = typeof(Building).Assembly.GetType("PlanetDistricts").GetProperty("Current", Any).GetValue(null);
        var orbit = Get(city, "Orbit");
        var all = ((System.Collections.IEnumerable)Get(Get(orbit, "Stations"), "All")).Cast<object>().ToArray();
        foreach (var part in new[] { StationPart.Core, StationPart.Habitation, StationPart.Laser, StationPart.Laboratory })
            Send(orbit, silo, game, part);
        Time.timeScale = 12f;
        await Until(() => (bool)Get(all[0], "IsStaffed"), 400f, "staffed");
        float laser = Time.time + 30f;
        await Until(() => Time.time > laser, 60f, "some charge");
        Time.timeScale = 1f;
        Note("before " + State(all[0]));
        int people = Object.FindObjectsByType<Citizens.Citizen_Civilian>().Length;
        var assembly = typeof(Building).Assembly;
        object New(string type, params object[] with) => Activator.CreateInstance(assembly.GetType(type), Any, null, with, null);
        var saved = Call(New("Saving.CityArchive", game), "Collect");
        string path = System.IO.Path.GetFullPath("Temp/station-save/city.json");
        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
        var file = New("Saving.CityFile", path);
        Call(file, "Write", saved);
        var trial = assembly.GetType("Saving.SaveLocation").GetProperty("Trial", Any);
        trial.SetValue(null, file);
        await UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Main");
        var loading = assembly.GetType("Saving.CitySaver").GetProperty("IsLoading", Any);
        await Until(() => !(bool)loading.GetValue(null), 60f, "loaded");
        await Awaitable.NextFrameAsync();
        city = assembly.GetType("PlanetDistricts").GetProperty("Current", Any).GetValue(null);
        orbit = Get(city, "Orbit");
        var station = ((System.Collections.IEnumerable)Get(Get(orbit, "Stations"), "All")).Cast<object>().First();
        Note($"after, people {people} then {Object.FindObjectsByType<Citizens.Citizen_Civilian>().Length}: " + State(station));
        silo = Object.FindAnyObjectByType<Building_PublicService_MissileSilo>();
        Time.timeScale = 12f;
        float later = Time.time + 300f;
        for (float next = 0; Time.time < later; await Awaitable.NextFrameAsync())
            if (Time.time > next)
            {
                next = Time.time + 60f;
                Note($"posts {Get(silo, "Posts")} people {Object.FindObjectsByType<Citizens.Citizen_Civilian>().Length} · {State(station)}");
            }
        assembly.GetType("Saving.CitySaver").GetMethod("Stop", Any).Invoke(null, new object[] { "the check is over" });
        trial.SetValue(null, null);
    }

    static void Note(string text)
    {
        report.Add($"{Time.time:0} s: {text.Replace("\n", " / ")}");
        System.IO.File.WriteAllLines("Temp/station-save.txt", report);
    }

    static string State(object station) => (string)Call(station, "Describe");

    static async Task Until(Func<bool> happened, float seconds, string what)
    {
        float begun = Time.time;
        while (!happened() && Time.time < begun + seconds)
            await Awaitable.NextFrameAsync();
        Note($"{what}: {happened()} after {Time.time - begun:0} s");
    }

    static void Send(object orbit, Building silo, GameHandler game, StationPart part, object station = null)
    {
        Ready(silo, game);
        Note($"{part} launched {Call(orbit, "LaunchPart", silo, part)}");
        Call(orbit, "Move", 9f);
        Call(orbit, "Move", 1f);
    }

    static void CameraOn(object station) => GameHandler.Instance.CameraController.FocusOn((Vector2)Get(station, "Position"));

    static async Task Picture(string name, object station)
    {
        Time.timeScale = 1f;
        CameraOn(station);
        await Awaitable.WaitForSecondsAsync(2.5f);
        await Shoot(name);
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
        System.IO.File.WriteAllBytes($"Temp/station-save-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
