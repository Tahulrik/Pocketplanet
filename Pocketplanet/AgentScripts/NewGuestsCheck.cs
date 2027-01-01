using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Buildings;
using Citizens;
using UnityEngine;
using Object = UnityEngine.Object;

// Brings the architect, the walker, the villain, the gamer and two of the old team, and tries what each of them does.
public static class NewGuestsCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/new-guests.txt";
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
        new GameObject("new guests").AddComponent<Host>().StartCoroutine(Live());
        return "started";
    }

    static int Points => GameHandler.Instance.gamePoints;
    static object Visitors => Get(Game.GetType("CityGuests"), "Current");
    static object Price(int level) => Call(Game.GetType("Buildings.LevelRules"), "PriceOf", level);

    static IEnumerator Live()
    {
        var home = Object.FindObjectsByType<Building>().First(each => each.name.StartsWith("TimeMachine"));
        Say($"prices before {Price(2)} {Price(3)}");
        var archie = Bring("Guest_Archie", home);
        Say($"with Archie {Price(2)} {Price(3)}");
        Bring("Guest_Baroness", home);
        Say($"meteor: {Play("Meteor")}, plans left {Get(Visitors, "FoiledAttacks")}");
        var pip = Bring("Guest_Pip", home);
        Say($"volcanoes rest {Get(Game.GetType("PocketPlanet.Planet.Volcano") ?? Type.GetType("PocketPlanet.Planet.Volcano, PocketPlanet.Planet"), "AllRest")}, happiness {Get(Visitors, "Happiness")}");
        // The vaults of this level are overfull, and then nobody can give any points.
        typeof(GameHandler).GetField("gamePoints", Any).SetValue(GameHandler.Instance, 0);
        int before = Points;
        var maker = Bring("Special_Charector_Ulrik", home);
        Bring("Niklas Gedsted", home);
        var stay = Get(maker, "Stay");
        stay.GetType().GetProperty("SecondsLeft", Any).SetValue(stay, 180.3f);
        yield return new WaitForSeconds(1f);
        Say($"a maker gave {Points - before}");
        yield return Look(maker, "guests-together");
        var gamer = Bring("Guest_PlayerOne", home);
        before = Points;
        Time.timeScale = 5f;
        for (int i = 0; i < 3; i++)
        {
            yield return new WaitForSeconds(20f);
            Say($"pip {Doing(pip)}, gamer {Doing(gamer)}, archie {Doing(archie)}, points {Points - before}, homes {string.Join(" ", gamer == null ? Array.Empty<string>() : gamer.Visited().ToArray())}");
        }
        Time.timeScale = 1f;
        if (gamer != null)
            yield return Look(gamer, "guest-gamer");
        Say("DONE");
    }

    static string[] Visited(this Citizen_Guest guest) => ((System.Collections.Generic.IEnumerable<string>)Get(guest, "Visited")).ToArray();
    static string Doing(Citizen_Guest guest) => guest == null ? "gone" : guest.CurrentAction?.GetType().Name ?? "nothing";

    static IEnumerator Look(Citizen_Guest guest, string name)
    {
        GameHandler.Instance.CameraController.Follow(guest.transform);
        yield return new WaitForSeconds(2.5f);
        yield return new WaitForEndOfFrame();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        File.WriteAllBytes($"Temp/{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }

    static Citizen_Guest Bring(string key, Building home)
    {
        var profile = Call(Game.GetType("GuestProfile"), "Of", key);
        var guest = (Citizen_Guest)Call(typeof(Citizen_Guest), "Create", key, profile, home);
        typeof(Citizen_Guest).GetMethod("BeginStay", Any).Invoke(guest, null);
        return guest;
    }

    static object Play(string happening) =>
        Call(Game.GetType("BankEventHandler"), "Play", Enum.Parse(Game.GetType("BudgetEvent"), happening), GameHandler.Instance);

    static object Call(Type type, string name, params object[] with) => type.GetMethod(name, Any).Invoke(null, with);
    static object Get(object from, string name) => from is Type type ? type.GetProperty(name, Any).GetValue(null) : from.GetType().GetProperty(name, Any).GetValue(from);
}
