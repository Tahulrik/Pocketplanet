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

// Tries turning back time, the thief, the ninja and sending the time machine away. Needs the test level with every building.
public static class GuestPowersCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/guestpowers.txt";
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
        for (var type = from.GetType(); type != null; type = type.BaseType)
        {
            if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property)
                return property.GetValue(from);
            if (type.GetField(name, Any | BindingFlags.DeclaredOnly) is { } field)
                return field.GetValue(from);
        }
        return null;
    }

    static object Call(Type type, object on, string name, params object[] with) => type.GetMethod(name, Any).Invoke(on, with);

    public static string Run()
    {
        log.Clear();
        File.Delete(Result);
        Application.logMessageReceived += (message, trace, kind) =>
        {
            if (kind is LogType.Exception or LogType.Error)
                Say($"ERROR {message} {string.Join(" | ", trace.Split('\n').Take(3))}");
        };
        new GameObject("guest powers check").AddComponent<Host>().StartCoroutine(Live());
        return "started";
    }

    static Citizen_Guest Bring(string key, object home)
    {
        var profile = Call(Game.GetType("GuestProfile"), null, "Of", key);
        var guest = (Citizen_Guest)Call(typeof(Citizen_Guest), null, "Create", key, profile, home);
        Call(typeof(Citizen_Guest), guest, "BeginStay");
        return guest;
    }

    static List<CitizenBehaviour> People() => Object.FindObjectsByType<CitizenBehaviour>(FindObjectsInactive.Include).ToList();
    static float Money() => People().Where(person => person is Citizen_Civilian).Sum(person => person.stats.MoneyAmount);

    static IEnumerator Live()
    {
        Call(Game.GetType("BuildingArrival"), null, "TryArrive", Game.GetType("ArrivalGroup").GetField("TimeTraveler", Any).GetValue(null));
        yield return new WaitForSeconds(8f);
        var box = Object.FindAnyObjectByType<TimeMachine>();
        Say($"box ready {box.IsOperational}, guest {Get(box, "Guest")}");
        Say("needs: " + string.Join(", ", ((IEnumerable)Call(Game.GetType("Buildings.BuildingNeeds"), null, "Of", box)).Cast<object>().Select(need => Get(need, "Kind"))));
        var actions = (IEnumerable)Call(Game.GetType("BuildingActionProvider"), Activator.CreateInstance(Game.GetType("BuildingActionProvider"), true), "ActionsFor", box.gameObject);
        Say("menu: " + string.Join(", ", actions.Cast<object>().Select(action => Get(action, "Label"))));

        var house = Object.FindObjectsByType<Building_Normal_Residence>().First(each => each.IsOperational && !each.IsAbandoned);
        for (int i = 0; i < 2; i++)
        {
            house.TakeDamage(house.MaxHealth * 20f);
            yield return null;
            Say($"house destroyed {i + 1}: stands {house != null}" + (house != null ? $", health {house.Health}/{house.MaxHealth}, fire {house.IsOnFire}" : ""));
        }

        float before = Money();
        var thief = Bring("Tronald Dump", box);
        Time.timeScale = 4f;
        for (int i = 0; i < 12; i++)
        {
            yield return new WaitForSeconds(10f);
            if (i % 4 == 3)
                Say($"thief has {thief.stats.MoneyAmount:0.0}, does {thief.CurrentAction}");
        }
        Say($"citizens had {before:0}, have {Money():0}");
        Time.timeScale = 1f;

        var ninja = Bring("Ninja_01", box);
        yield return new WaitForSeconds(1f);
        Say("crime: " + Call(Game.GetType("CrimeEvents"), null, "StartExtortion") + ", " + Call(Game.GetType("CrimeEvents"), null, "StartMugging"));
        Time.timeScale = 3f;
        bool shot = false;
        for (float waited = 0; waited < 150f && People().Any(person => person is Citizen_Criminal); waited += Time.deltaTime)
        {
            if (!shot && ninja.CurrentAction?.GetType().Name == "CriminalTakedown" && !ninja.CurrentAction.CurrentActionTarget.GetComponent<CitizenBehaviour>().inBuilding)
            {
                shot = true;
                Time.timeScale = 1f;
                GameHandler.Instance.CameraController.Follow(ninja.transform);
                yield return new WaitForSeconds(.9f);
                yield return Shoot("ninja");
                Time.timeScale = 3f;
            }
            yield return null;
        }
        Time.timeScale = 1f;
        Say($"criminals left {People().Count(person => person is Citizen_Criminal)}, ninja does {ninja.CurrentAction}, caught one outside {shot}");

        Call(typeof(TimeMachine), box, "SendAway");
        yield return new WaitForSeconds(3f);
        Say($"leaving: box {box != null}, traveler {People().Any(person => person is Citizen_Guest && person.name.Contains("Doctor"))}");
        yield return new WaitForSeconds(4f);
        Say($"gone: box {box == null}, guests {People().Count(person => person is Citizen_Guest)}");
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
