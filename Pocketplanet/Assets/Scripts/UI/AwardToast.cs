using UnityEngine;
using UnityEngine.UI;

/// <summary>Tells for a few seconds what the daily award brought.</summary>
internal sealed class AwardToast : MonoBehaviour
{
    const int SortingOrder = 60;
    const float HoldSeconds = 4f;
    const float FadeSeconds = .6f;
    static readonly Vector2 Size = new(860f, 190f);

    CanvasGroup group;
    float age;

    internal static void Show(Transform parent, DailyAward award, string received)
    {
        var canvas = OverlayFactory.CreateOverlay(parent, "Daily award", SortingOrder);
        canvas.gameObject.AddComponent<AwardToast>().Write(award, received);
    }

    void Write(DailyAward award, string received)
    {
        var panel = OverlayFactory.CreateImage(transform, "Panel", null, Size, Color.white);
        HudFrame.Apply(panel, HudFrame.Dark, 6f);
        panel.raycastTarget = false;
        panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(.5f, Screen.width > Screen.height ? .62f : .7f);
        group = panel.gameObject.AddComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        Line(panel.transform, $"Daily award  {received}", 46, 36f, HudFrame.Gold);
        Line(panel.transform, $"Economy {award.Economy}  •  Buildings {award.Buildings}{Saved(award)}{Science(award)}", 34, -32f, HudFrame.Cream);
    }

    static string Saved(DailyAward award) => award.Interest > 0 ? $"  •  Interest {award.Interest}" : "";

    static string Science(DailyAward award) => award.Science > 0 ? $"  •  Laboratory {award.Science}" : "";

    static void Line(Transform panel, string text, int size, float height, Color color)
    {
        var label = OverlayFactory.CreateText(panel, text, size);
        label.color = color;
        label.rectTransform.anchoredPosition = Vector2.up * height;
    }

    void Update()
    {
        age += Time.unscaledDeltaTime;
        group.alpha = Mathf.Clamp01(1f - (age - HoldSeconds) / FadeSeconds);
        if (age > HoldSeconds + FadeSeconds)
            Destroy(gameObject);
    }
}
