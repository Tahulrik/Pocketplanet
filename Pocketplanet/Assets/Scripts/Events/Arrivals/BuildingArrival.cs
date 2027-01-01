using System.Collections.Generic;
using System.Linq;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;

/// <summary>Now and then a building that nobody can build comes up somewhere on the planet.</summary>
internal sealed class BuildingArrival : MonoBehaviour
{
    const float CheckSeconds = 60f;
    const int SmallestCity = 5;

    /// <summary>Tests switch it off, so that nothing turns up in the middle of one.</summary>
    internal static bool IsOn { get; set; } = true;

    float untilCheck = CheckSeconds;

    void Update()
    {
        if (!IsOn || CitySaver.IsLoading || CityInterior.IsOpen)
            return;
        untilCheck -= Time.deltaTime;
        if (untilCheck > 0f)
            return;
        untilCheck += CheckSeconds;
        ArriveByChance();
    }

    // At most one at a time, so that two notices never cover each other.
    static void ArriveByChance()
    {
        foreach (var group in ArrivalGroup.All)
            if (Random.value < CheckSeconds / 60f / group.Minutes && IsExpected(group) && TryArrive(group))
                return;
        GuestArrival.TryByChance();
    }

    internal static bool IsExpected(ArrivalGroup group) =>
        FindObjectsByType<Building>().Count(building => building.Ready) >= SmallestCity && Missing(group).Count > 0;

    /// <summary>For the events menu. Only god mode may call it, even when all of them stand already.</summary>
    internal static void Summon(ArrivalGroup group)
    {
        if (GodMode.Enabled)
            TryArrive(group);
    }

    internal static bool TryArrive(ArrivalGroup group)
    {
        var missing = Missing(group);
        var choices = missing.Count > 0 ? missing : group.Members;
        return TryRaise(choices[Random.Range(0, choices.Count)]);
    }

    static bool TryRaise(Arrival arrival)
    {
        var prefab = Resources.Load<GameObject>(arrival.Path);
        if (FindPlot(prefab) is not { } plot)
            return false;
        var building = Instantiate(prefab).GetComponent<Building>();
        PlanetOccupant.On(building.gameObject, OccupantKind.Building).Settle(plot);
        WorldObjects.Targets.Add(building.gameObject);
        ((IComesByItself)building).Appear();
        ArrivalNotice.Show(building, arrival.Title, arrival.Detail);
        return true;
    }

    // Whatever needs a worker stands where residents can get to, as long as there is space.
    static PlacementResult? FindPlot(GameObject prefab)
    {
        var planet = PlanetHost.Active.Planet;
        var footprint = PlanetFootprint.For(prefab);
        float start = Random.value * planet.Frame.Circumference;
        return (prefab.GetComponent<Building>().Posts > 0 ? planet.Placement.FindAnywhere(footprint, start, ResidentsReach()) : null)
            ?? planet.Placement.FindAnywhere(footprint, start);
    }

    static System.Func<float, bool> ResidentsReach()
    {
        var homes = FindObjectsByType<Building_Normal_Residence>().Where(home => home.Ready && home.Inhabitants.Count > 0).Select(Reach.ArcOf).ToList();
        return arc => homes.Any(home => Reach.Land.SameLand(home, arc) || Reach.Transit is { } transit && transit.Connects(home, arc));
    }

    static IReadOnlyList<Arrival> Missing(ArrivalGroup group)
    {
        var present = FindObjectsByType<Building>().Select(building => BuildingCatalog.NameOf(building.gameObject))
            .Concat(FindObjectsByType<Building_ConstructionSite>().Select(site => site.buildingPrefab.name)).ToHashSet();
        return group.Members.Where(arrival => !present.Contains(arrival.Prefab)).ToList();
    }
}
