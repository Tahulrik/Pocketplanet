using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>The people behind the windows of one part of a station.</summary>
internal sealed class StationWindows
{
    const float RoomyScale = 2.4f;
    const float CoreScale = 1.9f;
    const float Feet = -.26f;
    static readonly float[] Core = { -.15f, .15f };
    static readonly float[] Habitation = { -.525f, -.175f, .175f, .525f };
    static readonly float[] MedicalBay = { -.375f, .375f };

    readonly FigureCrowd people;
    readonly float[] places;
    readonly float scale;

    StationWindows(SpriteRenderer part, string frameName, float[] places, float scale)
    {
        this.scale = scale;
        this.places = places;
        part.gameObject.AddComponent<SortingGroup>().sortingOrder = part.sortingOrder;
        part.sortingOrder = 0;
        var cabin = new GameObject("Visitors").transform;
        cabin.SetParent(part.transform, false);
        cabin.localScale = Vector3.one * scale;
        people = new FigureCrowd(cabin, null, 1);
        var frame = new GameObject("Window frames").AddComponent<SpriteRenderer>();
        frame.transform.SetParent(part.transform, false);
        frame.sprite = Resources.Load<Sprite>($"StationParts/{frameName}");
        frame.sortingOrder = 2;
    }

    /// <summary>Null for a part where nobody stays.</summary>
    internal static StationWindows For(StationPart part, SpriteRenderer picture) => part switch
    {
        StationPart.Core => new StationWindows(picture, "CoreFrame", Core, CoreScale),
        StationPart.Habitation => new StationWindows(picture, "HabitationFrame", Habitation, RoomyScale),
        StationPart.MedicalBay => new StationWindows(picture, "MedicalBayFrame", MedicalBay, RoomyScale),
        _ => null
    };

    internal void Show(IReadOnlyList<CitizenBehaviour> visitors)
    {
        people.Begin();
        for (int i = 0; i < visitors.Count && i < places.Length; i++)
            people.Place(visitors[i], new Vector2(places[i], Feet) / scale);
        people.Finish();
    }
}
