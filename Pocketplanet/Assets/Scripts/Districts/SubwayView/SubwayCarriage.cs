using System.Collections.Generic;
using Citizens;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>One carriage with a window for every seat, showing who sits there.</summary>
internal sealed class SubwayCarriage
{
    internal const float Height = 236;
    const float WindowSpacing = 164;
    const float Margin = 44;
    static readonly Color32 Dark = new(54, 87, 119, 255);
    static readonly Color32 Lit = new(255, 227, 146, 255);

    readonly List<(Image glass, SubwayFigure rider)> windows = new();

    internal RectTransform Root { get; }
    internal static float WidthFor(int windows) => windows * WindowSpacing + Margin;

    internal SubwayCarriage(Transform parent, int windowCount)
    {
        float width = WidthFor(windowCount);
        Root = OverlayFactory.CreateRect(parent, "Carriage");
        Root.sizeDelta = new Vector2(width, Height);
        for (int i = 0; i < windowCount; i++)
            windows.Add(Window((i - (windowCount - 1) * .5f) * WindowSpacing));
        AddShell(windowCount);
    }

    void AddShell(int windowCount)
    {
        var sprite = Resources.Load<Sprite>("MetroCar");
        // The borders cap the two ends. Only the single window between them repeats.
        float ends = sprite.border.x + sprite.border.z;
        float pixel = WindowSpacing / (sprite.rect.width - ends);
        float width = windowCount * WindowSpacing + ends * pixel;
        var shell = Panel(Root, "Shell", 0, 0, width, sprite.rect.height * pixel, Color.white, sprite);
        shell.type = Image.Type.Tiled;
        shell.pixelsPerUnitMultiplier = 1f / pixel;
    }

    internal int Windows => windows.Count;
    internal CitizenBehaviour RiderAt(int window) => windows[window].rider.Person;

    internal void Seat(int window, CitizenBehaviour person)
    {
        var (glass, rider) = windows[window];
        if (rider.Show(person))
        {
            rider.Body.anchoredPosition = new Vector2(0, -16);
            rider.Body.localScale = Vector3.one * 1.1f;
        }
        glass.color = person != null ? Lit : Dark;
    }

    // A stencil mask, because a rectangle mask can't follow the curve of the planet.
    (Image, SubwayFigure) Window(float x)
    {
        var glass = Panel(Root, "Window", x, 24, 136, 136, Dark);
        glass.gameObject.AddComponent<Mask>();
        return (glass, new SubwayFigure(glass.transform));
    }
}
