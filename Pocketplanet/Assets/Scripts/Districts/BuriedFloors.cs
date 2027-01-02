using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>The floors below one buried room. They are made when its level first needs them.</summary>
internal sealed class BuriedFloors
{
    readonly RectTransform room;
    readonly Func<Sprite> art;
    readonly Action<BuriedFloor> furnish;
    readonly List<BuriedFloor> floors = new();

    internal BuriedFloors(RectTransform room, Func<Sprite> art, Action<BuriedFloor> furnish = null)
    {
        this.room = room;
        this.art = art;
        this.furnish = furnish;
    }

    internal BuriedFloor this[int index] => floors[index];

    internal void Show(int level)
    {
        while (floors.Count < level - 1)
        {
            var floor = new BuriedFloor(room, art(), floors.Count + 2);
            floors.Add(floor);
            room.GetComponent<UndergroundFinish>()?.AddFloor(floor.Root);
            furnish?.Invoke(floor);
        }
        for (int i = 0; i < floors.Count; i++)
            floors[i].Root.gameObject.SetActive(i < level - 1);
    }
}
