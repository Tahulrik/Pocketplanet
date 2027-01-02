using System;
using System.Collections.Generic;
using PocketPlanet.Planet;
using UnityEngine;

internal interface IRoomPicture
{
    RectTransform Root { get; }
}

/// <summary>Keeps one picture in place for every buried building of a kind.</summary>
internal sealed class BuriedPictures<TRoom, TPicture> where TRoom : BuriedBuilding where TPicture : IRoomPicture
{
    const float Units = 1000;

    readonly PlanetFrame frame;
    readonly Func<TPicture> create;
    readonly Dictionary<TRoom, TPicture> pictures = new();
    readonly List<TRoom> gone = new();

    internal BuriedPictures(PlanetFrame frame, Func<TPicture> create)
    {
        this.frame = frame;
        this.create = create;
    }

    internal TPicture Of(TRoom room)
    {
        if (!pictures.TryGetValue(room, out var picture))
        {
            picture = create();
            Place(picture, room.Arc, BuriedBuilding.Depth);
            pictures.Add(room, picture);
            UndergroundFinish.Add(picture.Root, room is Vault ? "Vault" : "Generator", room);
        }
        picture.Root.gameObject.SetActive(!room.IsUnderConstruction);
        return picture;
    }

    internal void Place(TPicture picture, float arc, float depth)
    {
        picture.Root.anchoredPosition = frame.Outward(arc) * ((frame.Radius - depth) * Units);
        picture.Root.localRotation = frame.UprightRotation(arc);
    }

    internal void KeepOnly(IReadOnlyList<TRoom> rooms)
    {
        if (pictures.Count <= rooms.Count)
            return;
        gone.Clear();
        foreach (var room in pictures.Keys)
            if (room == null || !Contains(rooms, room))
                gone.Add(room);
        foreach (var room in gone)
        {
            UnityEngine.Object.Destroy(pictures[room].Root.gameObject);
            pictures.Remove(room);
        }
    }

    static bool Contains(IReadOnlyList<TRoom> rooms, TRoom room)
    {
        for (int i = 0; i < rooms.Count; i++)
            if (rooms[i] == room)
                return true;
        return false;
    }
}
