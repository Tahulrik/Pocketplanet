using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

/// <summary>One station underground: the stairs, the platform with the people on it, and the departure sign.</summary>
internal sealed class SubwayPlatform
{
    internal const float Width = 1240;
    const float HalfHeight = (SubwayMap.Bottom - SubwayMap.Top) * 500;
    const float Floor = -34;
    const float FigureSpacing = 84;
    const float RowShift = 23;
    const int FiguresPerSide = 5;
    static readonly Color32 Tile = new(206, 216, 208, 255);
    static readonly Color32 Shade = new(176, 192, 188, 255);
    static readonly Color32 Slab = new(131, 140, 152, 255);
    static readonly Color32 Step = new(226, 184, 110, 255);

    readonly RectTransform people;
    readonly Text board;
    readonly List<SubwayFigure> figures = new();
    readonly List<bool> present = new();
    string departures;

    internal RectTransform Root { get; }
    internal TransitStop Stop { get; }

    internal SubwayPlatform(Transform parent, TransitStop stop)
    {
        Stop = stop;
        Root = OverlayFactory.CreateRect(parent, "Station");
        Panel(Root, "Outline", 0, 0, Width + 32, HalfHeight * 2 + 32, Ink);
        Panel(Root, "Wall", 0, 0, Width, HalfHeight * 2, Tile);
        for (float y = -HalfHeight + 70; y < HalfHeight; y += 70)
            Panel(Root, "Tiles", 0, y, Width, 6, Shade);
        Stairwell();
        Track(SubwayMap.UpperTrack);
        Track(SubwayMap.LowerTrack);
        Panel(Root, "Platform", 0, Floor - 16, Width - 60, 32, Slab);
        Panel(Root, "Edge", 0, Floor - 4, Width - 60, 8, Gold);
        people = OverlayFactory.CreateRect(Root, "People");
        var plate = Frame(Root, "Departures", 0, HalfHeight + 74, 440, 96, HudFrame.Dark);
        board = Label(plate.transform, "", 44, Gold, 5);
    }

    internal void Begin()
    {
        for (int i = 0; i < present.Count; i++)
            present[i] = false;
    }

    /// <summary>Someone on the platform, or on the stairs when <paramref name="climbed"/> is above zero.</summary>
    internal void Add(CitizenBehaviour person, float climbed)
    {
        int spot = SpotFor(person);
        present[spot] = true;
        figures[spot].Show(person);
        figures[spot].Body.anchoredPosition = climbed > 0
            ? new Vector2(0, Mathf.Lerp(Floor + 72, HalfHeight + SubwayMap.Top * 1000, climbed))
            : new Vector2(PlaceOf(spot), Floor + 72);
    }

    // People keep their spot until they leave, so nobody jumps when someone else boards.
    int SpotFor(CitizenBehaviour person)
    {
        int free = -1;
        for (int i = 0; i < figures.Count; i++)
            if (figures[i].Person == person)
                return i;
            else if (free < 0 && !present[i] && figures[i].Person == null)
                free = i;
        if (free >= 0)
            return free;
        figures.Add(new SubwayFigure(people));
        present.Add(false);
        return figures.Count - 1;
    }

    // Outwards from the stairs on both sides. A crowd fills the gaps.
    static float PlaceOf(int spot)
    {
        int row = spot / (FiguresPerSide * 2);
        int column = spot / 2 % FiguresPerSide;
        return (spot % 2 == 0 ? -1 : 1) * (150 + column * FigureSpacing + row * RowShift);
    }

    internal void Finish(string sign)
    {
        for (int i = 0; i < figures.Count; i++)
            if (!present[i])
                figures[i].Show(null);
        if (departures == sign)
            return;
        departures = sign;
        board.text = sign;
    }

    void Track(float depth)
    {
        float y = ((SubwayMap.Top + SubwayMap.Bottom) / 2 - depth - SubwayMap.RailDrop) * 1000;
        for (float x = -Width / 2 + 40; x < Width / 2; x += 80)
            Panel(Root, "Sleeper", x, y - 12, 44, 14, Ink);
        Panel(Root, "Rail", 0, y, Width, 14, SubwayMap.Rail);
    }

    void Stairwell()
    {
        float height = SubwayMap.Top * 1000;
        Panel(Root, "Shaft outline", 0, HalfHeight + height / 2, 212, height, Ink);
        Panel(Root, "Shaft", 0, HalfHeight + height / 2, 180, height, Shade);
        for (float y = Floor + 20; y < HalfHeight + height - 40; y += 44)
            Panel(Root, "Step", 0, y, 180, 20, Step);
    }
}
