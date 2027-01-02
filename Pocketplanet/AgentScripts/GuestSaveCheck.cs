using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Lets the time traveler and a hotel guest come, saves to a file of its own in Temp, loads it, and waits until both are gone.
public static class GuestSaveCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/guestsave.txt";
    static readonly Assembly Game = typeof(Building).Assembly;
    static readonly StringBuilder log = new();

    sealed class Host : MonoBehaviour { }

    static void Say(string line)
    {
        log.AppendLine(line);
        File.WriteAllText(Result, log.ToString());
    }

    static object Get(object from, string name)
    {
        for (var type = from as Type ?? from.GetType(); type != null; type = type.BaseType)
        {
            if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property)
                return property.GetValue(from is Type ? null : from);
            if (type.GetField(name, Any | BindingFlags.DeclaredOnly) is { } field)
                return field.GetValue(from is Type ? null : from);
        }
        return null;
    }

    static object Call(Type type, object on, string name, params object[] with) => type.GetMethod(name, Any).Invoke(on, with);

    public static string Run()
    {
        log.Clear();
        File.Delete(Result);
        Directory.CreateDirectory("Temp/guestsave");
        SaveLocation.Trial = new CityFile("Temp/guestsave/city.json");
        SaveLocation.Trial.Delete();
        var host = new GameObject("guest save check").AddComponent<Host>();
        Object.DontDestroyOnLoad(host.gameObject);
        Application.logMessageReceived += (message, trace, kind) =>
        {
            if (kind is LogType.Exception or LogType.Error)
                Say($"ERROR {message} {string.Join(" | ", trace.Split('\n').Take(3))}");
        };
        host.StartCoroutine(Live());
        return "started";
    }

    static IEnumerator Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        yield return null;
        while ((bool)Get(Game.GetType("Saving.CitySaver"), "IsLoading"))
            yield return null;
        yield return new WaitForSeconds(1f);
    }

    static void Arrive(string group) =>
        Call(Game.GetType("BuildingArrival"), null, "TryArrive", Game.GetType("ArrivalGroup").GetField(group, Any).GetValue(null));

    static string Guests() => string.Join("; ", Object.FindObjectsByType<Citizen_Guest>(FindObjectsInactive.Include)
        .Select(guest => $"{guest.name} {Get(guest, "SecondsLeft"):0} s, saw {((IEnumerable)Get(guest, "Visited")).Cast<object>().Count()}, in {guest.inBuilding}"))
        + $" | boxes {Object.FindObjectsByType<TimeMachine>().Length}";

    static IEnumerator Live()
    {
        yield return Reload();
        Camera.main.orthographicSize = 3f;
        var resort = Object.Instantiate(Resources.Load<GameObject>("Buildings/Landmarks/Resort"),
            PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(3f, 0f)), Quaternion.identity).GetComponent<Resort>();
        for (int i = 0; i < 2; i++)
            Arrive("Attractions");
        yield return new WaitForSeconds(1f);
        for (int i = 0; i < 2; i++)
            Call(typeof(Resort), resort, "Rise");
        var game = Object.FindAnyObjectByType<GameHandler>();
        game.gamePoints = 50;
        var suites = Get(resort, "Suites");
        foreach (var room in (IEnumerable)Get(resort, "InteriorRooms"))
            if ((bool)Call(suites.GetType(), suites, "TryConvert", room, game))
                break;
        Arrive("TimeTraveler");
        var box = Object.FindAnyObjectByType<TimeMachine>();
        if (box == null)
            Say("no time machine");
        foreach (float moment in new[] { 1.2f, 2.5f, 4.5f })
        {
            foreach (var notice in Object.FindObjectsByType(Game.GetType("ArrivalNotice")))
                Object.Destroy(((Component)notice).gameObject);
            GameHandler.Instance.CameraController.Follow(box.transform);
            yield return new WaitForSeconds(moment == 1.2f ? 1.2f : 1.6f);
            yield return Shoot("traveler-" + moment);
        }
        yield return new WaitForSeconds(3f);
        yield return Shoot("traveler-here");
        Say("traveler: " + Guests());
        var target = resort.GetComponent<Building>();
        for (int i = 0; i < 2 && target != null; i++)
        {
            Say($"rewinds {Get(Get(Game.GetType("CityGuests"), "Current"), "Rewinds")}, god mode {Get(Game.GetType("GodMode"), "IsOn")}");
            if (i == 0)
                target.TakeDamage(target.MaxHealth * 20f);
            yield return null;
            Say($"resort stands {target != null}, {target.Health}/{target.MaxHealth}");
        }
        var suite = ((IEnumerable)Get(suites, "All")).Cast<object>().First();
        Call(typeof(Citizen_Guest), null, "Create", "Ninja_01", Call(Game.GetType("GuestProfile"), null, "Of", "Ninja_01"), suite);
        yield return new WaitForSeconds(2f);
        Say("before saving: " + Guests());
        var saver = Object.FindAnyObjectByType(Game.GetType("Saving.CitySaver"));
        Call(saver.GetType(), saver, "SaveNow");
        yield return Reload();
        Say($"loaded, failed {File.Exists("Temp/guestsave/city.json.failed")}: {Guests()}");
        Say("suites after loading: " + ((ICollection)Get(Get(Object.FindAnyObjectByType<Resort>(), "Suites"), "All")).Count);
        Time.timeScale = 12f;
        for (int i = 0; i < 8 && (Object.FindAnyObjectByType<Citizen_Guest>(FindObjectsInactive.Include) != null || Object.FindAnyObjectByType<TimeMachine>() != null); i++)
        {
            yield return new WaitForSeconds(80f);
            Say("later: " + Guests());
        }
        Time.timeScale = 1f;
        SaveLocation.Trial = null;
        Say("DONE");
    }

    static IEnumerator Shoot(string name)
    {
        yield return new WaitForEndOfFrame();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes($"Temp/{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
