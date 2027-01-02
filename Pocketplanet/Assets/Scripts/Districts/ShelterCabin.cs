using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

internal sealed class ShelterCabin
{
    const float FeetInRoom = -135;
    const int BedsPerFloor = 4;

    readonly Bunker bunker;
    readonly Image image;
    readonly Image warning;
    internal UndergroundFinish Finish { get; }
    readonly BuriedFloors floors;
    readonly List<(SeekShelter stay, CitizenPortrait portrait)> occupants = new();
    static Sprite floorArt;
    int version = -1;
    internal RectTransform Root => image.rectTransform;

    internal ShelterCabin(Transform parent, Bunker shelter)
    {
        bunker = shelter;
        image = HouseWidgets.Panel(parent, bunker.name, 0, 0, 930, 560, Color.white);
        Finish = UndergroundFinish.Add(Root, "Bunker", shelter);
        floors = new BuriedFloors(Root, FloorArt);
        warning = HouseWidgets.Frame(Root, "Warning", 0, 0, 780, 200, HudFrame.Dark, 12);
        var text = OverlayFactory.CreateText(warning.transform, "No entrance", 120);
        text.color = HouseWidgets.Gold;
        text.rectTransform.anchoredPosition = Vector2.up * 10;
    }

    static Sprite FloorArt()
    {
        if (floorArt == null)
            floorArt = Resources.Load<Sprite>("Bunkers/Floor");
        return floorArt;
    }

    internal SeekShelter Hit(Vector2 screen, Camera view)
    {
        foreach (var item in occupants)
            if (item.stay.Inside && RectTransformUtility.RectangleContainsScreenPoint(item.portrait.Root, screen, view))
                return item.stay;
        return null;
    }

    internal void Refresh(SeekShelter selected, bool hasEntrance)
    {
        Root.gameObject.SetActive(!bunker.IsUnderConstruction);
        warning.gameObject.SetActive(bunker.Standing && !hasEntrance);
        int art = bunker.HasCollapsed ? 10 : bunker.Bunks * 3 + bunker.Stores;
        if (version != art)
        {
            image.sprite = DistrictArt.Tile(art);
            version = art;
        }
        floors.Show(bunker.Level);
        for (int i = occupants.Count - 1; i >= 0; i--)
            if (!occupants[i].stay.Inside || occupants[i].stay.Self == null)
            {
                Object.Destroy(occupants[i].portrait.Root.gameObject);
                occupants.RemoveAt(i);
            }
        foreach (var visit in bunker.Beds)
        {
            if (!visit.Inside || visit.Self == null || HasPortrait(visit))
                continue;
            occupants.Add((visit, new CitizenPortrait(Root, visit.Self, null)));
        }
        for (int i = 0; i < occupants.Count; i++)
        {
            var item = occupants[i];
            item.portrait.Root.anchoredPosition = PlaceOf(i);
            item.portrait.Highlight(item.stay == selected);
        }
    }

    // The room fills up before the floors below it.
    Vector2 PlaceOf(int index)
    {
        int below = index - bunker.RoomBeds;
        return below < 0 ? InRow(index) + Vector2.up * FeetInRoom
            : floors[Mathf.Min(below / BedsPerFloor, bunker.Level - 2)].Root.anchoredPosition + InRow(below % BedsPerFloor);
    }

    static Vector2 InRow(int index)
    {
        float x = 85 + (index / 2) * 101;
        return new Vector2(index % 2 == 0 ? -x : x, 0);
    }

    bool HasPortrait(SeekShelter visit)
    {
        foreach (var item in occupants)
            if (item.stay == visit)
                return true;
        return false;
    }
}
