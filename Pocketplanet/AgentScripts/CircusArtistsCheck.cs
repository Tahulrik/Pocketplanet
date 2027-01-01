using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Buildings;
using Citizens;
using UnityEngine;
using Object = UnityEngine.Object;

// Lets the circus come, watches what its artists and two hotel guests do, and ends the stay.
public static class CircusArtistsCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/circus-artists.txt";
    static readonly Assembly Game = typeof(Building).Assembly;
    static readonly StringBuilder log = new();
    static readonly Dictionary<string, HashSet<string>> deeds = new();

    sealed class Host : MonoBehaviour { }

    static void Say(string line)
    {
        log.AppendLine($"{Time.realtimeSinceStartup:0} {line}");
        File.WriteAllText(Result, log.ToString());
    }

    public static string Run()
    {
        log.Clear();
        deeds.Clear();
        File.Delete(Result);
        Application.logMessageReceived += (message, trace, kind) =>
        {
            if (kind is LogType.Exception or LogType.Error)
                Say($"ERROR {message} {string.Join(" | ", trace.Split('\n').Take(3))}");
        };
        new GameObject("circus artists").AddComponent<Host>().StartCoroutine(Live());
        return "started";
    }

    static IEnumerator Live()
    {
        var group = Game.GetType("ArrivalGroup").GetField("Circus", Any).GetValue(null);
        Say("circus arrives " + Game.GetType("BuildingArrival").GetMethod("TryArrive", Any).Invoke(null, new[] { group }));
        yield return new WaitForSeconds(4f);

        var artists = Guests().ToList();
        Say($"{artists.Count} artists: {string.Join(", ", artists.Select(each => each.name))}");
        var circus = (Circus)Get(artists[0], "Home");
        var machine = Object.FindObjectsByType<Building>().First(each => each.name.StartsWith("TimeMachine"));
        var singer = Bring("Guest_Stella", machine);
        var thief = Bring("Tronald Dump", machine);
        var mender = Bring("Guest_Bolt", machine);
        var king = Bring("Guest_Pingu", machine);
        var queen = Bring("Guest_Kanguu", machine);
        var shop = Object.FindObjectsByType<Building_Normal_Service_Store>()[0];
        shop.TakeDamage(shop.MaxHealth * .3f);
        float hurt = shop.Health;
        var people = WorldObjects.People.OfType<Citizen_Civilian>().ToList();
        Say($"happiness of everybody together {people.Sum(each => each.mood.Happiness)}");
        GameHandler.Instance.CameraController.FocusOn(circus.transform);
        yield return new WaitForSeconds(2f);
        yield return Shoot("circus-artists");
        Time.timeScale = 4f;
        bool shot = false;
        float end = Time.realtimeSinceStartup + 4f;
        while (Time.realtimeSinceStartup < end)
        {
            foreach (var guest in Guests())
                Note(guest);
            if (!shot && artists.FirstOrDefault(each => each != null && each.CurrentState == ActionState.Talking) is { } speaker)
            {
                shot = true;
                Time.timeScale = 1f;
                GameHandler.Instance.CameraController.Follow(speaker.transform);
                yield return new WaitForSeconds(2f);
                yield return Shoot("circus-meeting");
                GameHandler.Instance.CameraController.StopFollowing();
                Time.timeScale = 4f;
            }
            yield return null;
        }
        foreach (var (name, done) in deeds)
            Say($"{name}: {string.Join(", ", done)}");
        foreach (var guest in Guests())
            Say($"{guest.name} met {Get(Get(guest, "Stay"), "Meetings")}, presents {Get(Get(guest, "Stay"), "Presents")}, left {Get(guest, "SecondsLeft"):0}");
        Say($"happiness of everybody together {people.Where(each => each != null).Sum(each => each.mood.Happiness)}, shop health {hurt:0} > {shop.Health:0}");
        var last = artists.First(each => each != null);
        var stay = Get(last, "Stay");
        stay.GetType().GetProperty("Meetings", Any).SetValue(stay, 7);
        typeof(Citizen_Guest).GetMethod("Meet", Any).Invoke(last, new object[] { people.First(each => each != null && !(bool)stay.GetType().GetMethod("HasMet", Any).Invoke(stay, new object[] { each })) });
        Say($"{last.name} after the last one: staying {Get(last, "IsStaying")}");
        yield return new WaitForSeconds(20f);
        Say($"and is gone: {last == null}");
        typeof(Circus).GetField("secondsLeft", Any).SetValue(circus, .1f);
        GameHandler.Instance.CameraController.FocusOn(circus.transform);
        yield return new WaitForSeconds(24f);
        if (circus != null)
            Say($"in view: inside {circus.PeopleInside.Count}, unseen {typeof(Building).GetProperty("IsUnseen", Any)?.GetValue(circus)}, artists left {artists.Count(each => each != null)}");
        var far = Object.FindObjectsByType<Building>().OrderByDescending(each => Vector2.Distance(each.transform.position, circus.transform.position)).First();
        GameHandler.Instance.CameraController.FocusOn(far.transform);
        for (int i = 0; i < 8 && circus != null; i++)
            yield return new WaitForSeconds(8f);
        Say($"circus gone {circus == null}, artists left {artists.Count(each => each != null)}");
        Time.timeScale = 1f;
        Say("DONE");
    }

    static void Note(Citizen_Guest guest)
    {
        if (!deeds.TryGetValue(guest.name, out var done))
            deeds[guest.name] = done = new HashSet<string>();
        if (guest.CurrentAction is { } action)
            done.Add(action.GetType().Name);
    }

    static IEnumerable<Citizen_Guest> Guests() => Object.FindObjectsByType<Citizen_Guest>().Where(each => !each.name.StartsWith("Doctor"));

    static Citizen_Guest Bring(string key, Building home)
    {
        var profile = Game.GetType("GuestProfile").GetMethod("Of", Any).Invoke(null, new object[] { key });
        var guest = (Citizen_Guest)typeof(Citizen_Guest).GetMethod("Create", Any).Invoke(null, new[] { key, profile, home });
        typeof(Citizen_Guest).GetMethod("BeginStay", Any).Invoke(guest, null);
        return guest;
    }

    static IEnumerator Shoot(string name)
    {
        yield return new WaitForEndOfFrame();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes($"Temp/{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }

    static object Get(object from, string name) => from.GetType().GetProperty(name, Any).GetValue(from);
}
