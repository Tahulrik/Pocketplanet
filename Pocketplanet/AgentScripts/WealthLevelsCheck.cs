using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using UnityEngine;
using Object = UnityEngine.Object;

// Follows the wealth levels of the people in a city, picks room upgrades in a home and shows the bank's screen.
public static class WealthLevelsCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/wealth-levels.txt";
    static readonly System.Text.StringBuilder log = new();

    public static string Run()
    {
        System.IO.File.Delete(Result);
        log.Clear();
        _ = Record();
        return "started";
    }

    static async Task Record()
    {
        Application.logMessageReceived += Listen;
        try { await Watch(); }
        catch (Exception problem) { log.AppendLine("FAILED " + problem); }
        Application.logMessageReceived -= Listen;
        Time.timeScale = 1f;
        log.AppendLine("DONE");
        System.IO.File.WriteAllText(Result, log.ToString());
    }

    static void Listen(string message, string trace, LogType kind)
    {
        if (kind is LogType.Exception or LogType.Error)
            log.AppendLine($"ERROR {message} {string.Join(" | ", trace.Split('\n').Take(3))}");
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

    static Citizen_Civilian[] People() => WorldObjects.People.OfType<Citizen_Civilian>().Where(one => one != null).ToArray();
    static int Level(Citizen_Civilian person) => (int)Get(Get(person, "Wealth"), "Level");
    static object Growth => Get(GameHandler.Instance, "wealth");

    public static string Quick()
    {
        quick = true;
        return Run();
    }

    static bool quick;

    static void Report(string when) => log.AppendLine($"{when}: levels {string.Join(" ", People().GroupBy(Level).OrderBy(g => g.Key).Select(g => $"{g.Key}:{g.Count()}"))}, city {Get(Growth, "Average"):0.0}, happiness {People().Average(one => one.mood.Happiness):0}, people {People().Length}");

    static string Info(Building building) => (string)typeof(Building).Assembly.GetType("BuildingActionProvider").GetMethods(Any)
        .First(method => method.Name == "Describe" && method.GetParameters().Length == 1 && method.GetParameters()[0].ParameterType == typeof(Building)).Invoke(null, new object[] { building });

    static async Task Watch()
    {
        var game = GameHandler.Instance;
        game.gamePoints = 30;
        Time.timeScale = 15f;
        for (int i = 0; i < (quick ? 1 : 4); i++)
        {
            await Awaitable.WaitForSecondsAsync(60f);
            Report($"{(i + 1) * 60} s");
        }
        foreach (var building in Object.FindObjectsByType<Building>().Where(one => one.GetType().GetInterface("Buildings.IGrows") != null && (bool)Get(one, "Ready")))
            for (int level = (int)Get(Get(building, "Growth") ?? building, "Level"); level < 3; level++)
                building.GetType().GetInterface("Buildings.IGrows").GetMethod("Grow", Any).Invoke(building, null);
        for (int i = 0; i < (quick ? 3 : 6); i++)
        {
            await Awaitable.WaitForSecondsAsync(60f);
            Report($"all grown +{(i + 1) * 60} s");
        }
        Time.timeScale = 1f;
        foreach (var building in Object.FindObjectsByType<Building>().GroupBy(one => one.GetType()).Select(group => group.First()))
            log.AppendLine($"-- {building.name}: {Info(building).Replace("\n", " / ")}");
        var worker = People().Where(one => one.HomeBuilding is Building_Normal_Residence home && home.Rooms.All.All(room => room.Level == 1)).OrderByDescending(Level).First();
        var house = (Building_Normal_Residence)worker.HomeBuilding;
        log.AppendLine($"worker {Get(worker, "Wealth").GetType().GetMethod("Describe").Invoke(Get(worker, "Wealth"), null)}, home holds {Get(house, "Places")}");
        HouseInterior.Open(house);
        await Awaitable.WaitForSecondsAsync(1.6f);
        var room = house.Rooms.All[2];
        Select(room);
        await Picture("room-before");
        Press("Room action");
        await Picture("room-choice");
        Press("More people");
        log.AppendLine($"under construction {room.IsUnderConstruction}, points {game.gamePoints}");
        room.FinishWork();
        Press("Room action");
        await Awaitable.NextFrameAsync();
        Press("More happiness");
        room.FinishWork();
        await Awaitable.NextFrameAsync();
        await Picture("room-after");
        log.AppendLine($"level {room.Level}, places {room.Places}, happiness {room.Bonus}, home holds {Get(house, "Places")}, residents {house.Inhabitants.Count}");
        foreach (var someone in house.Inhabitants)
            if (someone != null && someone.TryGetComponent<Citizen_Civilian>(out var member))
                typeof(Citizen_Civilian).GetProperty("LastWorkplace", Any).SetValue(member, null);
        await Awaitable.WaitForSecondsAsync(2f);
        await Picture("room-lost");
        log.AppendLine($"after losing the job: level {room.Level}, places {room.Places}, happiness {room.Bonus}");
        foreach (var view in Object.FindObjectsByType<HouseInterior>())
            Object.Destroy(view.gameObject);
        await Awaitable.WaitForSecondsAsync(3f);
        log.AppendLine($"residents later {house.Inhabitants.Count}, vacancies {Get(house, "Vacancies")}, populated {Get(house, "populated")}, takes {Get(house, "TakesResidents")}, promised {Get(house, "Places")}, homeless {People().Count(one => one.HomeBuilding == null)}");
        var shop = Object.FindObjectsByType<Building_Normal_Service_Store>().First(one => (int)Get(Get(one, "Type"), "Level") == 1 && (bool)Get(one, "Ready") && !one.IsOnFire);
        typeof(Building_Normal_Service_Store).GetMethod("Sell", Any).Invoke(shop, null);
        Time.timeScale = 15f;
        await Awaitable.WaitForSecondsAsync(100f);
        log.AppendLine($"sold shop after 100 s abandoned {shop.IsAbandoned}");
        await Awaitable.WaitForSecondsAsync(25f);
        Time.timeScale = 1f;
        log.AppendLine($"sold shop after 125 s abandoned {shop.IsAbandoned}");
        typeof(BankDialog).GetMethod("Open", Any).Invoke(null, new object[] { Object.FindAnyObjectByType<Building_Normal_Service_Bank>() });
        await Awaitable.WaitForSecondsAsync(1f);
        await Picture("bank");
        Object.Destroy(Object.FindAnyObjectByType<BankDialog>().gameObject);
    }

    static void Select(InteriorRoom room)
    {
        var view = Object.FindAnyObjectByType<HouseInterior>();
        Get(view, "inspector").GetType().GetMethod("Select").Invoke(Get(view, "inspector"), new object[] { room });
    }

    static void Press(string name)
    {
        var button = Object.FindObjectsByType<UnityEngine.UI.Button>().FirstOrDefault(one => one.name == name);
        log.AppendLine($"press {name}: {(button == null ? "missing" : button.interactable ? "ok" : "disabled")} {string.Join("|", button?.GetComponentsInChildren<UnityEngine.UI.Text>().Select(text => text.text.Replace("\n", " ")) ?? new string[0])}");
        button?.onClick.Invoke();
    }

    static async Task Picture(string name)
    {
        await Awaitable.WaitForSecondsAsync(.5f);
        await Awaitable.EndOfFrameAsync();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes($"Temp/levels-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
    }
}
