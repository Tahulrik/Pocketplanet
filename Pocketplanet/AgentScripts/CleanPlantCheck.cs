using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Lets the three clean plants arrive, pictures each, and takes the ordinary plants away to see whether the city keeps going.
public static class CleanPlantCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/clean-result.txt";
    static readonly Assembly Game = typeof(Building).Assembly;
    static readonly List<string> report = new();

    public static string Run()
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        report.Clear();
        System.IO.File.Delete(Result);
        _ = Record();
        return "started";
    }

    static async Task Record()
    {
        Application.logMessageReceived += Listen;
        try { await Watch(); report.Add("done"); }
        catch (Exception problem) { report.Add("FAILED " + problem); }
        Application.logMessageReceived -= Listen;
        System.IO.File.WriteAllText(Result, string.Join("\n", report));
    }

    static void Listen(string message, string trace, LogType kind)
    {
        if (kind is LogType.Exception or LogType.Error)
            report.Add($"ERROR {message} {trace.Split('\n')[0]}");
    }

    static async Task Watch()
    {
        var group = Game.GetType("ArrivalGroup").GetField("CleanPlants", Any).GetValue(null);
        for (int i = 0; i < 3; i++)
        {
            var before = Object.FindObjectsByType<CleanPlant>();
            Game.GetType("BuildingArrival").GetMethod("TryArrive", Any).Invoke(null, new[] { group });
            var plant = Object.FindObjectsByType<CleanPlant>().Except(before).Single();
            var notice = Object.FindAnyObjectByType(Game.GetType("ArrivalNotice"));
            await Awaitable.WaitForSecondsAsync(.4f);
            if (i == 0)
                await Shoot("notice");
            notice.GetType().GetMethod("Visit", Any).Invoke(notice, null);
            ShineOn(plant.transform.position);
            await Awaitable.WaitForSecondsAsync(2.5f);
            await Shoot(plant.name.Replace("(Clone)", "") + "-rising");
            await Awaitable.WaitForSecondsAsync(4.5f);
            await Shoot(plant.name.Replace("(Clone)", ""));
            report.Add($"{plant.name} works {plant.IsOperational}");
            await ShowMenu(plant);
        }
        foreach (var plant in Object.FindObjectsByType<UtilityPlant>())
            Object.Destroy(plant.gameObject);
        await Awaitable.NextFrameAsync();
        var home = Object.FindAnyObjectByType<Building_Normal_Residence>();
        report.Add("home works without ordinary plants: " + home.IsOperational);
    }

    static async Task ShowMenu(Building plant)
    {
        var selection = Object.FindAnyObjectByType<WorldTapSelector>().Selection;
        selection.Select(plant.gameObject);
        await Awaitable.WaitForSecondsAsync(.8f);
        await Shoot(plant.name.Replace("(Clone)", "") + "-menu");
        selection.Clear();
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
        System.IO.File.WriteAllBytes($"Temp/clean-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
