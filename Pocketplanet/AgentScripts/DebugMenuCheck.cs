using System.Linq;
using System.Reflection;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

// Presses the debug menu's buttons in Play Mode and reports what the cheats did.
public static class DebugMenuCheck
{
    public static string Press(string name)
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        Object.FindObjectsByType<Button>(FindObjectsInactive.Include).First(b => b.name == name).onClick.Invoke();
        return State();
    }

    public static string Open() => Press("Debug");
    public static string God() => Press("God mode");
    public static string Funds() => Press("Unlimited funds");

    public static async System.Threading.Tasks.Task<string> Levels()
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        string report = "";
        foreach (var (happiness, wealth) in new[] { ("-100", "-100"), ("-50", "-50"), ("0", "0"), ("50", "50"), ("100", "100"), ("Auto", "Auto") })
        {
            Press("Happiness " + happiness);
            Press("Wealth " + wealth);
            await Awaitable.WaitForSecondsAsync(1.2f);
            report += $"{happiness}/{wealth}: {State()}\n";
        }
        return report;
    }

    // Skips days without unlimited funds and tells what each one brought.
    public static async System.Threading.Tasks.Task<string> Days()
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        var bank = Object.FindAnyObjectByType<BankEventHandler>();
        string report = $"day {bank.DayNumber}, points {GameHandler.Instance.gamePoints}, {bank.Outcome}\n";
        for (int i = 0; i < 6; i++)
        {
            int before = GameHandler.Instance.gamePoints;
            Press("Next bank day");
            await Awaitable.WaitForSecondsAsync(1.5f);
            report += $"day {bank.DayNumber}, points {before} to {GameHandler.Instance.gamePoints}, {bank.Outcome}\n";
            GameHandler.Instance.SpendGamePoint(Mathf.Min(8, GameHandler.Instance.gamePoints));
        }
        await Awaitable.WaitForSecondsAsync(12f);
        return report + $"later: {bank.Outcome}";
    }

    public static string Attack()
    {
        if (!Application.isPlaying)
            return "skipped: not playing";
        foreach (var target in Object.FindObjectsByType<Damageable>())
            target.TakeDamage(10);
        foreach (var building in Object.FindObjectsByType<Building>().Take(3))
            building.StartFire();
        GameHandler.Instance.SpendGamePoint(4);
        return State();
    }

    public static void Landscape() => UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1280, 720, "Landscape check");
    public static void Portrait() => UnityEditor.PlayModeWindow.SetCustomRenderingResolution(720, 1280, "Portrait check");

    public static string Layout()
    {
        var hud = Object.FindAnyObjectByType<CityHudLayout>();
        var text = $"screen {Screen.width}x{Screen.height} inset {hud.TopLeftInset}; ";
        foreach (var name in new[] { "Debug", "LayerSelector", "Panel" })
        {
            var corners = new Vector3[4];
            foreach (var rect in Object.FindObjectsByType<RectTransform>(FindObjectsInactive.Include).Where(r => r.name == name))
            {
                rect.GetWorldCorners(corners);
                text += $"{name} {(Vector2)corners[0]}-{(Vector2)corners[2]}; ";
            }
        }
        return text;
    }

    static object Read(object target, string name) => target.GetType()
        .GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(target);

    public static string State()
    {
        var game = GameHandler.Instance;
        var buildings = Object.FindObjectsByType<Building>();
        var people = Object.FindObjectsByType<CitizenStats>();
        return $"points={game.gamePoints} shown={game.pointsText.text}; buildings hurt {buildings.Count(b => b.Health < b.MaxHealth)}/{buildings.Length}, " +
            $"burning {buildings.Count(b => b.IsOnFire)}; people hurt {people.Count(p => p.Health < p.MaxHealth)}/{people.Length}; " +
            $"happiness {Read(Read(game, "Mood"), "Happiness")}, planet mood {PlanetHost.Active.GetComponent<ManualMoodSource>().TargetMood:0.00}, " +
            $"wealth {string.Join(",", buildings.Select(b => $"{Read(Read(b, "Wealth"), "Value"):0.00}").Distinct())}";
    }
}
