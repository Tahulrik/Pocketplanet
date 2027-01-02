using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using UnityEngine;
using Object = UnityEngine.Object;

// Sends a robber and then a mobster into a test level, and writes down what the city loses. Start Starting Town or Shops first.
public static class CrimeCheck
{
    const string Result = "Temp/crime-result.txt";
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

    public static string Run()
    {
        if (!Application.isPlaying)
            return "Needs Play mode";
        System.IO.File.WriteAllText(Result, "");
        Application.logMessageReceived += Listen;
        _ = Record();
        return "started";
    }

    static void Listen(string message, string stack, LogType type)
    {
        if (type is LogType.Error or LogType.Exception)
            Say($"{type}: {message} {stack.Split('\n').FirstOrDefault(line => line.Contains("Assets/"))}");
    }

    static void Say(string line) => System.IO.File.AppendAllText(Result, $"{Time.time:0.0} {line}\n");

    static async Task Record()
    {
        try
        {
            await Awaitable.WaitForSecondsAsync(20f);
            EventHandler.TriggerRobber();
            await Watch<Citizen_Criminal_Robber>("robber");
            EventHandler.TriggerMafia();
            await Watch<Citizen_Criminal_Mafia>("mobster");
            await Awaitable.WaitForSecondsAsync(35f);
            Say("END " + City());
        }
        catch (Exception problem) { Say("FAILED " + problem); }
    }

    static async Task Watch<T>(string name) where T : Citizen_Criminal
    {
        var criminal = Object.FindObjectsByType<T>().FirstOrDefault();
        Say($"{name} from {(criminal != null ? criminal.HomeBuilding.name : "nowhere")}: {City()}");
        string last = null;
        int shots = 0;
        float limit = Time.time + 180;
        while (criminal != null && Time.time < limit)
        {
            string now = $"{criminal.CurrentAction?.GetType().Name} at {criminal.CurrentAction?.CurrentActionTarget?.name} wanted={criminal.committedCrime} inside={criminal.inBuilding} {criminal.stats.CurrentStatus}";
            if (now != last)
            {
                Say($"{name} {now}: {City()}");
                if (criminal.committedCrime && shots++ == 0)
                    await Shoot(criminal, name);
            }
            last = now;
            await Awaitable.NextFrameAsync();
        }
        Say($"{name} {(criminal == null ? "gone" : "still in town")}: {City()}");
    }

    static async Task Shoot(Component criminal, string name)
    {
        GameHandler.Instance.CameraController.FocusOn(criminal.transform);
        await Awaitable.WaitForSecondsAsync(2f);
        ScreenCapture.CaptureScreenshot($"Temp/crime-{name}.png");
    }

    static string City()
    {
        var people = Object.FindObjectsByType<Citizen_Civilian>();
        var buildings = Object.FindObjectsByType<Building_Normal>();
        return $"robbed {people.Count(IsRobbed)} of {people.Length}, wealth "
            + string.Join(" ", buildings.OrderBy(building => building.name).Select(building => $"{WealthOf(building):0.00}"));
    }

    static bool IsRobbed(Citizen_Civilian person)
    {
        var wealth = typeof(Citizen_Civilian).GetProperty("Wealth", Any).GetValue(person);
        return (bool)wealth.GetType().GetProperty("IsRobbed", Any).GetValue(wealth);
    }

    static float WealthOf(Building building)
    {
        var wealth = typeof(Building).GetProperty("Wealth", Any).GetValue(building);
        return (float)wealth.GetType().GetProperty("Value", Any).GetValue(wealth);
    }
}
