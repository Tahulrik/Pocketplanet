using System.Linq;
using System.Reflection;
using Buildings;
using UnityEngine;
using Object = UnityEngine.Object;

// Lets a city earn its heroes at once: Arrive brings them, State tells what there is.
public static class HeroCheck
{
    const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
    static readonly Assembly Game = typeof(Building).Assembly;

    public static string Arrive()
    {
        var arrival = Object.FindAnyObjectByType(Game.GetType("HeroArrival"));
        arrival.GetType().GetField("earned", Any).SetValue(arrival, true);
        arrival.GetType().GetMethod("Check", Any).Invoke(arrival, null);
        return State();
    }

    public static string State()
    {
        var info = typeof(DragObjectToWorld).GetProperty("Info", Any);
        if (!Application.isPlaying)
            return "Needs Play mode";
        var cards = Object.FindObjectsByType<DragObjectToWorld>(FindObjectsInactive.Include)
            .Select(card => (Info: (CardInfo)info.GetValue(card), Shown: card.transform.parent.gameObject.activeSelf))
            .Where(card => card.Info.NeedsGodMode).Select(card => $"{card.Info.Name} shown {card.Shown}");
        return $"heroes {Heroes}; {string.Join(", ", cards)}";
    }

    public static string GodMode()
    {
        var enabled = Game.GetType("GodMode").GetProperty("Enabled", Any);
        enabled.SetValue(null, !(bool)enabled.GetValue(null));
        return "god mode " + enabled.GetValue(null);
    }

    static int Heroes => Object.FindObjectsByType(Game.GetType("HeroIdentity")).Length;
}
