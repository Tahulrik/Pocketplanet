using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Lets King Pingu and Queen Kanguu come, watches whether they stay together, saves to a file of its own in Temp, loads it, and waits until both are gone.
public static class RoyalCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/royals.txt";
    const bool TripOnly = true;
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
        if (!TripOnly)
            yield return Reload();
        var resort = Object.Instantiate(Resources.Load<GameObject>("Buildings/Landmarks/Resort"),
            PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(3f, 0f)), Quaternion.identity).GetComponent<Resort>();
        for (int i = 0; i < 3; i++)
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
        var suite = ((IEnumerable)Get(suites, "All")).Cast<object>().First();
        Call(Game.GetType("GuestArrival"), null, "Receive", Call(Game.GetType("GuestProfile"), null, "Of", "Guest_Pingu"), suite);
        Say($"here: {Guests()} | {Call(suite.GetType(), suite, "Describe")}");
        GameHandler.Instance.CameraController.Follow(Object.FindAnyObjectByType<Citizen_Guest>().transform);
        yield return new WaitForSeconds(2.5f);
        yield return Shoot("royals");
        yield return VisitTogether();
        if (TripOnly)
        {
            SaveLocation.Trial = null;
            Say("DONE");
            yield break;
        }
        Time.timeScale = 6f;
        for (int i = 0; i < 8; i++)
        {
            yield return new WaitForSeconds(9f);
            var pair = Object.FindObjectsByType<Citizen_Guest>(FindObjectsInactive.Include);
            Say($"apart {Vector2.Distance(pair[0].transform.position, pair[^1].transform.position):0.00}, {string.Join(" and ", pair.Select(one => $"{one.name} {one.CurrentAction?.GetType().Name} {one.inBuilding}"))}, saw {((IEnumerable)Get(pair[0], "Visited")).Cast<object>().Count()}");
        }
        Time.timeScale = 1f;
        Call(Object.FindAnyObjectByType(Game.GetType("Saving.CitySaver")).GetType(), Object.FindAnyObjectByType(Game.GetType("Saving.CitySaver")), "SaveNow");
        yield return Reload();
        Say($"loaded, failed {File.Exists("Temp/guestsave/city.json.failed")}: {Guests()}");
        Time.timeScale = 15f;
        for (int i = 0; i < 9 && Object.FindAnyObjectByType<Citizen_Guest>(FindObjectsInactive.Include) != null; i++)
        {
            yield return new WaitForSeconds(75f);
            Say("later: " + Guests());
        }
        Time.timeScale = 1f;
        SaveLocation.Trial = null;
        Say("DONE");
    }

    static int Wealth() => Object.FindObjectsByType<Building>().Sum(one => (int)Get(Get(one, "Wealth"), "Level"));

    static IEnumerator VisitTogether()
    {
        var place = Object.FindObjectsByType<AttractionBuilding>().First(one => one.name.StartsWith("Casino") && (bool)Get(one, "TakesVisitors"));
        Say("casinos " + string.Join(", ", Object.FindObjectsByType<Casino>().Select(one => $"open {Get(one, "TakesVisitors")}")));
        var pair = Object.FindObjectsByType<Citizen_Guest>();
        var king = pair.First(one => one.name == "Guest_Pingu");
        int before = Wealth();
        foreach (var one in pair)
        {
            one.CurrentAction?.StopAction();
            one.transform.position = place.transform.position;
        }
        king.CurrentAction = (CitizenAction)Activator.CreateInstance(Game.GetType("Citizens.Actions.AttractionTrip"), Any, null, new object[] { king, place }, null);
        for (int i = 0; i < 5; i++)
        {
            yield return new WaitForSeconds(1f);
            Say(string.Join(" and ", pair.Select(one => $"{one.name} {one.CurrentAction?.GetType().Name} {one.inBuilding} {Vector2.Distance(one.transform.position, place.transform.position):0.0}")));
        }
        HouseInterior.Open(place);
        yield return new WaitForSeconds(1.5f);
        yield return Shoot("royals-inside");
        Say($"inside {place.PeopleInside.Count}, {Guests()}");
        foreach (var view in Object.FindObjectsByType<HouseInterior>())
            Object.Destroy(view.gameObject);
        Time.timeScale = 5f;
        yield return new WaitForSeconds(50f);
        Time.timeScale = 1f;
        Say($"afterwards wealth {before} to {Wealth()}, {Guests()}");
    }

    static IEnumerator Shoot(string name)
    {
        yield return new WaitForEndOfFrame();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes($"Temp/{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
