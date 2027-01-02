using System.Collections.Generic;
using Buildings;
using UnityEngine;
using UnityEngine.UI;
using static HouseWidgets;

internal sealed class UndergroundFinish : MonoBehaviour
{
    readonly List<RoomWealth> floors = new();
    RectTransform layer;
    Image planter;
    BuriedBuilding room;
    WealthGrowth city;
    float next;
    int planting;

    internal Building Owner { get; set; }

    internal static UndergroundFinish Add(RectTransform wall, string category = null, BuriedBuilding room = null)
    {
        var finish = wall.gameObject.AddComponent<UndergroundFinish>();
        finish.room = room;
        finish.layer = OverlayFactory.CreateRect(wall, "Condition");
        var size = wall.rect.size;
        finish.layer.sizeDelta = size;
        finish.layer.SetAsFirstSibling();
        finish.AddFloor(finish.layer);
        float width = Mathf.Min(146, size.x * .18f);
        float x = size.x * .5f - width * .74f;
        float y = size.y * .5f - width * .68f;
        if (category != null)
            Panel(finish.layer, "Building type", -x, y, width, width, Color.white, BuildingIcons.Load(category)).preserveAspect = true;
        finish.planter = Panel(finish.layer, "Planter", size.y < 300 ? -x : x, size.y < 300 ? -72 : y, width, width * 12 / 26, Color.white);
        finish.planter.enabled = false;
        return finish;
    }

    internal void AddFloor(RectTransform wall)
    {
        floors.Add(RoomWealth.Create(wall, wall.GetEntityId().GetHashCode(), industrial: true));
        next = 0;
    }

    void OnEnable() => next = 0;

    void LateUpdate()
    {
        bool standing = !room || room.Standing;
        if (layer.gameObject.activeSelf != standing)
        {
            layer.gameObject.SetActive(standing);
            next = 0;
        }
        if (!standing || Time.time < next || !GameHandler.Instance)
            return;
        next = Time.time + 1;
        if (!Owner && !city)
            city = GameHandler.Instance.GetComponent<WealthGrowth>();
        float look = Owner ? Owner.Wealth.Look : BuildingWealth.LookAt(city?.Average ?? CityScale.Start);
        foreach (var floor in floors)
            floor.Show(look);
        float mood = CityScale.Look(GameHandler.Instance.Mood.Average, 60);
        int state = Mathf.RoundToInt(mood * 20);
        if (planting == state)
            return;
        if (state != 0 && System.Math.Sign(planting) != System.Math.Sign(state))
            planter.sprite = Resources.Load<Sprite>(state > 0 ? "Signs/Flowers" : "Signs/Wilted");
        planting = state;
        planter.enabled = state != 0;
        planter.color = new Color(1, 1, 1, .6f + .4f * Mathf.Abs(mood));
    }
}
