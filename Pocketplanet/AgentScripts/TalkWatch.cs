using System.Collections.Generic;
using System.IO;
using System.Linq;
using Citizens;
using Citizens.Actions;
using UnityEngine;

// Play Mode: follows every chat ordinary citizens start by themselves and writes how each one ended to Temp/talkwatch.txt.
public static class TalkWatch
{
    sealed class Chat
    {
        public CitizenBehaviour Speaker, Listener;
        public float Began, TalkedFor, StartDistance, LastDistance;
        public string ListenerAtStart, ListenerBefore;
        public bool ListenerInside;
    }

    public static string Start(int homes, float speed, float seconds)
    {
        if (!Application.isPlaying)
            return "Play Mode required";
        var home = Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001");
        for (int i = 0; i < homes; i++)
            Object.Instantiate(home, Vector3.up * Planet.Radius, Quaternion.identity);
        Time.timeScale = speed;
        _ = Watch(seconds);
        return "watching";
    }

    static async Awaitable Watch(float seconds)
    {
        var open = new Dictionary<TalkAction, Chat>();
        var log = new List<string>();
        var time = new Dictionary<string, float>();
        var endings = new Dictionary<string, int>();
        var symbol = typeof(CitizenBehaviour).Assembly.GetType("Citizens.HappinessSymbol");
        var symbols = new HashSet<Object>();
        float end = Time.time + seconds;
        float nextLook = 0;
        while (Application.isPlaying && Time.time < end)
        {
            foreach (var one in WorldObjects.People.Where(p => p is Citizen_Civilian && p != null))
            {
                string doing = Doing(one);
                time[doing] = time.GetValueOrDefault(doing) + Time.deltaTime;
                if (one.CurrentAction is TalkAction talk && !open.ContainsKey(talk))
                {
                    var target = talk.CurrentActionTarget != null ? talk.CurrentActionTarget.GetComponent<CitizenBehaviour>() : null;
                    open[talk] = new Chat { Speaker = one, Listener = target, Began = Time.time, StartDistance = Gap(one, target),
                        ListenerAtStart = Doing(target), ListenerInside = target != null && target.inBuilding };
                }
            }
            if (Time.time >= nextLook)
            {
                nextLook = Time.time + 20;
                log.Add("targets " + Targets());
            }
            foreach (var (talk, chat) in open.ToArray())
            {
                if (chat.Speaker != null && chat.Speaker.CurrentAction == talk)
                {
                    chat.LastDistance = Gap(chat.Speaker, chat.Listener);
                    chat.ListenerBefore = Doing(chat.Listener);
                    if (chat.Speaker.CurrentState == ActionState.Talking)
                        chat.TalkedFor += Time.deltaTime;
                    continue;
                }
                open.Remove(talk);
                string next = chat.Speaker == null ? "gone" : Doing(chat.Speaker);
                string result = chat.Listener == null ? "nobody to talk to" : chat.TalkedFor >= 4.5f ? "talked" : chat.TalkedFor > 0 ? "cut short" : "never talked";
                endings[result] = endings.GetValueOrDefault(result) + 1;
                log.Add($"{result}: took {Time.time - chat.Began:0.0}s, talked {chat.TalkedFor:0.0}s, distance {chat.StartDistance:0.00} to {chat.LastDistance:0.00}, " +
                    $"listener {chat.ListenerAtStart} then {chat.ListenerBefore} then {Doing(chat.Listener)}, speaker then {next}");
            }
            foreach (var one in Object.FindObjectsByType(symbol))
                symbols.Add(one);
            File.WriteAllLines("Temp/talkwatch.txt", new[] { $"left {end - Time.time:0}, people {WorldObjects.People.Count}, symbols {symbols.Count}",
                "endings: " + string.Join(", ", endings.Select(e => $"{e.Key} {e.Value}")),
                "time: " + string.Join(", ", time.OrderByDescending(t => t.Value).Select(t => $"{t.Key} {100 * t.Value / time.Values.Sum():0}%")) }.Concat(log));
            await Awaitable.NextFrameAsync();
        }
        Time.timeScale = 1;
    }

    static string Targets()
    {
        var outside = WorldObjects.People.Where(p => p is Citizen_Civilian && p != null && !p.inBuilding).ToArray();
        var found = outside.Select(one => WorldObjects.GetPersonTarget(one)).ToArray();
        return $"{WorldObjects.ValidTargets.Count}, destroyed {WorldObjects.ValidTargets.Count(t => t == null)}, people {WorldObjects.ValidTargets.Count(t => t != null && t.GetComponent<CitizenBehaviour>())}; "
            + $"outside {outside.Length} of which found someone {found.Count(t => t != null)}, outdoors {found.Count(t => t != null && !t.inBuilding)}";
    }

    static float Gap(CitizenBehaviour a, CitizenBehaviour b) => a == null || b == null ? -1 : Vector2.Distance(a.transform.position, b.transform.position);

    static string Doing(CitizenBehaviour one) => one == null ? "nobody"
        : (one.CurrentAction == null ? one.CurrentState == ActionState.Talking ? "listening" : "idle" : one.CurrentAction.GetType().Name + (one.CurrentAction is TalkAction && one.CurrentState == ActionState.Talking ? " talking" : ""))
        + (one.inBuilding ? " inside" : "");
}
