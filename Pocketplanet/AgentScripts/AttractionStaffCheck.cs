using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Buildings;
using Citizens;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Waits until every attraction has a worker, looks at the worker and visitors of the casino from the inside, and closes its work slot. Needs the test level with every building.
public static class AttractionStaffCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly StringBuilder log = new();

    sealed class Host : MonoBehaviour { }

    static void Say(string line)
    {
        log.AppendLine($"{Time.time,5:0} {line}");
        File.WriteAllText("Temp/staff.txt", log.ToString());
    }

    static object Get(object from, string path)
    {
        foreach (string name in path.Split('.'))
        {
            object next = null;
            for (var type = from?.GetType(); type != null; type = type.BaseType)
                if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property) { next = property.GetValue(from); break; }
                else if (type.GetField(name, Any | BindingFlags.DeclaredOnly) is { } field) { next = field.GetValue(from); break; }
            from = next;
        }
        return from;
    }

    static object Post(Building place) => ((IEnumerable)Get(place, "Staff.Posts"))?.Cast<object>().FirstOrDefault();
    static Citizen_Civilian Worker(Building place) => Post(place) is { } post ? Get(post, "Worker.Person") as Citizen_Civilian : null;
    static bool AtWork(Building place) => Post(place) is { } post && Get(post, "Worker.AtWork") is true;
    static string State(Building place) => $"{place.name}: worker {(Worker(place) ? Worker(place).name : "-")}, at work {AtWork(place)}, takes visitors {Get(place, "TakesVisitors")}, inside {place.PeopleInside.Count}";

    public static string Run()
    {
        log.Clear();
        File.Delete("Temp/staff.txt");
        Application.logMessageReceived += (message, trace, kind) =>
        {
            if (kind is LogType.Exception or LogType.Error)
                Say($"ERROR {message} {string.Join(" | ", trace.Split('\n').Take(3))}");
        };
        new GameObject("staff check").AddComponent<Host>().StartCoroutine(Live());
        return "started";
    }

    static IEnumerator Live()
    {
        var places = Object.FindObjectsByType<AttractionBuilding>();
        foreach (var place in places)
            Say("first  " + State(place));
        var casino = places.First(place => place.name.StartsWith("Casino"));
        yield return new WaitForSeconds(2f);
        Send(casino);
        Time.timeScale = 10f;
        float end = Time.time + 200f;
        while (Time.time < end && !places.All(AtWork))
            yield return null;
        Time.timeScale = 1f;
        foreach (var place in places)
            Say("later  " + State(place));
        Say("interior opens: " + HouseInterior.Open(casino));
        yield return new WaitForSecondsRealtime(1.5f);
        yield return Shoot("staff-rooms");
        var view = Object.FindAnyObjectByType<HouseInterior>();
        var portraits = (IDictionary)Get(view, "household.portraits");
        if (Worker(casino) is { } worker && portraits != null && portraits.Contains(worker.gameObject))
        {
            ((RectTransform)Get(portraits[worker.gameObject], "Root")).GetComponentInChildren<Button>().onClick.Invoke();
            yield return new WaitForSecondsRealtime(1f);
            yield return Shoot("staff-person");
        }
        else
            Say("FAILED: the worker has no portrait");
        Object.Destroy(view.gameObject);
        Decide(casino, "Closed");
        yield return new WaitForSeconds(1.5f);
        Say("slot closed  " + State(casino));
        typeof(AttractionBuilding).GetField("attendedUntil", Any).SetValue(casino, 0f);
        Say("a while later " + State(casino));
        Say("DONE");
    }

    // Moves somebody who can get there from another job, as the player would.
    static void Send(Building place)
    {
        var connected = typeof(Building).Assembly.GetType("Citizens.Reach").GetMethod("Connected", Any);
        var homes = (System.Func<float, bool>)typeof(Building).Assembly.GetType("BuildingArrival").GetMethod("ResidentsReach", Any).Invoke(null, null);
        var arc = typeof(Building).Assembly.GetType("Citizens.Reach").GetMethod("ArcOf", Any);
        foreach (var each in Object.FindObjectsByType<AttractionBuilding>())
            Say($"{each.name} stands where residents get to: {homes((float)arc.Invoke(null, new object[] { each }))}");
        bool CanCome(Citizen_Civilian person) => (bool)connected.Invoke(null, new object[] { person, place });
        var people = Object.FindObjectsByType<Citizen_Civilian>(FindObjectsInactive.Include).Where(person => person.HomeBuilding != null).ToList();
        foreach (var each in Object.FindObjectsByType<AttractionBuilding>())
            Say($"{each.name}: {people.Count(person => (bool)connected.Invoke(null, new object[] { person, each }))} of {people.Count} people can get there");
        Say($"without a job {people.Count(person => Get(person, "Job") == null)}");
        // Nobody lives on the casino's island in this level, so somebody is brought over.
        var chosen = people.Where(person => Get(person, "Job") == null).OrderByDescending(CanCome).First();
        chosen.CurrentAction?.StopAction();
        chosen.transform.position = place.transform.position;
        Say($"{chosen.name} had job {Get(Get(chosen, "Job"), "Place")}, kept: " + Post(place).GetType().GetMethod("TryKeep", Any).Invoke(Post(place), new object[] { chosen }));
    }

    static void Decide(Building place, string rule)
    {
        var set = Post(place).GetType().GetMethod("SetRule", Any);
        set.Invoke(Post(place), new[] { System.Enum.Parse(set.GetParameters()[0].ParameterType, rule) });
    }

    static IEnumerator Shoot(string name)
    {
        yield return new WaitForEndOfFrame();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes($"Temp/{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
