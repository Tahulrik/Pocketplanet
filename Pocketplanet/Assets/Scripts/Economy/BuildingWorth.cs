using System.Collections.Generic;
using Buildings;
using UnityEngine;

/// <summary>What buildings count for when points are handed out: one for the building and one for each level above the first.</summary>
internal static class BuildingWorth
{
    /// <summary>Every building that stands. Right after opening nobody is at work yet, so power and staff don't matter.</summary>
    internal static int OfStandingCity()
    {
        int worth = 0;
        foreach (var building in Object.FindObjectsByType<Building>())
            if (building.Ready)
                worth += Of(building);
        return worth;
    }

    /// <summary>Finds the buildings that run right now, and returns what they are worth together.</summary>
    internal static int OfRunningCity(List<Building> running)
    {
        running.Clear();
        int worth = 0;
        foreach (var building in Object.FindObjectsByType<Building>())
        {
            int own = Of(building);
            if (own == 0 || !building.DoesBusiness || building.IsOnFire)
                continue;
            running.Add(building);
            worth += own;
        }
        return worth;
    }

    internal static int Of(Building building) => building switch
    {
        Bridge or BunkerEntrance or RobotHangar or CleanPlant or AttractionBuilding or TimeMachine or AlienShip => 0,
        Building_Normal_Residence home => OfHome(home.buildingSize),
        Building_Normal_Service_Store shop => shop.Type.Level,
        EmergencyStation station => station.Level,
        IGrows plan => plan.Growth.Level,
        Building_PublicService_MissileSilo silo => silo.Slots.Bays,
        Resort resort => OfResort(resort.Level),
        _ => 1
    };

    static int OfHome(BuildingSize size) => size switch
    {
        BuildingSize.Large => 3,
        BuildingSize.Medium => 2,
        _ => 1
    };

    static int OfResort(ResortLevel level) => level == ResortLevel.GrandHotel ? 3 : level == ResortLevel.Hotel ? 2 : 1;
}
