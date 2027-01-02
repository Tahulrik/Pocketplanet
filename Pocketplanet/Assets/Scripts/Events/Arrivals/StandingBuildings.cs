using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;

/// <summary>What the city has, by the names of the prefabs. Construction sites count, ruins don't.</summary>
internal static class StandingBuildings
{
    internal static HashSet<string> Names()
    {
        var names = new HashSet<string>();
        foreach (var building in Object.FindObjectsByType<Building>())
            if (HasGround(building))
                names.Add(BuildingCatalog.NameOf(building.gameObject));
        foreach (var site in Object.FindObjectsByType<Building_ConstructionSite>())
            if (HasGround(site))
                names.Add(site.buildingPrefab.name);
        return names;
    }

    static bool HasGround(Component thing) => thing.TryGetComponent<PlanetOccupant>(out var occupant) && occupant.IsReserved;
}
