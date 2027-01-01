using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Planes, in the Travel level: birds, an emergency landing, a crash and a thunderstorm.
// Helicopter, in the Emergency Services level: the medics' helicopter is shot down. Both write Temp/air-*.png.
public static class AirCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly List<string> report = new();

    public static string Planes() => Begin("planes", WatchPlanes);
    public static string Helicopter() => Begin("helicopter", WatchHelicopter);

    static string Begin(string name, Func<Task> watch)
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        report.Clear();
        _ = Record(name, watch);
        return "started";
    }

    static async Task Record(string name, Func<Task> watch)
    {
        Game("AirAccidents").GetProperty("IsOn", Any).SetValue(null, false);
        foreach (var driver in Camera.main.GetComponents<Behaviour>().Where(one => one.GetType().Name == "CinemachineBrain"))
            driver.enabled = false;
        Application.logMessageReceived += Listen;
        try { await watch(); report.Add("DONE"); }
        catch (Exception problem) { report.Add("FAILED " + problem); }
        Application.logMessageReceived -= Listen;
        Time.timeScale = 1f;
        System.IO.File.WriteAllLines($"Temp/air-{name}.txt", report);
    }

    static async Task WatchPlanes()
    {
        var frame = PlanetHost.Active.Planet.Frame;
        var plane = Find("Airliner");
        report.Add("airliner " + (plane != null));

        await Flight(plane, 2.5f);
        report.Add($"seconds left {Get(plane, "SecondsLeft"):0.0}, birds {Call(Game("BirdStrike"), "Send", plane, frame) != null}");
        await Look(plane, .5f, "birds-coming");
        await Until(() => (bool)Get(plane, "IsInTrouble"), 4f, "birds met the plane");
        await Look(plane, .15f, "birds-hit");
        report.Add($"falls {FallOf(plane) != null} trouble {Get(RouteOf(plane), "Trouble") != null}");

        if (FallOf(plane) == null)
        {
            await Look(plane, .5f, "limping");
            await Until(() => !Flies(plane), 20f, "landed");
            await Look(PlaceOf(plane), 2f, "repair");
            float landed = Time.time;
            Time.timeScale = 5f;
            await Until(() => Flies(plane), 40f, "left again");
            report.Add($"stood {Time.time - landed:0} s");
            Time.timeScale = 1f;
        }
        else
            await Next(plane);
        plane = Find("Airliner");
        await Flight(plane, 3f);
        await Until(() => (float)Get(plane, "SecondsLeft") < 2.3f, 10f, "halfway");
        Call(plane, "BringDown");
        var fall = FallOf(plane);
        await Look(fall.Place, .6f, "falling", () => fall.Place);
        await Until(() => FallOf(plane) == null, 5f, "hit the ground");
        await Look(fall.Place, .3f, "crashed");
        await Look(fall.Place, 2f, "burning");
        report.Add($"fires {WorldObjects.BuildingsOnFire.Count} fainted {WorldObjects.People.Count(one => one.stats.CurrentStatus == Status.Incapacitated)}");

        Call(GameHandler.Instance.GetComponent(Game("AirAccidents")), "SummonStorm");
        var storm = Find("Thunderstorm");
        report.Add("storm " + (storm != null));
        int bolts = 0;
        for (float end = Time.time + 16f; Time.time < end && bolts < 3;)
        {
            Aim(storm.transform.position);
            if (Find("LightningBolt") != null)
            {
                await Awaitable.NextFrameAsync();
                await Shoot("storm-" + bolts++);
                await Awaitable.WaitForSecondsAsync(.5f);
            }
            await Awaitable.NextFrameAsync();
        }
        report.Add("bolts " + bolts);
    }

    static async Task WatchHelicopter()
    {
        var hospital = Object.FindAnyObjectByType<Building_PublicService_Hospital>();
        Call(hospital, "EnlargeCore");
        Call(hospital, "EndModule", Enum.Parse(Game("Buildings.StationModule"), "Helipad"), true);
        var helicopter = Object.FindObjectsByType(Game("Citizens.Vehicle")).Cast<Component>().Single(one => (bool)Get(Get(one, "Model"), "Flies"));
        var frame = PlanetHost.Active.Planet.Frame;
        Time.timeScale = 3f;
        await Until(() => WorldObjects.People.Any(one => one is Citizen_Civilian && !one.inBuilding), 60f, "somebody outside");
        var patient = WorldObjects.People.First(one => one is Citizen_Civilian && !one.inBuilding);
        float home = frame.ToCoord(hospital.transform.position).Arc;
        patient.transform.position = frame.ToWorld(new PlanetCoord((float)Call(Game("Citizens.Reach").GetProperty("Land", Any).GetValue(null), "Shore", home + frame.Circumference / 2f), 0f));
        patient.stats.TakeDamage(patient.stats.MaxHealth);
        await Until(() => Flies(helicopter), 60f, "took off");
        Time.timeScale = 1f;
        await Awaitable.WaitForSecondsAsync(1f);
        Call(helicopter, "BringDown");
        await Look(helicopter.transform.position, .5f, "helicopter-falling", () => helicopter.transform.position);
        await Until(() => !(bool)Get(helicopter, "IsMoving"), 5f, "helicopter down");
        await Look(helicopter.transform.position, .4f, "helicopter-crashed");
        report.Add($"fainted {WorldObjects.People.Count(one => one.stats.CurrentStatus == Status.Incapacitated)}");
        Time.timeScale = 8f;
        await Until(() => (bool)Get(helicopter, "IsFree"), 70f, "helicopter replaced");
        Time.timeScale = 1f;
        await Look(helicopter.transform.position, .5f, "helicopter-back");
    }

    static object RouteOf(Component plane) => plane.GetType().GetField("route", Any).GetValue(plane);
    static CrashDive FallOf(Component plane) => (CrashDive)Get(RouteOf(plane), "Fall");
    static Vector2 PlaceOf(Component plane) => FallOf(plane)?.Place ?? (Vector2?)Get(RouteOf(plane), "Place") ?? Vector2.zero;
    static bool Flies(Component aircraft) => Get(aircraft, "InTheAir") != null;

    static async Task Next(Component old)
    {
        Time.timeScale = 5f;
        await Until(() => old == null && Find("Airliner") != null, 60f, "new plane");
        Time.timeScale = 1f;
    }

    static async Task Flight(Component plane, float seconds)
    {
        Time.timeScale = 4f;
        await Until(() => (float)Get(plane, "SecondsLeft") > seconds, 60f, "plane in flight");
        Time.timeScale = 1f;
    }

    static async Task Until(Func<bool> done, float seconds, string what)
    {
        float end = Time.time + seconds;
        while (!done() && Time.time < end)
            await Awaitable.NextFrameAsync();
        report.Add($"{what}: {done()}");
    }

    static Task Look(Component plane, float seconds, string name) =>
        Look(PlaceOf(plane), seconds, name, () => PlaceOf(plane));

    static async Task Look(Vector2 place, float seconds, string name, Func<Vector2> now = null)
    {
        for (float end = Time.time + seconds; Time.time < end;)
        {
            Aim(now?.Invoke() ?? place);
            await Awaitable.NextFrameAsync();
        }
        await Shoot(name);
    }

    static void Aim(Vector2 place)
    {
        var frame = PlanetHost.Active.Planet.Frame;
        var camera = Camera.main;
        camera.transform.rotation = frame.UprightRotation(frame.ToCoord(place).Arc);
        camera.transform.position = new Vector3(place.x, place.y, camera.transform.position.z);
        camera.orthographicSize = 4.5f;
    }

    static Type Game(string type) => typeof(GameHandler).Assembly.GetType(type, true);
    static Component Find(string type) => (Component)Object.FindAnyObjectByType(Game(type));

    static object Get(object from, string name)
    {
        for (var type = from.GetType(); type != null; type = type.BaseType)
            if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property)
                return property.GetValue(from);
        throw new MissingMemberException(from.GetType().Name, name);
    }

    static object Call(object on, string name, params object[] with)
    {
        for (var type = on as Type ?? on.GetType(); type != null; type = type.BaseType)
            if (type.GetMethod(name, Any | BindingFlags.DeclaredOnly) is { } method)
                return method.Invoke(on is Type ? null : on, with);
        throw new MissingMethodException(on.ToString(), name);
    }

    static void Listen(string message, string trace, LogType kind)
    {
        if (kind is LogType.Exception or LogType.Error)
            report.Add($"ERROR {message} {string.Join(" | ", trace.Split('\n').Take(3))}");
    }

    static async Task Shoot(string name)
    {
        await Awaitable.EndOfFrameAsync();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes($"Temp/air-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
