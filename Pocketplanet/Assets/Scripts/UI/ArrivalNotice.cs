using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Tells for a few seconds that something turned up. Tapping it shows the place.</summary>
internal sealed class ArrivalNotice : MonoBehaviour
{
    const int SortingOrder = 60;
    const float HoldSeconds = 8f;
    const float FadeSeconds = .6f;
    static readonly Vector2 Size = new(860f, 190f);

    Building subject;
    CanvasGroup group;
    float age;

    internal static void Show(Building subject, string title, string detail)
    {
        var canvas = OverlayFactory.CreateOverlay(GameHandler.Instance.transform, "Arrival", SortingOrder);
        canvas.gameObject.AddComponent<ArrivalNotice>().Write(subject, title, detail);
    }

    // Below the message about the daily award, which may be up at the same time.
    void Write(Building arrived, string title, string detail)
    {
        subject = arrived;
        var panel = OverlayFactory.CreateImage(transform, "Panel", null, Size, Color.white);
        HudFrame.Apply(panel, HudFrame.Dark, 6f);
        panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(.5f, Screen.width > Screen.height ? .4f : .58f);
        panel.gameObject.AddComponent<Button>().onClick.AddListener(Visit);
        group = panel.gameObject.AddComponent<CanvasGroup>();
        Line(panel.transform, title, 46, 36f, HudFrame.Gold);
        Line(panel.transform, detail, 34, -32f, HudFrame.Cream);
    }

    static void Line(Transform panel, string text, int size, float height, Color color)
    {
        var label = OverlayFactory.CreateText(panel, text, size);
        label.color = color;
        label.rectTransform.anchoredPosition = Vector2.up * height;
    }

    void Visit()
    {
        if (subject != null && subject.Plot is { } plot)
        {
            GameHandler.Instance.CameraController.FocusOn(subject.transform);
            BuildRowSelection.Active?.Select(plot.Row);
        }
        Destroy(gameObject);
    }

    void Update()
    {
        age += Time.unscaledDeltaTime;
        group.alpha = Mathf.Clamp01(1f - (age - HoldSeconds) / FadeSeconds);
        if (age > HoldSeconds + FadeSeconds)
            Destroy(gameObject);
    }
}
