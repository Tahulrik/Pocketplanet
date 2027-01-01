using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Buildings;
using Citizens;
using Citizens.Actions;
using UnityEngine;
using Object = UnityEngine.Object;

// Sends residents into the casino, the circus, the pyramid and the observatory, looks at each from the outside and the inside, and lets the circus leave. Needs the test level with every building.
public static class AttractionInsideCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/inside.txt";
    const int Visitors = 6;
    static readonly Assembly Game = typeof(Building).Assembly;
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
        new GameObject("inside check").AddComponent<Host>().StartCoroutine(Live());
        return "started";
    }

    static IEnumerator Live()
    {
        var group = Game.GetType("ArrivalGroup").GetField("Circus", Any).GetValue(null);
        if (Object.FindAnyObjectByType<Circus>() == null)
        {
            Say("circus arrives: " + Game.GetType("BuildingArrival").GetMethod("TryArrive", Any).Invoke(null, new[] { group }));
            yield return new WaitForSeconds(8f);
        }
        foreach (string name in new[] { "GardenPyramid", "StarObservatory", "Circus", "Casino" })
        {
            var place = Object.FindObjectsByType<AttractionBuilding>().First(each => each.name.StartsWith(name));
            yield return Visit(place, name);
        }
        yield return LetCircusLeave();
        Say("DONE");
    }

    static IEnumerator Visit(AttractionBuilding place, string name)
    {
        var crowd = Object.FindObjectsByType<Citizen_Civilian>(FindObjectsInactive.Include)
            .Where(person => person.stats.CurrentStatus == Status.Alive && (!person.inBuilding || person.CurrentAction is BuildingVisit)).Take(Visitors).ToArray();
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
        int levels = place is GrowingAttraction ? 3 : 1;
        for (int level = 1; level <= levels; level++)
        {
            yield return Shoot($"out-{name}{level}");
            bool open = HouseInterior.Open(place);
            yield return new WaitForSecondsRealtime(1.5f);
            yield return Shoot($"in-{name}{level}");
            Say($"{name} level {level}: {crowd.Length} sent, {place.PeopleInside.Count} inside, opens {open}, riders outside {place.GetComponentsInChildren<Transform>().Count(part => part.name == "Rider")}");
            foreach (var view in Object.FindObjectsByType<HouseInterior>())
                Object.Destroy(view.gameObject);
            yield return new WaitForSeconds(1f);
            if (level < levels)
                typeof(GrowingAttraction).GetMethod("Buildings.IGrows.Grow", Any).Invoke(place, null);
            yield return new WaitForSeconds(1f);
        }
    }

    static IEnumerator LetCircusLeave()
    {
        var circus = Object.FindAnyObjectByType<Circus>();
        typeof(Circus).GetField("secondsLeft", Any).SetValue(circus, .1f);
        Game.GetType("ArrivalNotice").GetMethod("VisitBuilding", Any).Invoke(null, new object[] { circus });
        yield return new WaitForSeconds(3f);
        Time.timeScale = 8f;
        for (int i = 0; i < 60 && circus.PeopleInside.Count > 0; i++)
            yield return new WaitForSeconds(1f);
        yield return new WaitForSeconds(3f);
        Say($"watched and empty ({circus.PeopleInside.Count} inside): still there {circus != null}");
        var far = Object.FindObjectsByType<AttractionBuilding>().OrderByDescending(each => Vector2.Distance(each.transform.position, circus.transform.position)).First();
        Game.GetType("ArrivalNotice").GetMethod("VisitBuilding", Any).Invoke(null, new object[] { far });
        yield return new WaitForSeconds(12f);
        Time.timeScale = 1f;
        Say($"unwatched: gone {circus == null}");
    }

    static IEnumerator Shoot(string name)
    {
        yield return new WaitForEndOfFrame();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes($"Temp/{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
