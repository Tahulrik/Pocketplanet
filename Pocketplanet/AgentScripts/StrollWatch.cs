using System.Collections.Generic;
using System.IO;
using System.Linq;
using Citizens;
using UnityEngine;

// Play Mode: how ordinary citizens spend their free time outside, by whether they really move. Writes Temp/strollwatch.txt.
public static class StrollWatch
{
    static readonly string[] Free = { "nothing", "IdleMovement", "Stroll", "Sightseeing" };

    public static string Start(float speed, float seconds)
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        Time.timeScale = speed;
        _ = Watch(seconds);
        return "watching";
    }

    static async Awaitable Watch(float seconds)
    {
        var moving = new Dictionary<string, float>();
        var still = new Dictionary<string, float>();
        var places = new Dictionary<CitizenBehaviour, Vector3>();
        float inside = 0;
        float end = Time.time + seconds;
        while (Application.isPlaying && Time.time < end)
        {
            foreach (var one in WorldObjects.People.Where(p => p is Citizen_Civilian && p != null))
            {
                var place = one.transform.position;
                bool moved = places.TryGetValue(one, out var last) && Vector3.Distance(place, last) > .02f * Time.deltaTime;
                places[one] = place;
                if (one.inBuilding || Is(Get(one, "Travel"), "Riding"))
                {
                    inside += Time.deltaTime;
                    continue;
                }
                var share = moved ? moving : still;
                share[Doing(one)] = share.GetValueOrDefault(Doing(one)) + Time.deltaTime;
            }
            File.WriteAllText("Temp/strollwatch.txt", Report(end - Time.time, moving, still, inside));
            await Awaitable.NextFrameAsync();
        }
        Time.timeScale = 1;
    }

    static string Report(float left, Dictionary<string, float> moving, Dictionary<string, float> still, float inside)
    {
        float FreeTime(Dictionary<string, float> share) => share.Where(s => Free.Contains(s.Key.Split(' ')[0])).Sum(s => s.Value);
        float walks = FreeTime(moving), stands = FreeTime(still);
        float looks = still.Where(s => s.Key.StartsWith("Sightseeing")).Sum(s => s.Value);
        float all = moving.Values.Sum() + still.Values.Sum() + inside;
        string Lines(Dictionary<string, float> share) => string.Join(", ", share.OrderByDescending(s => s.Value).Select(s => $"{s.Key} {100 * s.Value / all:0.0}%"));
        return $"left {left:0}, people {WorldObjects.People.Count}\n"
            + $"free time outside ({100 * (walks + stands) / all:0}% of all): walking {100 * walks / (walks + stands):0}%, looking {100 * looks / (walks + stands):0}%, just standing {100 * (stands - looks) / (walks + stands):0}%\n"
            + $"inside or riding {100 * inside / all:0}%\nmoving: {Lines(moving)}\nstill: {Lines(still)}\n";
    }

    static string Doing(CitizenBehaviour one)
    {
        if (one.CurrentAction == null)
            return one.CurrentState == ActionState.Talking ? "listening" : Is(one, "IsInvited") ? "invited" : "nothing";
        string name = one.CurrentAction.GetType().Name;
        return one.CurrentState == ActionState.Talking ? name + "-talking" : name;
    }

    static object Get(object target, string name) => target.GetType().GetProperty(name, (System.Reflection.BindingFlags)52)?.GetValue(target)
        ?? typeof(CitizenBehaviour).GetProperty(name, (System.Reflection.BindingFlags)52)?.GetValue(target);
    static bool Is(object target, string name) => target.GetType().GetProperty(name, (System.Reflection.BindingFlags)52)?.GetValue(target) is true;
}
