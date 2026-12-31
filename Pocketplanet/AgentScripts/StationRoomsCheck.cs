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

// Watches a patient and a prisoner from the call to their release, improves the rooms and enlarges the hospital.
public static class StationRoomsCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly List<string> report = new();
    static float arc;
    static bool staffed;

    public static string RunStaffed()
    {
        staffed = true;
        return Run();
    }

    // The command line gives up after 30 seconds, so the result goes to a file.
    public static string Run()
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        System.IO.File.Delete(Result);
        _ = Record();
        return "started";
    }

    const string Result = "Temp/station-rooms-result.txt";

    static async Task Record()
    {
        string outcome;
        try { outcome = await Watch(); }
        catch (Exception problem) { outcome = "FAILED " + problem; }
        System.IO.File.WriteAllText(Result, outcome);
    }

    static async Task<string> Watch()
    {
        report.Clear();
        typeof(CitizenStats).Assembly.GetType("Citizens.Jobs.LabourMarket").GetProperty("StaffNeeded", Any).SetValue(null, staffed);
        var land = new LandMap(PlanetHost.Active.Planet.Surface.Profile);
        arc = Enumerable.Range(0, 480).Select(i => i * .1f).First(a => !land.IsSea(a) && land.Within(a, 2.5f).Length > 4.9f);
        GameHandler.Instance.gamePoints = 50;
        var hospital = Build("Special_Building_Hospital_White", arc);
        var police = Build("Special_Building_Politi", arc + 1.5f);
        var home = Object.FindObjectsByType<Building_Normal_Residence>().First();
        await Awaitable.WaitForSecondsAsync(1f);
        GameHandler.Instance.CameraController.FocusOn(hospital.transform);
        Time.timeScale = 4;
        if (staffed)
        {
            for (int i = 0; i < 5; i++)
                Object.Instantiate(GameHandler.Instance.SmallHouses[0], At(arc - 1.5f + i * .8f), Quaternion.identity);
            Time.timeScale = 8;
            await Until("both stations staffed", () => AtWork(hospital) && AtWork(police), 600);
            Time.timeScale = 4;
        }
        var walker = WorldObjects.People.OfType<Citizen_Civilian>().First(one => !staffed || !hospital.PeopleInside.Contains(one.gameObject) && !police.PeopleInside.Contains(one.gameObject));
        walker.CurrentAction?.StopAction();
        walker.SetPersonActive(true);
        walker.inBuilding = false;
        walker.transform.position = At(arc - 1.5f);
        walker.stats.TakeDamage(80);
        report.Add($"hurt: {walker.stats.CurrentStatus}");
        await Until("patient in bed", () => Count(hospital) == 1);
        await Shoot("patient");
        await Until("patient released", () => Count(hospital) == 0);
        report.Add($"patient {walker.stats.CurrentStatus} {walker.stats.Health} outside {!walker.inBuilding}");
        var robber = (CitizenBehaviour)home.GetType().GetMethod("SpawnRobber", Any).Invoke(home, null);
        await Awaitable.NextFrameAsync();
        robber.transform.position = At(arc + .5f);
        robber.CurrentAction = new WaitAction(robber, robber.gameObject, 9999);
        robber.committedCrime = true;
        await Until("robber in cell", () => Count(police) == 1);
        await Until("robber gone", () => robber == null && Count(police) == 0);
        if (staffed)
        {
            await Awaitable.WaitForSecondsAsync(5f);
            foreach (var station in new[] { hospital, police })
                report.Add($"{station.name} inside: {string.Join(",", station.PeopleInside.Select(one => one.GetComponent<CitizenBehaviour>().GetType().Name))} still staffed {AtWork(station)}");
            Time.timeScale = 1;
            return string.Join(" | ", report);
        }
        foreach (var room in Rooms(hospital).Concat(Rooms(police)))
            room.GetType().GetMethod("TryUpgrade", Any).Invoke(room, new object[] { GameHandler.Instance });
        await Until("rooms done", () => Rooms(hospital).Concat(Rooms(police)).All(room => (int)room.GetType().GetProperty("Level", Any).GetValue(room) == 2));
        report.Add($"places {Places(hospital)}/{Places(police)} posts {hospital.MaxWorkers}/{police.MaxWorkers}");
        bool paid = (bool)typeof(EmergencyStation).GetMethod("TryUpgradeCore", Any).Invoke(hospital, new object[] { GameHandler.Instance });
        await Awaitable.WaitForSecondsAsync(4f);
        await Shoot("scaffold");
        await Until($"core done (paid {paid})", () => (bool)typeof(EmergencyStation).GetProperty("IsUpgraded", Any).GetValue(hospital));
        await Awaitable.WaitForSecondsAsync(2f);
        await Shoot("enlarged");
        report.Add($"points {GameHandler.Instance.gamePoints}");
        Time.timeScale = 1;
        return string.Join(" | ", report);
    }

    static async Task Until(string step, Func<bool> done, float limit = 90)
    {
        float start = Time.time;
        while (!done())
        {
            if (Time.time - start > limit)
                throw new Exception(string.Join(" | ", report) + $" | STUCK at {step}");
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
        System.IO.File.WriteAllBytes($"Temp/station-rooms-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
