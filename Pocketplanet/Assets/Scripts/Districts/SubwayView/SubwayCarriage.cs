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
    static readonly Color32 Shell = new(236, 240, 232, 255);
    static readonly Color32 Stripe = new(61, 166, 110, 255);
    static readonly Color32 Dark = new(46, 58, 88, 255);
    static readonly Color32 Lit = new(255, 227, 146, 255);

    readonly List<(Image glass, SubwayFigure rider)> windows = new();

    internal RectTransform Root { get; }
    internal static float WidthFor(int windows) => windows * WindowSpacing + Margin;

    internal SubwayCarriage(Transform parent, int windowCount)
    {
        float width = WidthFor(windowCount);
        Root = Panel(parent, "Carriage", 0, 0, width, Height, Ink).rectTransform;
        Panel(Root, "Shell", 0, 4, width - 16, Height - 24, Shell);
        Panel(Root, "Roof", 0, Height / 2 - 20, width - 16, 16, Stripe);
        Panel(Root, "Stripe", 0, -70, width - 16, 34, Stripe);
        foreach (float side in new[] { -.3f, .3f })
            Panel(Root, "Wheels", side * width, -Height / 2 - 8, 96, 20, Ink);
        for (int i = 0; i < windowCount; i++)
            windows.Add(Window((i - (windowCount - 1) * .5f) * WindowSpacing));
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
        Panel(Root, "Frame", x, 24, 144, 144, Ink);
        var glass = Panel(Root, "Window", x, 24, 128, 128, Dark);
        glass.gameObject.AddComponent<Mask>();
        return (glass, new SubwayFigure(glass.transform));
    }
}
