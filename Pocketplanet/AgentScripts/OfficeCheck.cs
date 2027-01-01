using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using UnityEngine;
using Object = UnityEngine.Object;

// Takes the office and the clean factory through their levels, looks into every new building, and waits for the guests to leave.
public static class OfficeCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    const string Result = "Temp/office-result.txt";
    static readonly System.Text.StringBuilder log = new();

    static bool LooksOnly;

    public static string Inside()
    {
        LooksOnly = true;
        return Begin();
    }

    public static string Run()
    {
        LooksOnly = false;
        return Begin();
    }

    static string Begin()
    {
        System.IO.File.Delete(Result);
        log.Clear();
        _ = Record();
        return "started";
    }

    static async Task Record()
    {
        Application.logMessageReceived += Listen;
        try { await Watch(); log.AppendLine("done"); }
        catch (Exception problem) { log.AppendLine("FAILED " + problem); }
        Application.logMessageReceived -= Listen;
        Time.timeScale = 1f;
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
            if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property)
                return property.GetValue(from);
        return null;
    }

    static async Task Watch()
    {
        foreach (var building in Object.FindObjectsByType<Building>().Where(one => one is CleanPlant or AttractionBuilding or Office or CleanFactory)
            .GroupBy(one => one.name).Select(group => group.First()).ToList())
        {
            await LookInside(building);
            if (building is not (Office or CleanFactory))
                continue;
            for (int level = (int)Get(building, "Level") + 1; level <= 3; level++)
            {
                building.GetType().GetInterface("Buildings.IGrows").GetMethod("Grow", Any).Invoke(building, null);
                await Awaitable.WaitForSecondsAsync(.5f);
                await LookInside(building);
            }
        }
        if (LooksOnly)
            return;
        Time.timeScale = 15f;
        await Awaitable.WaitForSecondsAsync(120f);
        foreach (var office in Object.FindObjectsByType<Office>())
            log.AppendLine($"office posts {Get(office, "Posts")}, at work {Get(Get(office, "Staff") ?? office, "Present")}");
        for (int i = 0; i < 8 && Object.FindObjectsByType<Citizen_Guest>(FindObjectsInactive.Include).Length > 0; i++)
            await Awaitable.WaitForSecondsAsync(100f);
        log.AppendLine("guests left in the city: " + Object.FindObjectsByType<Citizen_Guest>(FindObjectsInactive.Include).Length);
    }

    static async Task LookInside(Building building)
    {
        string name = building.name.Replace("(Clone)", "") + Get(building, "Level");
        bool open = HouseInterior.Open(building);
        await Awaitable.WaitForSecondsAsync(1.6f);
        await Awaitable.EndOfFrameAsync();
        var picture = ScreenCapture.CaptureScreenshotAsTexture();
        System.IO.File.WriteAllBytes($"Temp/inside-{name}.png", picture.EncodeToPNG());
        Object.Destroy(picture);
        log.AppendLine($"{name} opens {open}, posts {Get(building, "Posts")}");
        foreach (var view in Object.FindObjectsByType<HouseInterior>())
            Object.Destroy(view.gameObject);
        await Awaitable.WaitForSecondsAsync(1f);
    }
}
