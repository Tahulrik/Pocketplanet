using UnityEngine;
using UnityEngine.UI;

/// <summary>Shows below the point counter how many points time brings, and how many the next day will.</summary>
internal sealed class PointsForecast : MonoBehaviour
{
    const float Interval = .5f;
    const int FontSize = 36;
    const float LineHeight = 21f;
    const float Lift = 6f;
    static readonly Vector2 Size = new(310f, 112f);

    GameHandler game;
    BankEventHandler bank;
    Text rate;
    Text newDay;
    float nextRefresh;

    void Start()
    {
        game = GetComponent<GameHandler>();
        bank = FindAnyObjectByType<BankEventHandler>();
        var hud = FindAnyObjectByType<CityHudLayout>();
        if (hud == null)
        {
            enabled = false;
            return;
        }
        var frame = HouseWidgets.Frame(hud.AddPointsStrip("Points forecast", Size), "Frame", 0f, 0f, Size.x, Size.y, HudFrame.Light);
        rate = Line(frame.transform, "Points per hour", Lift + LineHeight);
        newDay = Line(frame.transform, "Points on a new day", Lift - LineHeight);
        Refresh();
    }

    static Text Line(Transform frame, string title, float height)
    {
        var line = HouseWidgets.Label(frame, "", FontSize, HudFrame.Ink, height);
        line.name = title;
        return line;
    }

    void Update()
    {
        if (Time.unscaledTime >= nextRefresh)
            Refresh();
    }

    void Refresh()
    {
        nextRefresh = Time.unscaledTime + Interval;
        rate.text = game.HasRoomForPoints ? $"{PointSign.Change(game.Income.PerHour)} per hour" : "Vaults full";
        newDay.text = bank != null && bank.NextAward is { } award ? $"New day {PointSign.Change(award)}" : "";
    }
}
