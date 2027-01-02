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
public static class StationCrewCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly List<string> report = new();
    static object city;

    public static string Run()
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        report.Clear();
        System.IO.File.Delete("Temp/station-crew.txt");
        _ = Record();
        return "started";
    }

    static async Task Record()
    {
        Application.logMessageReceived += Listen;
        try { await Watch(); report.Add("DONE"); }
        catch (Exception problem) { report.Add("FAILED " + problem); }
        Application.logMessageReceived -= Listen;
        System.IO.File.WriteAllLines("Temp/station-crew.txt", report);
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
        foreach (var part in new[] { StationPart.Core, StationPart.Habitation, StationPart.Laser, StationPart.MedicalBay, StationPart.SolarPanels })
            Send(orbit, silo, game, part);
        foreach (var person in Object.FindObjectsByType<Citizens.Citizen_Civilian>())
            Call(person.mood, "Suffer", 20);
        Note($"posts {Get(silo, "Posts")}");
        Time.timeScale = 12f;
        await Until(() => (bool)Get(all[0], "IsStaffed"), 400f, "first station staffed");
        Note(State(all[0]));
        await Picture("crewed", all[0]);
        Time.timeScale = 12f;
        await Until(() => State(all[0]).Contains("bay: 1") || State(all[0]).Contains("bay: 2"), 400f, "patient in bed");
        await Picture("patient", all[0]);
        Time.timeScale = 12f;
        await Until(() => State(all[0]).Contains("Laser ready\n") || State(all[0]).EndsWith("Laser ready"), 200f, "laser ready");
        Time.timeScale = 1f;
        var meteors = Object.FindAnyObjectByType<MeteorHandler>();
        meteors.SpawnMeteor(silo.transform.position);
        CameraOn(all[0]);
        await Until(() => GameObject.Find("Laser beam") != null, 20f, "laser fires");
        await Shoot("laser");
        Note($"missiles in the air {Object.FindObjectsByType<MissileBehaviour>().Length} · {State(all[0])}");
        var grid = Object.FindAnyObjectByType<PlanetUtilities>();
        var plants = Object.FindObjectsByType<UtilityPlant>().Where(plant => plant.Service == UtilityKind.Power).ToArray();
        foreach (var plant in plants)
            plant.enabled = false;
        foreach (var plant in plants)
            grid.Unregister(plant);
        Note($"without a plant: power {grid.HasPower(silo.transform.position)}, backup {grid.OnBackup}, laboratories {Get(Get(orbit, "Stations"), "Laboratories")}");
        foreach (var part in new[] { StationPart.Core, StationPart.Laboratory, StationPart.Garden, StationPart.Shield, StationPart.Laboratory })
            Send(orbit, silo, game, part, all[1]);
        Time.timeScale = 12f;
        await Until(() => (int)Get(silo, "Posts") == 4, 20f, "four posts");
        await Until(() => (bool)Get(all[1], "IsStaffed"), 500f, "second station staffed");
        Note($"first {State(all[0])} -- second {State(all[1])}");
        await Picture("second", all[1]);
        Time.timeScale = 12f;
        float later = Time.time + 420f;
        for (float next = 0; Time.time < later; await Awaitable.NextFrameAsync())
            if (Time.time > next)
            {
                next = Time.time + 60f;
                Note($"staffed {Get(all[0], "IsStaffed")} {Get(all[1], "IsStaffed")} · {State(all[0])} -- {State(all[1])} · {((string)Call(silo, "DescribePlanes")).Replace("\n", " / ")}");
            }
        for (int i = 0; i < 5; i++)
            Call(orbit, "Intercept", Get(all[0], "Position"), Get(all[0], "Position"), .1f);
        Note($"first exists {Get(all[0], "Exists")}, second staffed {Get(all[1], "IsStaffed")}");
        await Awaitable.WaitForSecondsAsync(8f);
        Note($"posts {Get(silo, "Posts")}, second staffed {Get(all[1], "IsStaffed")}, laboratories {Get(Get(orbit, "Stations"), "Laboratories")}");
        Note("people " + string.Join(", ", Object.FindObjectsByType<Citizens.Citizen_Civilian>().Select(person => $"{person.name} {person.stats.CurrentStatus}")));
        Time.timeScale = 1f;
        Ready(silo, game);
        BuildRowSelection.Active.Select(silo.GetComponent<RowDepthStyle>().Row);
        game.CameraController.FocusOn(silo.transform);
        await Awaitable.WaitForSecondsAsync(2f);
        Object.FindAnyObjectByType<WorldTapSelector>().Selection.Select(silo.gameObject);
        await Awaitable.WaitForSecondsAsync(1f);
        Press("Launch");
        await Awaitable.WaitForSecondsAsync(1f);
        await Shoot("menu");
    }

    static void Note(string text)
    {
        report.Add($"{Time.time:0} s: {text.Replace("\n", " / ")}");
        System.IO.File.WriteAllLines("Temp/station-crew.txt", report);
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
        System.IO.File.WriteAllBytes($"Temp/station-crew-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
