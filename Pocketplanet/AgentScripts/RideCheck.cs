using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Buildings;
using Citizens;
using Citizens.Actions;
using UnityEngine;
using Object = UnityEngine.Object;

// Sends residents to every attraction, counts who is seen on the rides and takes pictures. Needs the test level with every building.
public static class RideCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/rides.txt";
    const int Visitors = 8;
    static readonly Assembly Game = typeof(Building).Assembly;
    // Leave some out for a shorter run.
    static readonly string[] Places = { "ThemePark", "ThemePark", "ThemePark" };
    const bool WaitsUntilTheyLeave = false;
    static readonly StringBuilder log = new();

    sealed class Host : MonoBehaviour { }

    static void Say(string line)
    {
        log.AppendLine(line);
        File.WriteAllText(Result, log.ToString());
    }

    public static string Run()
    {
        log.Clear();
        File.Delete(Result);
        Application.logMessageReceived += (message, trace, kind) =>
        {
            if (kind is LogType.Exception or LogType.Error)
                Say($"ERROR {message} {string.Join(" | ", trace.Split('\n').Take(3))}");
        };
        new GameObject("ride check").AddComponent<Host>().StartCoroutine(Live());
        return "started";
    }

    static IEnumerator Live()
    {
        foreach (string name in Places)
        {
            var place = Object.FindObjectsByType<AttractionBuilding>().First(each => each.name.StartsWith(name));
            int level = name != "ThemePark" ? 1 : (int)Get(Get(place, "Growth"), "Level");
            yield return Visit(place, name + level);
            if (name == "ThemePark" && level < 3)
                typeof(ThemePark).GetInterface("IGrows", false)?.GetMethod("Grow").Invoke(place, null);
            if (name == "ThemePark" && level < 3 && (int)Get(Get(place, "Growth"), "Level") == level)
                Call(place, "Buildings.IGrows.Grow");
        }
        var goers = People().Count(person => person.CurrentAction?.GetType().Name == "AttractionTrip");
        Time.timeScale = 6f;
        int seen = 0;
        for (int i = 0; i < 2; i++)
        {
            yield return new WaitForSeconds(6f);
            seen = Mathf.Max(seen, People().Count(person => person.CurrentAction?.GetType().Name == "AttractionTrip"));
        }
        Time.timeScale = 1f;
        Say($"on a trip by their own choice, at most {seen} at once of {People().Length} (right after the check {goers})");
        Say("DONE");
    }

    static Citizen_Civilian[] People() => Object.FindObjectsByType<Citizen_Civilian>(FindObjectsInactive.Include);

    static IEnumerator Visit(AttractionBuilding place, string name)
    {
        var crowd = People().Where(person => person.stats.CurrentStatus == Status.Alive && (!person.inBuilding || person.CurrentAction is BuildingVisit)).Take(Visitors).ToArray();
        foreach (var person in crowd)
            person.CurrentAction?.StopAction();
        yield return new WaitForSeconds(1.5f);
        foreach (var person in crowd)
        {
            person.CurrentAction?.StopAction();
            person.transform.position = place.transform.position;
            person.CurrentAction = (CitizenAction)Activator.CreateInstance(Game.GetType("Citizens.Actions.AttractionTrip"), Any, null, new object[] { person, place }, null);
        }
        Game.GetType("ArrivalNotice").GetMethod("VisitBuilding", Any).Invoke(null, new object[] { place });
        yield return new WaitForSeconds(4f);
        for (int shot = 1; shot <= 3; shot++)
        {
            yield return new WaitForSeconds(4.3f);
            Say($"{name}: {crowd.Length} sent, {place.PeopleInside.Count} inside, {place.GetComponentsInChildren<Transform>().Count(part => part.name == "Rider")} seen");
            yield return Shoot($"ride-{name}-{shot}");
        }
        if (!WaitsUntilTheyLeave)
            yield break;
        yield return new WaitForSeconds(36f);
        Say($"{name} afterwards: {place.PeopleInside.Count} inside, {place.GetComponentsInChildren<Transform>(true).Count(part => part.name == "Rider")} riders left");
    }

    static object Get(object from, string name)
    {
        for (var type = from.GetType(); type != null; type = type.BaseType)
            if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property)
                return property.GetValue(from);
        return null;
    }

    static void Call(object on, string name) => on.GetType().GetMethod(name, Any)?.Invoke(on, null);

    static IEnumerator Shoot(string name)
    {
        yield return new WaitForEndOfFrame();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes($"Temp/{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
