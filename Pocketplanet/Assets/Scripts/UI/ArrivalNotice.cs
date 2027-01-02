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

    Component subject;
    CanvasGroup group;
    float age;

    internal static void Show(Component subject, string title, string detail)
    {
        var canvas = OverlayFactory.CreateOverlay(GameHandler.Instance.transform, "Arrival", SortingOrder);
        canvas.gameObject.AddComponent<ArrivalNotice>().Write(subject, title, detail);
    }

    // Below the message about the daily award, which may be up at the same time.
    void Write(Component arrived, string title, string detail)
    {
        subject = arrived;
        var panel = OverlayFactory.CreateImage(transform, "Panel", null, Size, Color.white);
        HudFrame.Apply(panel, HudFrame.Dark, 6f);
        panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(.5f, Screen.width > Screen.height ? .4f : .58f);
        panel.gameObject.AddComponent<Button>().onClick.AddListener(Visit);
        group = panel.gameObject.AddComponent<CanvasGroup>();
        Line(panel.transform, title, 46, 58f, 42f, HudFrame.Gold);
        Line(panel.transform, detail, 34, 82f, -34f, HudFrame.Cream);
    }

    static void Line(Transform panel, string text, int size, float height, float middle, Color color)
    {
        var label = OverlayFactory.CreateText(panel, text, size);
        label.color = color;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Truncate;
        label.resizeTextForBestFit = true;
        label.resizeTextMinSize = 18;
        label.resizeTextMaxSize = size;
        label.rectTransform.anchorMin = label.rectTransform.anchorMax = new Vector2(.5f, .5f);
        label.rectTransform.sizeDelta = new Vector2(Size.x - 50f, height);
        label.rectTransform.anchoredPosition = Vector2.up * middle;
    }

    void Visit()
    {
        if (subject is Building building)
            VisitBuilding(building);
        else if (subject != null)
            GameHandler.Instance.CameraController.Follow(subject.transform);
        Destroy(gameObject);
    }

    static void VisitBuilding(Building building)
    {
        if (building == null || building.Plot is not { } plot)
            return;
        var camera = GameHandler.Instance.CameraController;
        if (building is AlienShip { Hostile: false } ship)
            camera.Follow(ship.Facade.transform);
        else
            camera.FocusOn(building.transform);
        BuildRowSelection.Active?.Select(plot.Row);
    }

    void Update()
    {
        age += Time.unscaledDeltaTime;
        group.alpha = Mathf.Clamp01(1f - (age - HoldSeconds) / FadeSeconds);
        if (age > HoldSeconds + FadeSeconds)
            Destroy(gameObject);
    }
}
