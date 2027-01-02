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
        report.Add($"core {Finished(silo, "TryUpgradeCore", game)} launchers {Finished(silo, "TryInstall", SiloPart.Missiles, game)} {Finished(silo, "TryInstall", SiloPart.Missiles, game)} points {game.gamePoints}");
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
        Finished(silo, "TryUpgradeCore", game);
        for (int i = 0; i < 2; i++)
            Finished(silo, "TryInstall", SiloPart.Missiles, game);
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

    public static string Upgrades() => Begin(WatchUpgrades);

    /// <summary>Every upgrade runs out its own time, one of them across saving and opening the city.</summary>
    public static string Reload() => Begin(WatchReload);

    static async Task WatchReload()
    {
        var silo = await FindSilo();
        GameHandler.Instance.AddGamePoints(150);
        report.Add($"launcher started {Call(silo, "TryInstall", SiloPart.Missiles, GameHandler.Instance)}");
        await FinishAlone(silo, "launcher");
        report.Add($"second bay started {Call(silo, "TryUpgradeCore", GameHandler.Instance)}");
        await Awaitable.WaitForSecondsAsync(30f);
        report.Add($"saved at {Progress(silo):0.00}");
        string folder = System.IO.Path.Combine(Application.temporaryCachePath, "silo-check");
        SaveLocation.PlayersFileAllowed = false;
        try
        {
            await SaveAndOpen(folder);
            silo = await FindSilo();
            report.Add($"opened at {Progress(silo):0.00}, missiles {((MissileStock)Get(silo, "Missiles")).Count}");
            await FinishAlone(silo, "second bay");
            GameHandler.Instance.AddGamePoints(100);
            report.Add($"third bay started {Call(silo, "TryUpgradeCore", GameHandler.Instance)}");
            await FinishAlone(silo, "third bay");
            report.Add($"bays {((SiloSlots)Get(silo, "Slots")).Bays}");
            await Face(silo);
            await Shoot("three-bays");
        }
        finally
        {
            Game("Saving.CitySaver").GetMethod("Stop", Any).Invoke(null, new object[] { "the check is over" });
            SaveLocation.Trial = null;
            SaveLocation.PlayersFileAllowed = true;
            if (System.IO.Directory.Exists(folder))
                System.IO.Directory.Delete(folder, true);
        }
    }

    static Type Game(string name) => typeof(CitizenStats).Assembly.GetType(name);

    static async Task SaveAndOpen(string folder)
    {
        System.IO.Directory.CreateDirectory(folder);
        var archive = Activator.CreateInstance(Game("Saving.CityArchive"), Any, null, new object[] { GameHandler.Instance }, null);
        var file = (CityFile)Activator.CreateInstance(typeof(CityFile), Any, null, new object[] { System.IO.Path.Combine(folder, "city.json") }, null);
        Call(file, "Write", Call(archive, "Collect"));
        SaveLocation.Trial = file;
        await UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
            new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
        var loading = Game("Saving.CitySaver").GetProperty("IsLoading", Any);
        for (float end = Time.realtimeSinceStartup + 30f; (bool)loading.GetValue(null) && Time.realtimeSinceStartup < end;)
            await Awaitable.NextFrameAsync();
    }

    static async Task<Building_PublicService_MissileSilo> FindSilo()
    {
        Building_PublicService_MissileSilo silo = null;
        for (float end = Time.realtimeSinceStartup + 20f; silo == null && Time.realtimeSinceStartup < end;)
        {
            await Awaitable.NextFrameAsync();
            silo = Object.FindAnyObjectByType<Building_PublicService_MissileSilo>();
        }
        return silo;
    }

    static float Progress(Building silo) => (float)Get(Get(silo, "Work"), "Progress");

    static async Task FinishAlone(Building silo, string what)
    {
        float start = Time.time, burning = 0f;
        Time.timeScale = 8f;
        while (Get(silo, "Work") != null && Time.time < start + 250f)
        {
            await Awaitable.NextFrameAsync();
            burning += silo.IsOnFire ? Time.deltaTime : 0f;
        }
        Time.timeScale = 1f;
        report.Add($"{what} finished {Get(silo, "Work") == null} after {Time.time - start:0.0} s, {burning:0.0} s of it on fire");
    }

    static async Task WatchUpgrades()
    {
        var game = GameHandler.Instance;
        game.AddGamePoints(100);
        Building_PublicService_MissileSilo silo = null;
        for (float end = Time.realtimeSinceStartup + 20f; silo == null && Time.realtimeSinceStartup < end;)
        {
            await Awaitable.NextFrameAsync();
            silo = Object.FindAnyObjectByType<Building_PublicService_MissileSilo>();
        }
        if (silo == null)
            throw new InvalidOperationException("No silo. Standing: " + string.Join(", ", Object.FindObjectsByType<Building>().Select(building => building.name)));
        for (float end = Time.time + 20f; !silo.IsOperational && Time.time < end;)
            await Awaitable.NextFrameAsync();
        var stock = (MissileStock)Get(silo, "Missiles");
        report.Add($"first launcher {Call(silo, "TryInstall", SiloPart.Missiles, game)}");
        await Face(silo);
        Time.timeScale = 4f;
        await Awaitable.WaitForSecondsAsync(18f);
        Time.timeScale = 1f;
        await Shoot("bay-work");
        await Finish(silo, "launcher");
        report.Add($"stock {stock.Count} of {stock.Capacity}");

        report.Add($"core {Call(silo, "TryUpgradeCore", game)}, refused meanwhile {!(bool)Call(silo, "TryInstall", SiloPart.RocketPad, game)}");
        var selection = Object.FindAnyObjectByType<WorldTapSelector>().Selection;
        Time.timeScale = 4f;
        await Awaitable.WaitForSecondsAsync(10f);
        Time.timeScale = 1f;
        selection.Select(silo.gameObject);
        await Awaitable.WaitForSecondsAsync(1f);
        await Shoot("core-work");
        selection.Clear();
        game.MeteorHandler.SpawnMeteor(silo.transform.position);
        await Awaitable.WaitForSecondsAsync(2f);
        report.Add($"fired during the work, stock {stock.Count}");
        await Shoot("core-firing");

        var saved = new SavedValues();
        Call(silo, "SaveUpgrades", saved);
        report.Add($"saved {saved.Text("pending")} bay {saved.Text("bay")} at {saved.Text("work")} missiles {saved.Text("missiles")}");
        await Finish(silo, "core");

        SetGodMode(true);
        float start = Time.time;
        Call(silo, "TryInstall", SiloPart.RocketPad, game);
        await Finish(silo, "pad");
        report.Add($"god mode took {Time.time - start:0.0} s");
        SetGodMode(false);
        await Awaitable.WaitForSecondsAsync(3f);
        await Shoot("upgraded");
        report.Add($"stock {stock.Count} of {stock.Capacity}");
    }

    static void SetGodMode(bool on) => typeof(CitizenStats).Assembly.GetType("GodMode").GetProperty("Enabled", Any).SetValue(null, on);

    static async Task Finish(Building silo, string what)
    {
        if (what != "pad")
            Time.timeScale = 8f;
        float end = Time.time + 100f;
        while (Get(silo, "Work") != null && Time.time < end)
            await Awaitable.NextFrameAsync();
        Time.timeScale = 1f;
        report.Add($"{what} finished {Get(silo, "Work") == null}");
    }

    static bool Finished(Building silo, string upgrade, params object[] with)
    {
        if (!(bool)Call(silo, upgrade, with))
            return false;
        Call(Get(silo, "Work"), "End", true);
        return true;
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
