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

// Lets the time of a guest on a ride and of the circus run out while the player is looking, and then looks away. Needs the test level with every building.
public static class UnseenCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly Assembly Game = typeof(Building).Assembly;
    static readonly StringBuilder log = new();

    sealed class Host : MonoBehaviour { }

    static void Say(string line)
    {
        log.AppendLine($"{Time.time,5:0} {line}");
        File.WriteAllText("Temp/unseen.txt", log.ToString());
    }

    public static string Run()
    {
        log.Clear();
        File.Delete("Temp/unseen.txt");
        Application.logMessageReceived += (message, trace, kind) =>
        {
            if (kind is LogType.Exception or LogType.Error)
                Say($"ERROR {message} {string.Join(" | ", trace.Split('\n').Take(3))}");
        };
        new GameObject("unseen check").AddComponent<Host>().StartCoroutine(Live());
        return "started";
    }

    static void LookAt(Building place) =>
        Game.GetType("ArrivalNotice").GetMethod("VisitBuilding", Any).Invoke(null, new object[] { place });

    static IEnumerator Live()
    {
        yield return new WaitForSeconds(2f);
        var places = Object.FindObjectsByType<AttractionBuilding>();
        var park = places.First(place => place is ThemePark);
        var zoo = places.First(place => place.name.StartsWith("Zoo"));
        typeof(Building).Assembly.GetType("Citizens.Jobs.LabourMarket").GetProperty("StaffNeeded", Any).SetValue(null, false);
        yield return new WaitForSeconds(1f);

        var suites = Object.FindObjectsByType<Resort>().SelectMany(resort => ((IEnumerable)Get(Get(resort, "Suites"), "All")).Cast<object>()).ToList();
        Say($"suites {suites.Count}");
        var receive = Game.GetType("GuestArrival").GetMethods(Any).Select(m => m.ToString());
        Say(string.Join("; ", receive.Where(name => !name.Contains("Object.") && !name.Contains("System.Type"))));
        var guest = Object.FindObjectsByType<Citizen_Guest>(FindObjectsInactive.Include).FirstOrDefault();
        if (guest == null)
        {
            var machine = Game.GetType("ArrivalGroup").GetField("TimeTraveler", Any).GetValue(null);
            Game.GetType("BuildingArrival").GetMethod("TryArrive", Any).Invoke(null, new[] { machine });
            yield return new WaitForSeconds(8f);
            guest = Object.FindObjectsByType<Citizen_Guest>(FindObjectsInactive.Include).FirstOrDefault();
        }
        Say($"guest {guest}");
        guest.CurrentAction?.StopAction();
        guest.transform.position = park.transform.position;
        guest.CurrentAction = (CitizenAction)System.Activator.CreateInstance(Game.GetType("Citizens.Actions.AttractionTrip"), Any, null, new object[] { guest, park }, null);
        LookAt(park);
        yield return new WaitForSeconds(4f);
        Say($"on a ride: {park.PeopleInside.Contains(guest.gameObject)}, riders {park.GetComponentsInChildren<Transform>().Count(part => part.name == "Rider")}, park unseen {Get(park, "IsUnseen")}");
        var stay = Get(guest, "Stay");
        stay.GetType().GetProperty("SecondsLeft", Any).SetValue(stay, .01f);
        yield return new WaitForSeconds(2f);
        Say($"time is up while watched: still there {guest != null}");
        LookAt(Object.FindObjectsByType<Building>().OrderByDescending(place => Vector2.Distance(place.transform.position, park.transform.position)).First());
        yield return new WaitForSeconds(3f);
        Say($"looked away: gone {guest == null}");

        var circus = Object.FindAnyObjectByType<Circus>();
        LookAt(circus);
        yield return new WaitForSeconds(3f);
        typeof(Circus).GetField("secondsLeft", Any).SetValue(circus, .01f);
        var controller = (Component)Game.GetType("CameraRig").GetProperty("Controller", Any).GetValue(null);
        var camera = (Camera)Get(controller, "MainCam");
        yield return new WaitForSeconds(1f);
        Say($"circus watched from close: still there {circus != null}, size {camera.orthographicSize:0.0}");
        controller.GetType().GetMethods(Any).First(method => method.Name == "SetZoomLevel" && method.GetParameters().Length == 1).Invoke(controller, new object[] { .1f });
        yield return new WaitForSeconds(2f);
        Say($"circus watched from far: still there {circus != null}, size {camera.orthographicSize:0.0}");
        LookAt(zoo);
        yield return new WaitForSeconds(4f);
        Say($"looked away from the circus: gone {circus == null}");

        var homes = (System.Func<float, bool>)Game.GetType("BuildingArrival").GetMethod("ResidentsReach", Any).Invoke(null, null);
        var arc = Game.GetType("Citizens.Reach").GetMethod("ArcOf", Any);
        var group = Game.GetType("ArrivalGroup").GetField("Circus", Any).GetValue(null);
        for (int i = 0; i < 4; i++)
        {
            bool came = (bool)Game.GetType("BuildingArrival").GetMethod("TryArrive", Any).Invoke(null, new[] { group });
            var fresh = Object.FindObjectsByType<Circus>().FirstOrDefault(each => each != circus);
            Say($"circus {i + 1} came {came}, where residents get to {(fresh ? homes((float)arc.Invoke(null, new object[] { fresh })) : false)}");
            if (fresh)
                Object.DestroyImmediate(fresh.gameObject);
            yield return null;
        }
        Say("DONE");
    }

    static object Get(object from, string name)
    {
        for (var type = from.GetType(); type != null; type = type.BaseType)
            if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property)
                return property.GetValue(from);
            else if (type.GetField(name, Any | BindingFlags.DeclaredOnly) is { } field)
                return field.GetValue(from);
        return null;
    }
}
