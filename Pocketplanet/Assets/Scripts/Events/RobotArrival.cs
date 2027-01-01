using System.Linq;
using Buildings;
using Military;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Now and then the hangar of a giant robot comes up somewhere on the planet. There is only one at a time.</summary>
internal sealed class RobotArrival : MonoBehaviour
{
    const string Hangar = "Buildings/Landmarks/RobotHangar";

    /// <summary>Tests switch it off, so that nothing turns up in the middle of one.</summary>
    internal static bool IsOn { get; set; } = true;

    float untilCheck = RobotRules.ArrivalCheckSeconds;

    void Update()
    {
        if (!IsOn || Saving.CitySaver.IsLoading || CityInterior.IsOpen)
            return;
        untilCheck -= Time.deltaTime;
        if (untilCheck > 0f)
            return;
        untilCheck += RobotRules.ArrivalCheckSeconds;
        if (Random.value < RobotRules.ArrivalChance && IsExpected)
            TryArrive();
    }

    internal static bool IsExpected => FindObjectsByType<Building>() is { } buildings
        && buildings.Count(building => building.Ready) >= RobotRules.SmallestCity
        && !buildings.Any(building => building is RobotHangar)
        && !FindObjectsByType<Building_ConstructionSite>().Any(site => site.buildingPrefab.TryGetComponent<RobotHangar>(out _));

    /// <summary>For the debug menu. Only god mode may call it, even when there is one already.</summary>
    internal static void Summon()
    {
        if (GodMode.Enabled)
            TryArrive();
    }

    internal static bool TryArrive()
    {
        var prefab = Resources.Load<GameObject>(Hangar);
        var planet = PlanetHost.Active.Planet;
        if (planet.Placement.FindAnywhere(PlanetFootprint.For(prefab), Random.value * planet.Frame.Circumference) is not { } plot)
            return false;
        var hangar = Instantiate(prefab).GetComponent<RobotHangar>();
        PlanetOccupant.On(hangar.gameObject, OccupantKind.Building).Settle(plot);
        WorldObjects.Targets.Add(hangar.gameObject);
        HangarRise.Begin(hangar);
        ArrivalNotice.Show(hangar, "A giant robot has appeared", "It fights Blockzilla. Tap to see it");
        return true;
    }
}
