using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using UnityEngine;
using Object = UnityEngine.Object;

// For the test level Shops: follows the stock of every shop, picks a room upgrade, and has a car fetched and destroyed.
public static class ShopStockCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/shop-stock.txt";
    static readonly System.Text.StringBuilder log = new();

    public static string Run() => Begin(PickUpgrades, WatchCar, WatchStock);
    public static string Stock() => Begin(WatchStock);

    static string Begin(params Func<Task>[] parts)
    {
        System.IO.File.Delete(Result);
        log.Clear();
        _ = Record(parts);
        return "started";
    }

    static async Task Record(Func<Task>[] parts)
    {
        Application.logMessageReceived += Listen;
        try
        {
            foreach (var part in parts)
            {
                await part();
                Save();
            }
        }
        catch (Exception problem) { log.AppendLine("FAILED " + problem); }
        Application.logMessageReceived -= Listen;
        Time.timeScale = 1f;
        log.AppendLine("DONE");
        Save();
    }

    static void Save() => System.IO.File.WriteAllText(Result, log.ToString());

    static void Listen(string message, string trace, LogType kind)
    {
        if (kind is LogType.Exception or LogType.Error)
            log.AppendLine($"ERROR {message} {string.Join(" | ", trace.Split('\n').Take(3))}");
    }

    static object Get(object from, string path)
    {
        foreach (string name in path.Split('.'))
            from = from == null ? null : Read(from, name);
        return from;
    }

    static object Read(object from, string name)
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

    static object Call(object on, string name, params object[] with) => on.GetType().GetMethods(Any)
        .First(method => method.Name == name && method.GetParameters().Length == with.Length).Invoke(on, with);

    static Building_Normal_Service[] Shops() => Object.FindObjectsByType<Building_Normal_Service>().Where(one => (bool)Get(one, "IsShop")).ToArray();
    static Citizen_Civilian[] People() => WorldObjects.People.OfType<Citizen_Civilian>().Where(one => one != null).ToArray();

    static async Task WatchStock()
    {
        Time.timeScale = 15f;
        var last = Shops().ToDictionary(shop => shop, Count);
        var sold = Shops().ToDictionary(shop => shop, _ => 0);
        var staffed = Shops().ToDictionary(shop => shop, _ => 0);
        int rounds = 0, looks = 0, empty = 0, starving = 0, seen = 0;
        for (float until = Time.time + 420f; Time.time < until;)
        {
            await Awaitable.WaitForSecondsAsync(.5f);
            rounds++;
            foreach (var shop in Shops())
            {
                staffed[shop] += (bool)Get(shop, "IsStaffed") ? 1 : 0;
                int now = Count(shop);
                if (now < last[shop])
                    sold[shop] += last[shop] - now;
                last[shop] = now;
                looks++;
                empty += now == 0 ? 1 : 0;
            }
            foreach (var person in People())
            {
                seen++;
                starving += (float)Get(person.Needs, "HungryFor") > 60f ? 1 : 0;
            }
        }
        foreach (var shop in Shops())
            log.AppendLine($"{shop.name}: {last[shop]} / {Get(shop, "StockLimit")}, sold about {sold[shop]}, staffed {100f * staffed[shop] / rounds:0}% of the time");
        log.AppendLine($"{People().Length} people, empty {100f * empty / looks:0}% of the time, hungry for over a minute {100f * starving / seen:0}%");
    }

    static IReadOnlyList<InteriorRoom> Rooms(Building building) => (IReadOnlyList<InteriorRoom>)Get(building, "InteriorRooms");

    static int Count(Building_Normal_Service shop) => (int)Get(shop, "Stock.Count");

    static async Task WatchCar()
    {
        var shop = Object.FindObjectsByType<Building_Normal_Service_Store>().OrderByDescending(one => (int)Get(one, "Footprint")).First();
        var type = typeof(Building).Assembly.GetType("Buildings.ShopType");
        Call(shop, "ChangeTo", type.GetField("Dealership", Any).GetValue(null));
        log.AppendLine($"{shop.name} is now {Get(shop, "DisplayName")}");
        int before = Count(shop);
        Citizen_Civilian owner = null;
        for (float until = Time.time + 240f; Time.time < until && owner == null;)
        {
            await Awaitable.NextFrameAsync();
            owner = People().FirstOrDefault(one => (string)Get(one, "Car.Whereabouts") == "driving");
        }
        if (owner == null)
        {
            log.AppendLine("nobody drove");
            return;
        }
        Time.timeScale = 1f;
        log.AppendLine($"{owner.name} drives to {owner.CurrentAction}, stock was {before}, owners {People().Count(one => one.Needs.OwnsCar)}");
        ScreenCapture.CaptureScreenshot("Temp/car-drives.png");
        await Awaitable.WaitForSecondsAsync(.3f);
        var place = ((Component)Get(owner, "Car.vehicle")).transform.position;
        Call(owner, "StrikeCar", (Vector2)place, .5f);
        await Awaitable.WaitForSecondsAsync(.5f);
        log.AppendLine($"after the blow: owns {owner.Needs.OwnsCar}, car {Get(owner, "Car") != null}, riding {Get(owner, "Travel.Riding")}, in building {owner.inBuilding}, action {owner.CurrentAction}, status {owner.stats.CurrentStatus}");
        Time.timeScale = 15f;
        for (float until = Time.time + 240f; Time.time < until && !owner.Needs.OwnsCar;)
            await Awaitable.NextFrameAsync();
        log.AppendLine($"fetched another {owner.Needs.OwnsCar}");
    }

    static async Task PickUpgrades()
    {
        Time.timeScale = 1f;
        var game = GameHandler.Instance;
        game.gamePoints = 20;
        var shop = Object.FindObjectsByType<Building_Normal_Service_Store>().OrderByDescending(one => Rooms(one).Count).First(one => (bool)Get(one, "Open"));
        HouseInterior.Open(shop);
        await Awaitable.WaitForSecondsAsync(1.6f);
        var room = Rooms(shop)[0];
        var view = Object.FindAnyObjectByType<HouseInterior>();
        Call(Get(view, "inspector"), "Select", room);
        Press("Room action");
        await Picture("shop-room-choice");
        Press("More stock");
        room.FinishWork();
        Press("Room action");
        await Awaitable.NextFrameAsync();
        Press("More workers");
        room.FinishWork();
        await Awaitable.WaitForSecondsAsync(1f);
        await Picture("shop-room-after");
        Call(view, "LeaveFor", (Action)(() => { }));
        log.AppendLine($"level {room.Level}, limit {Get(shop, "StockLimit")}, posts {Get(shop, "Posts")}, points {game.gamePoints}");
        log.AppendLine(((string)typeof(Building).Assembly.GetType("BuildingActionProvider").GetMethods(Any)
            .First(method => method.Name == "Describe" && method.GetParameters()[0].ParameterType == typeof(Building)).Invoke(null, new object[] { shop })).Replace("\n", " / "));
    }

    static void Press(string name) => Object.FindObjectsByType<UnityEngine.UI.Button>().First(button => button.name == name && button.isActiveAndEnabled).onClick.Invoke();

    static async Task Picture(string name)
    {
        await Awaitable.WaitForSecondsAsync(.4f);
        ScreenCapture.CaptureScreenshot($"Temp/{name}.png");
        await Awaitable.WaitForSecondsAsync(.4f);
    }
}
