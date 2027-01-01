using UnityEngine;
using UnityEngine.UI;

/// <summary>A dark hole in the ground that is dug out from the top, block by block.</summary>
[RequireComponent(typeof(CanvasRenderer))]
internal sealed class DigFace : MaskableGraphic
{
    const float Block = 17.4f;
    const int Steps = 14;
    const float Roughness = .16f;
    const float Reach = 1.25f;

    static readonly Color32 Hollow = new(25, 26, 42, 255);
    static readonly Color32 Shadow = new(44, 36, 46, 255);
    static readonly Color32 Rim = new(141, 94, 62, 255);

    int columns;
    int rows;
    int step;
    bool[] dug;

    public static DigFace Create(RectTransform parent)
    {
        var rect = OverlayFactory.CreateRect(parent, "Hole");
        rect.sizeDelta = parent.sizeDelta;
        var face = rect.gameObject.AddComponent<DigFace>();
        face.raycastTarget = false;
        face.columns = Mathf.RoundToInt(rect.sizeDelta.x / Block);
        face.rows = Mathf.RoundToInt(rect.sizeDelta.y / Block);
        face.dug = new bool[face.columns * face.rows];
        return face;
    }

    /// <summary>From 0, untouched ground, to 1, room for the whole building.</summary>
    public void Show(float dug)
    {
        int reached = Mathf.Min(Steps, 1 + (int)(dug * Steps));
        if (reached == step)
            return;
        step = reached;
        SetVerticesDirty();
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Dig();
        for (int column = 0; column < columns; column++)
        {
            int start = 0;
            for (int row = 1; row <= rows; row++)
            {
                var tone = ToneAt(column, start);
                if (row < rows && Same(tone, ToneAt(column, row)))
                    continue;
                if (tone.a > 0)
                    Fill(mesh, column, start, row - start, tone);
                start = row;
            }
        }
    }

    void Dig()
    {
        for (int row = 0; row < rows; row++)
            for (int column = 0; column < columns; column++)
                dug[row * columns + column] = IsReached(column, row);
    }

    Color32 ToneAt(int column, int row)
    {
        if (!IsDug(column, row))
            return default;
        if (IsEdge(column, row, 1))
            return Rim;
        return IsEdge(column, row, 2) ? Shadow : Hollow;
    }

    bool IsEdge(int column, int row, int distance) =>
        !IsDug(column - distance, row) || !IsDug(column + distance, row) || !IsDug(column, row - distance) || !IsDug(column, row + distance);

    bool IsDug(int column, int row) =>
        column >= 0 && row >= 0 && column < columns && row < rows && dug[row * columns + column];

    bool IsReached(int column, int row)
    {
        float aside = Mathf.Abs((column + .5f) / columns * 2 - 1);
        float down = (rows - row - .5f) / rows;
        float rough = Roughness * Mathf.PerlinNoise(column * .37f, row * .37f);
        return Mathf.Max(aside, down) * (1 - Roughness) + .12f * aside * down + rough < (float)step / Steps * Reach;
    }

    static bool Same(Color32 a, Color32 b) => a.r == b.r && a.a == b.a;

    void Fill(VertexHelper mesh, int column, int row, int height, Color32 tone)
    {
        var size = rectTransform.rect.size;
        var block = new Vector2(size.x / columns, size.y / rows);
        var min = rectTransform.rect.min + Vector2.Scale(new Vector2(column, row), block);
        var max = min + Vector2.Scale(new Vector2(1, height), block);
        int first = mesh.currentVertCount;
        mesh.AddVert(min, tone, Vector4.zero);
        mesh.AddVert(new Vector3(min.x, max.y), tone, Vector4.zero);
        mesh.AddVert(max, tone, Vector4.zero);
        mesh.AddVert(new Vector3(max.x, min.y), tone, Vector4.zero);
        mesh.AddTriangle(first, first + 1, first + 2);
        mesh.AddTriangle(first, first + 2, first + 3);
    }
}
