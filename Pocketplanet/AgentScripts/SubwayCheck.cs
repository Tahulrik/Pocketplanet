using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Lets a town on three continents live for ten minutes of game time and reports anyone in the sea or stuck.
public static class SubwayCheck
{
    const float GameSeconds = 600;
    const float Patience = 60;
    const float LongestRide = 180;
    const string Result = "Temp/subway-check.txt";

    static PlanetFrame frame;
    static LandMap land;
    static readonly List<string> problems = new();

    // The run outlasts the command's time limit, so the result goes to Temp/subway-check.txt.
    public static string Run() => Begin(3, false);
    public static string WithoutStations() => Begin(0, false);
    public static string LosingAStation() => Begin(3, true);

    static string Begin(int stations, bool demolish)
    {
        System.IO.File.Delete(Result);
        _ = Write(stations, demolish);
        return "Started, see " + Result;
    }

    static async Task Write(int stations, bool demolish)
    {
        string text;
        try
        {
            text = await Live(stations, demolish);
        }
        catch (System.Exception problem)
        {
            text = problem.ToString();
        }
        System.IO.File.WriteAllText(Result, text);
    }

    static async Task<string> Live(int stations, bool demolish)
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        problems.Clear();
        frame = PlanetHost.Active.Planet.Frame;
        land = new LandMap(PlanetHost.Active.Planet.Surface.Profile);
        var built = BuildTown(stations);
        await Awaitable.WaitForSecondsAsync(1);
        Application.logMessageReceived += Note;
        var last = new Dictionary<CitizenBehaviour, (float arc, object action, float since)>();
        var riding = new Dictionary<CitizenBehaviour, float>();
        int trips = 0, inSea = 0;
        float longest = 0;
        var stuck = new HashSet<string>();
        float start = Time.time;
        Time.timeScale = 12;
        try
        {
            while (Time.time < start + GameSeconds)
            {
                await Awaitable.NextFrameAsync();
                if (demolish && Time.time > start + GameSeconds / 2)
                {
                    demolish = false;
                    built[0].Kill();
                }
                foreach (var person in WorldObjects.People)
                {
                    if (person == null || person is Citizen_Blockman)
                        continue;
                    var spot = frame.ToCoord(person.transform.position);
                    if (spot.Height > -1 && land.IsSea(spot.Arc))
                        inSea++;
                    if (spot.Height < -1.5f)
                    {
                        riding.TryAdd(person, Time.time);
                        longest = Mathf.Max(longest, Time.time - riding[person]);
                        if (Time.time - riding[person] > LongestRide)
                            stuck.Add(person.GetType().Name + " underground");
                    }
                    else if (riding.Remove(person))
                        trips++;
                    if (!last.TryGetValue(person, out var before) || Mathf.Abs(before.arc - spot.Arc) > .01f || before.action != person.CurrentAction)
                        last[person] = (spot.Arc, person.CurrentAction, Time.time);
                    else if (Time.time - before.since > Patience && !person.inBuilding && !IsWaitingForPower(person) && person.stats.CurrentStatus == Status.Alive)
                        stuck.Add($"{person.GetType().Name} {person.CurrentAction?.GetType().Name ?? "no action"} home={(person.HomeBuilding == null ? "none" : person.HomeBuilding.name)} {person.CurrentState} {person.CurrentSubState} stunned={person.isStunned} height={spot.Height:0.0} arc={spot.Arc:0.0} homeWorks={person.HomeBuilding != null && person.HomeBuilding.IsOperational} at {Time.time - start:0}");
                }
            }
        }
        finally
        {
            Time.timeScale = 1;
            Application.logMessageReceived -= Note;
        }
        return $"people {WorldObjects.People.Count}, trips {trips}, longest {longest:0} s, in the sea {inSea}, stuck {stuck.Count} [{string.Join("; ", stuck.Take(8))}], errors {problems.Count} [{string.Join("; ", problems.Distinct().Take(4))}]";
    }

    static bool IsWaitingForPower(CitizenBehaviour person) => person.HomeBuilding != null && !person.HomeBuilding.IsOperational;

    static void Note(string message, string trace, LogType type)
    {
        if (type is LogType.Error or LogType.Exception)
            problems.Add(message + " @ " + trace.Split('\n')[0]);
    }

    static List<Building> BuildTown(int stations)
    {
        var all = Resources.LoadAll<GameObject>("Buildings");
        GameObject Named(string name) => all.First(prefab => prefab.name == name);
        var lands = Enumerable.Range(0, 480).Select(i => i * .1f).Where(arc => !land.IsSea(arc)).GroupBy(land.LandAt)
            .OrderByDescending(group => group.Count()).Take(3).Select(group => group.OrderBy(arc => frame.Circumference - land.Walk(group.First(), arc)).ToList()).ToList();
        var made = new List<Building>();
        Building Put(string name, int at, float share)
        {
            var arcs = lands[at % lands.Count];
            return Object.Instantiate(Named(name), frame.ToWorld(new PlanetCoord(arcs[(int)(share * (arcs.Count - 1))], 0)), Quaternion.identity).GetComponent<Building>();
        }
        for (int i = 0; i < stations; i++)
            made.Add(Put("SubwayStation", i, .5f));
        for (int i = 0; i < 3; i++)
        {
            Put("Building_Big_001", i, .3f);
            Put("Building_Medium 1", i, .4f);
        }
        Put("Building_Normal_Store_Donut", 0, .7f);
        Put("Building_Normal_Store_Barber", 1, .7f);
        Put("Building_Normal_Store_Hardware", 2, .7f);
        Put("Building_Small_Bank", 1, .85f);
        Put("Special_Building_Politi", 0, .85f);
        Put("Special_Building_Hospital_White", 1, .15f);
        Put("Special_Building_BrandStation", 0, .15f);
        return made;
    }
}
