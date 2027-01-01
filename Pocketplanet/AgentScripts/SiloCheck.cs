using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;
using Object = UnityEngine.Object;

// In the Emergency Services level: drops meteors all around the planet until the silo is empty, refills it and saves it.
public static class SiloCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly List<string> report = new();

    public static string Run() => Begin(Watch);

    // Only the silo with two launchers and five missiles left.
    public static string Pictures() => Begin(Portray);

    static string Begin(Func<Task> watch)
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        report.Clear();
        System.IO.File.Delete("Temp/silo-result.txt");
        _ = Record(watch);
        return "started";
    }

    static async Task Record(Func<Task> watch)
    {
        Application.logMessageReceived += Listen;
        try { await watch(); report.Add("DONE"); }
        catch (Exception problem) { report.Add("FAILED " + problem); }
        Application.logMessageReceived -= Listen;
        System.IO.File.WriteAllLines("Temp/silo-result.txt", report);
    }

    static async Task Watch()
    {
        var game = GameHandler.Instance;
        game.AddGamePoints(100);
        var silo = Object.FindAnyObjectByType<Building_PublicService_MissileSilo>();
        typeof(CitizenStats).Assembly.GetType("Citizens.Jobs.LabourMarket").GetProperty("StaffNeeded", Any).SetValue(null, false);
        for (float end = Time.time + 20f; !silo.IsOperational && Time.time < end;)
            await Awaitable.NextFrameAsync();
        report.Add($"operational {silo.IsOperational} points {game.gamePoints}");
        report.Add($"core {Call(silo, "TryUpgradeCore", game)} launchers {Call(silo, "TryInstall", SiloPart.Missiles, game)} {Call(silo, "TryInstall", SiloPart.Missiles, game)} points {game.gamePoints}");
        await Face(silo);
        await Shoot("full");

        var stock = (MissileStock)Get(silo, "Missiles");
        var frame = PlanetHost.Active.Planet.Frame;
        float home = frame.ToCoord(silo.transform.position).Arc;
        for (int i = 0; i < 9; i++)
        {
            var known = Object.FindObjectsByType<MeteorImpact>();
            game.MeteorHandler.SpawnMeteor(frame.ToWorld(new PlanetCoord(home + i * frame.Circumference / 9f, 0f)));
            var meteor = Object.FindObjectsByType<MeteorImpact>().Except(known).Single();
            _ = Follow(meteor, i, frame);
            report.Add($"meteor {i} stock {stock.Count}");
            await Awaitable.WaitForSecondsAsync(.7f);
            if (i == 2)
                await Shoot("launch");
            if (i == 4)
                await Shoot("partly");
        }
        await Awaitable.WaitForSecondsAsync(7f);
        await Face(silo);
        await Shoot("empty");
        var selection = Object.FindAnyObjectByType<WorldTapSelector>().Selection;
        selection.Select(silo.gameObject);
        await Awaitable.WaitForSecondsAsync(1f);
        await Shoot("selected");
        var info = new BuildingActionProvider().ActionsFor(silo.gameObject).ToArray();
        report.Add("actions " + string.Join(", ", info.Select(action => $"{action.Label} [{action.Detail}] {action.IsAvailable}")));
        var view = Object.FindAnyObjectByType<ArcMenuView>();
        view.ShowInfo((string)typeof(BuildingActionProvider).GetMethod("Describe", Any).Invoke(null, new object[] { silo }), silo);
        await Awaitable.WaitForSecondsAsync(.5f);
        await Shoot("info");

        int points = game.gamePoints;
        report.Add($"refill {Call(silo, "TryRefill", game)} cost {points - game.gamePoints} stock {stock.Count}");
        stock.TryTake();
        var saved = new SavedValues();
        Call(silo, "SaveUpgrades", saved);
        report.Add($"saved {saved.Text("missiles")}");
        stock.Restore(0);
        Call(silo, "ResumeWork", saved);
        report.Add($"restored {stock.Count}");
        Call(silo, "ResumeWork", new SavedValues());
        report.Add($"older save {stock.Count} of {stock.Capacity}");
    }

    static async Task Portray()
    {
        var game = GameHandler.Instance;
        game.AddGamePoints(100);
        var silo = Object.FindAnyObjectByType<Building_PublicService_MissileSilo>();
        Call(silo, "TryUpgradeCore", game);
        for (int i = 0; i < 2; i++)
            Call(silo, "TryInstall", SiloPart.Missiles, game);
        for (int i = 0; i < 5; i++)
            ((MissileStock)Get(silo, "Missiles")).TryTake();
        await Face(silo);
        await Shoot("partly");
        Object.FindAnyObjectByType<WorldTapSelector>().Selection.Select(silo.gameObject);
        await Awaitable.WaitForSecondsAsync(1.5f);
        await Shoot("selected");
    }

    static async Task Follow(MeteorImpact meteor, int number, PlanetFrame frame)
    {
        while (!meteor.isDestroyed)
            await Awaitable.NextFrameAsync();
        float height = frame.ToCoord(meteor.transform.position).Height;
        report.Add($"meteor {number} burst at height {height:0.0}");
    }

    static async Task Face(Building building)
    {
        BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
        GameHandler.Instance.CameraController.FocusOn(building.transform);
        await Awaitable.WaitForSecondsAsync(2f);
    }

    static object Get(object from, string name) => from.GetType().GetProperty(name, Any).GetValue(from);
    static object Call(object on, string name, params object[] with) => on.GetType().GetMethod(name, Any).Invoke(on, with);

    static void Listen(string message, string trace, LogType kind)
    {
        if (kind is LogType.Exception or LogType.Error)
            report.Add($"ERROR {message} {trace.Split('\n')[0]}");
    }

    static async Task Shoot(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes($"Temp/silo-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
