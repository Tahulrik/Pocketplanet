using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

internal sealed class ShelterCabin
{
    readonly Bunker bunker;
    readonly Image image;
    readonly Image warning;
    readonly List<(SeekShelter stay, CitizenPortrait portrait)> occupants = new();
    int version = -1;
    internal RectTransform Root => image.rectTransform;

    internal ShelterCabin(Transform parent, Bunker shelter)
    {
        bunker = shelter;
        image = HouseWidgets.Panel(parent, bunker.name, 0, 0, 930, 560, Color.white);
        warning = HouseWidgets.Frame(Root, "Warning", 0, 0, 780, 200, HudFrame.Dark, 12);
        var text = OverlayFactory.CreateText(warning.transform, "No entrance", 120);
        text.color = HouseWidgets.Gold;
        text.rectTransform.anchoredPosition = Vector2.up * 10;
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
            float x = 85 + (i / 2) * 101;
            item.portrait.Root.anchoredPosition = new Vector2(i % 2 == 0 ? -x : x, -135);
            item.portrait.Highlight(item.stay == selected);
        }
    }

    bool HasPortrait(SeekShelter visit)
    {
        foreach (var item in occupants)
            if (item.stay == visit)
                return true;
        return false;
    }
}
