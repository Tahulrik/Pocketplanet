using System;
using Buildings;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Draws the hole, its steel beams and the tarps in front of them.</summary>
[RequireComponent(typeof(CanvasRenderer))]
internal sealed class DigView : MaskableGraphic
{
    const float Pixel = 10;
    const int ClodWidth = 6;
    const int ClodsDeep = 2;
    const int Beam = 4;
    const int Plate = 6;
    const int Bays = 2;
    const int LowestLayer = 14;
    const int MostLayers = 4;
    const int BeamsPerLayer = Bays + 1 + Bays;

    static readonly Color32 Hollow = new(25, 26, 42, 255);
    static readonly Color32 Edge = new(141, 94, 62, 255);
    static readonly Color32 Ink = new(39, 49, 74, 255);
    static readonly Color32 Steel = new(104, 124, 158, 255);
    static readonly Color32 SteelLight = new(168, 186, 210, 255);
    static readonly Color32[] GreenTarp =
    {
        new(18, 60, 44, 255), new(24, 84, 58, 255), new(36, 124, 82, 255), new(60, 158, 104, 255), new(132, 206, 152, 255),
        new(255, 245, 219, 255)
    };
    static readonly Color32[] BlueTarp =
    {
        new(22, 34, 72, 255), new(27, 54, 122, 255), new(39, 84, 178, 255), new(60, 118, 214, 255), new(118, 170, 240, 255),
        new(255, 245, 219, 255)
    };

    int columns;
    int rows;
    int across;
    Color32[] tarp;
    int TarpRows => Layers > 1 ? 2 : 1;

    internal int Layers { get; private set; }
    int version;
    DigSchedule schedule;

    /// <param name="extends">Blue is for something new and green for an upgrade, as above the ground.</param>
    public static DigView Create(RectTransform parent, bool extends)
    {
        var rect = OverlayFactory.CreateRect(parent, "Dig view");
        rect.sizeDelta = parent.sizeDelta;
        var view = rect.gameObject.AddComponent<DigView>();
        view.raycastTarget = false;
        view.columns = Mathf.RoundToInt(rect.sizeDelta.x / Pixel);
        view.rows = Mathf.RoundToInt(rect.sizeDelta.y / Pixel);
        view.Layers = Mathf.Clamp(view.rows / LowestLayer, 1, MostLayers);
        view.tarp = extends ? GreenTarp : BlueTarp;
        view.across = Mathf.Max(1, view.columns / ClodWidth);
        return view;
    }

    public void Show(DigSchedule now)
    {
        schedule = now;
        int seen = HashCode.Combine(now.IsFinished, Hung);
        for (int layer = 0; layer < Layers; layer++)
            seen = HashCode.Combine(seen, (int)(now.Dug(layer) * across * ClodsDeep), Standing(layer));
        if (seen == version)
            return;
        version = seen;
        SetVerticesDirty();
    }

