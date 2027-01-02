using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Draws the ladders below entrances and the corridors to their bunkers. Its pictures are used again for the next drawing.</summary>
internal sealed class EntranceDrawing
{
    const float Units = 1000;
    const float CorridorDepth = .715f;
    const float CorridorHeight = 206;
    const float LadderTop = .033f;
    const float LadderWidth = 180;
    const float RoofDepth = .318f;
    readonly RectTransform root;
    readonly PlanetFrame frame;
    readonly List<Image> pictures = new();
    int used;

    internal EntranceDrawing(Transform parent, string name, PlanetFrame frame)
    {
        root = OverlayFactory.CreateRect(parent, name);
        this.frame = frame;
    }

    internal void Begin() => used = 0;

    internal void End()
    {
        for (int i = used; i < pictures.Count; i++)
            pictures[i].gameObject.SetActive(false);
    }

    internal void Add(float arc, IReadOnlyList<Bunker> leads, Color color)
    {
        bool aboveBunker = false;
        foreach (var bunker in leads)
        {
            bool below = ArcRange.Distance(arc, bunker.Arc, frame.Circumference) < Bunker.Width / 2;
            aboveBunker |= below;
            if (!below)
                AddCorridor(arc, bunker.Arc, color);
        }
        AddLadder(arc, aboveBunker ? RoofDepth : CorridorDepth, color);
    }

    void AddLadder(float arc, float bottom, Color color)
    {
        var ladder = Next(DistrictArt.Tile(12), new Vector2(LadderWidth, (bottom - LadderTop) * Units), color);
        ladder.anchoredPosition = At(arc, (bottom + LadderTop) / 2);
        ladder.localRotation = frame.UprightRotation(arc);
    }

    void AddCorridor(float from, float to, Color color)
    {
        Vector2 a = At(from, CorridorDepth), b = At(to, CorridorDepth);
        var corridor = Next(DistrictArt.Tile(9), new Vector2((a - b).magnitude, CorridorHeight), color);
        corridor.anchoredPosition = (a + b) / 2;
        corridor.localRotation = frame.UprightRotation(from + ArcRange.SignedDelta(from, to, frame.Circumference) / 2);
    }

    Vector2 At(float arc, float depth) => frame.Outward(arc) * ((frame.Radius - depth) * Units);

    RectTransform Next(Sprite art, Vector2 size, Color color)
    {
        if (used == pictures.Count)
            pictures.Add(HouseWidgets.Panel(root, "Part", 0, 0, 0, 0, Color.white));
        var picture = pictures[used++];
        picture.gameObject.SetActive(true);
        picture.sprite = art;
        picture.color = color;
        picture.rectTransform.sizeDelta = size;
        picture.rectTransform.SetAsLastSibling();
        return picture.rectTransform;
    }
}
