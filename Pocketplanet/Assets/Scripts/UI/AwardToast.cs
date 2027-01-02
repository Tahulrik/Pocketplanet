using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Tells for a few seconds what a new day or the time away brought. One note waits for the other.</summary>
internal sealed class AwardToast : MonoBehaviour
{
    const int SortingOrder = 60;
    const float HoldSeconds = 4f;
    const float FadeSeconds = .6f;
    const float LineHeight = 56f;
    const float Width = 860f;
    const float Margin = 78f;

    static float busyUntil;

    CanvasGroup group;
    float age;

    // The clock of the game starts over with each play, also without a domain reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() => busyUntil = 0f;

    internal static void Show(Transform parent, DailyAward award, string received)
    {
        string bonus = BudgetEffects.Join(Part("Interest", award.Interest), Part("Laboratory", award.Science));
        string parts = $"Daily {award.Flat}  •  Economy {award.Economy}  •  Wealth {award.Wealth}";
        Create(parent, "Daily award", $"New day  {received}", parts, bonus);
    }

    internal static void ShowTimeAway(Transform parent, string received) =>
        Create(parent, "Time away", "While you were away", received);

    internal static void ShowEvent(Transform parent, string title, string effect) =>
        Create(parent, "Daily event", title, effect.Split("  •  "));

    static string Part(string name, int points) => points > 0 ? $"{name} {points}" : null;

    static void Create(Transform parent, string name, string title, params string[] lines)
    {
        var canvas = OverlayFactory.CreateOverlay(parent, name, SortingOrder);
        canvas.gameObject.AddComponent<AwardToast>().Write(title, lines.Where(line => !string.IsNullOrEmpty(line)).ToArray());
    }

    void Write(string title, string[] lines)
    {
        float now = Time.unscaledTime;
        age = Mathf.Min(0f, now - busyUntil);
        busyUntil = now - age + HoldSeconds + FadeSeconds;
        var size = new Vector2(Width, Margin + (lines.Length + 1) * LineHeight);
        var panel = OverlayFactory.CreateImage(transform, "Panel", null, size, Color.white);
        HudFrame.Apply(panel, HudFrame.Dark, 6f);
        panel.raycastTarget = false;
        panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(.5f, Screen.width > Screen.height ? .62f : .7f);
        group = panel.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.alpha = age < 0f ? 0f : 1f;
        float top = lines.Length * LineHeight / 2f;
        Line(panel.transform, title, 46, top, HudFrame.Gold);
        for (int i = 0; i < lines.Length; i++)
            Line(panel.transform, lines[i], 34, top - (i + 1) * LineHeight, HudFrame.Cream);
    }

    static void Line(Transform panel, string text, int size, float height, Color color)
    {
        var label = OverlayFactory.CreateText(panel, text, size);
        label.color = color;
        label.rectTransform.anchoredPosition = Vector2.up * height;
    }

    void Update()
    {
        age += Time.unscaledDeltaTime;
        group.alpha = age < 0f ? 0f : Mathf.Clamp01(1f - (age - HoldSeconds) / FadeSeconds);
        if (age > HoldSeconds + FadeSeconds)
            Destroy(gameObject);
    }
}