    int Standing(int layer) => Mathf.CeilToInt(schedule.Beams(layer) * BeamsPerLayer);
    int Hung => Mathf.CeilToInt(schedule.Tarps * Bays * TarpRows);

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        if (!schedule.IsFinished)
            DrawHole(mesh);
        for (int layer = 0; layer < Layers; layer++)
            DrawBeams(mesh, layer, Standing(layer));
        for (int sheet = 0; sheet < Hung; sheet++)
            DrawTarp(mesh, sheet);
    }

    void DrawHole(VertexHelper mesh)
    {
        for (int down = 0; down < Layers * ClodsDeep; down++)
            for (int clod = 0; clod < across; clod++)
                if (IsDug(clod, down))
                    DrawGap(mesh, clod, down);
    }

    void DrawGap(VertexHelper mesh, int clod, int down)
    {
        int left = columns * clod / across, right = columns * (clod + 1) / across;
        int bottom = RowAt(down + 1, Layers * ClodsDeep), top = RowAt(down, Layers * ClodsDeep);
        Fill(mesh, left, bottom, right - left, top - bottom, Hollow);
        if (!IsDug(clod, down + 1))
            Fill(mesh, left, bottom, right - left, 1, Edge);
        if (!IsDug(clod - 1, down))
            Fill(mesh, left, bottom, 1, top - bottom, Edge);
        if (!IsDug(clod + 1, down))
            Fill(mesh, right - 1, bottom, 1, top - bottom, Edge);
    }

    bool IsDug(int clod, int down)
    {
        if (clod < 0 || clod >= across || down >= Layers * ClodsDeep)
            return false;
        float turn = (down % ClodsDeep + Mathf.Repeat(clod * .618f + down * .37f, 1)) / ClodsDeep;
        return turn < schedule.Dug(down / ClodsDeep);
    }

    // The posts come first, then the girders that close the layer.
    void DrawBeams(VertexHelper mesh, int layer, int standing)
    {
        int bottom = RowAt(layer + 1, Layers), top = RowAt(layer, Layers);
        for (int post = 0; post < Mathf.Min(standing, Bays + 1); post++)
            Post(mesh, PostAt(post), bottom, top - bottom);
        for (int bay = 0; bay < standing - Bays - 1; bay++)
        {
            Girder(mesh, bay, bottom);
            if (layer == 0)
                Girder(mesh, bay, top - Beam);
        }
    }

    void Post(VertexHelper mesh, int x, int y, int height)
    {
        Fill(mesh, x, y, Beam, height, Ink);
        Fill(mesh, x + 1, y, 1, height, SteelLight);
        Fill(mesh, x + 2, y, 1, height, Steel);
    }

    void Girder(VertexHelper mesh, int bay, int y)
    {
        int from = PostAt(bay), to = PostAt(bay + 1) + Beam;
        Fill(mesh, from, y, to - from, Beam, Ink);
        Fill(mesh, from + 1, y + 1, to - from - 2, 1, Steel);
        Fill(mesh, from + 1, y + 2, to - from - 2, 1, SteelLight);
        Rivet(mesh, from, y);
        Rivet(mesh, to - Plate, y);
    }

    void Rivet(VertexHelper mesh, int x, int y)
    {
        y = Mathf.Clamp(y - 1, 0, rows - Plate);
        Fill(mesh, x, y, Plate, Plate, Ink);
        Fill(mesh, x + 1, y + 1, Plate - 2, Plate - 2, Steel);
        Fill(mesh, x + 2, y + 2, 2, 2, SteelLight);
    }

    void DrawTarp(VertexHelper mesh, int sheet)
    {
        int bay = sheet % Bays, row = sheet / Bays;
        int left = bay == 0 ? 0 : PostAt(bay), right = PostAt(bay + 1) + Beam;
        int bottom = RowAt(row + 1, TarpRows), top = RowAt(row, TarpRows);
        Fill(mesh, left, bottom, right - left, top - bottom, tarp[0]);
        TarpPattern.Paint(right - left, top - bottom, sheet, (x, y, height, tone) =>
            Fill(mesh, left + x, bottom + y, 1, height, tarp[(int)tone]));
    }

    int PostAt(int post) => (columns - Beam) * post / Bays;
    int RowAt(int step, int steps) => rows - rows * step / steps;

    void Fill(VertexHelper mesh, int x, int y, int width, int height, Color32 tone)
    {
        var min = rectTransform.rect.min + new Vector2(x, y) * Pixel;
        var max = min + new Vector2(width, height) * Pixel;
        int first = mesh.currentVertCount;
        mesh.AddVert(min, tone, Vector4.zero);
        mesh.AddVert(new Vector3(min.x, max.y), tone, Vector4.zero);
        mesh.AddVert(max, tone, Vector4.zero);
        mesh.AddVert(new Vector3(max.x, min.y), tone, Vector4.zero);
        mesh.AddTriangle(first, first + 1, first + 2);
        mesh.AddTriangle(first, first + 2, first + 3);
    }
}
