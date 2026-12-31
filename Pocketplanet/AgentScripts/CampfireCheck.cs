using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Play Mode: builds a resort on a green mountain, fills it with guests and watches them by the campfire.
// Pictures land in Temp/campfire-*.png.
public static class CampfireCheck
{
    const BindingFlags Members = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

    public static async Task<string> Run()
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        var planet = PlanetHost.Active.Planet;
        var mountain = planet.Surface.Mountains.First(m => !m.IsSnowy);
        var resort = Object.Instantiate(Resources.Load<GameObject>("Buildings/Landmarks/Resort"),
            planet.Frame.ToWorld(new PlanetCoord(mountain.Range.Center, 0f)), Quaternion.identity).GetComponent("Resort");
        BuildRowSelection.Active.Select(mountain.Row);
        var camera = Object.FindAnyObjectByType<CameraController>();
        typeof(CameraController).GetMethod("SetZoomLevel", Members).Invoke(camera, new object[] { .78f });
        camera.FocusOn((Vector2)planet.Frame.ToWorld(new PlanetCoord(mountain.Range.Center, 0f)));
        await Task.Delay(1500);
        var garden = resort.transform.Find("Garden");
        var log = $"logs {Count(garden, "Log")}, sun chairs {Count(garden, "Sun chair")}, burning before guests {Burning(garden)}\n";
        var game = Object.FindAnyObjectByType(TypeOf("GameHandler"));
        Call(game, "AddGamePoints", 20);

        var home = Get(Resident(), "HomeBuilding");
        var guests = Enumerable.Range(0, 4).Select(_ => ((GameObject)Call(home, "CreatePerson")).GetComponent("Citizen_Civilian")).ToArray();
        await Task.Delay(300);
        foreach (var guest in guests)
            Send(guest, resort);
        await Task.Delay(5500);
        log += $"campers {Count(garden, "Camper")}, sitting {Sitting(garden)}, burning {Burning(garden)}\n";
        ScreenCapture.CaptureScreenshot("Temp/campfire-1.png");
        await Task.Delay(500);

        var rooms = ((System.Collections.IEnumerable)Get(resort, "InteriorRooms")).Cast<object>().ToArray();
        for (int level = 0; level < 2; level++)
        {
            log += $"{Get(rooms[1], "Name")}: {Get(rooms[1], "UpgradeName")} {Call(rooms[1], "TryUpgrade", game)}\n";
            Call(rooms[1], "FinishWork");
        }
        await Task.Delay(500);
        log += $"logs {Count(garden, "Log")}, tents {garden.Cast<Transform>().Count(t => t.name == "Tent" && t.GetComponent<SpriteRenderer>().enabled)}\n";
        ScreenCapture.CaptureScreenshot("Temp/campfire-3.png");
        await Task.Delay(300);
        typeof(CameraController).GetMethod("SetZoomLevel", Members).Invoke(camera, new object[] { .95f });
        camera.FocusOn((Vector2)garden.Find("Campfire").position);
        await Task.Delay(1200);
        log += $"sitting {Sitting(garden)}\n";
        ScreenCapture.CaptureScreenshot("Temp/campfire-close.png");
        await Task.Delay(500);
        TypeOf("HouseInterior").GetMethod("Open").Invoke(null, new object[] { resort });
        await Task.Delay(2500);
        ScreenCapture.CaptureScreenshot("Temp/campfire-inside.png");
        await Task.Delay(400);
        return log;
    }

    static int Count(Transform garden, string part) => garden.Cast<Transform>().Count(t => t.name == part);
    static bool Burning(Transform garden) => garden.Find("Campfire").GetComponent<SpriteRenderer>().enabled;
    static int Sitting(Transform garden) => garden.Cast<Transform>().Count(t => t.name == "Camper" && t.gameObject.activeSelf
        && t.Find("Marshmallow").GetComponent<SpriteRenderer>().enabled);
    static Component Resident() => (Component)Object.FindObjectsByType(TypeOf("Citizens.Citizen_Civilian")).First();
    static Type TypeOf(string name) => Type.GetType(name + ", Assembly-CSharp", true);
    static object Get(object target, string name) => target.GetType().GetProperty(name, Members)?.GetValue(target)
        ?? target.GetType().GetField(name, Members)?.GetValue(target);
    static object Call(object target, string name, params object[] arguments) =>
        target.GetType().GetMethod(name, Members).Invoke(target, arguments);

    static void Send(Component person, Component resort)
    {
        if (Get(person, "CurrentAction") is { } current)
            Call(current, "StopAction");
        person.transform.position = resort.transform.position;
        person.GetType().GetField("CurrentAction").SetValue(person,
            Activator.CreateInstance(TypeOf("Citizens.Actions.ResortVisit"), person, resort));
    }
}
