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

    internal static event System.Action Arrived;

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
        foreach (var group in ArrivalGroup.Timed)
            if (Random.value < CheckSeconds / 60f / group.Minutes && IsExpected(group) && TryArrive(group))
                return;
        if (!StreetEvents.TryByChance())
            GuestArrival.TryByChance();
    }

    internal static bool IsExpected(ArrivalGroup group) =>
        FindObjectsByType<Building>().Count(building => building.Ready) >= SmallestCity && Missing(group).Count > 0;

    /// <summary>For the events menu.</summary>
    internal static string Summon(ArrivalGroup group)
    {
        if (!GodMode.Enabled)
            return "Requires God mode";
        if (TryArrive(group))
            return null;
        return Missing(group).Count == 0 ? "Already in the city or reserved" : "No room yet";
    }

    internal static bool TryArrive(ArrivalGroup group)
    {
        var missing = Missing(group);
        if (missing.Count == 0 || !TryRaise(missing[Random.Range(0, missing.Count)]))
            return false;
        EventJingles.Play(group.Sound);
        return true;
    }

    static bool TryRaise(Arrival arrival)
    {
        var prefab = Resources.Load<GameObject>(arrival.Path);
        if (prefab.TryGetComponent<AlienShip>(out _))
        {
            if (FindAirspace(prefab) is not { } sky)
                return false;
            Raise(arrival, prefab, sky);
            return true;
        }
        if (FindPlot(prefab) is { } plot)
            Raise(arrival, prefab, plot);
        else if (prefab.TryGetComponent<VillainLair>(out _))
            return false;
        else if (!prefab.TryGetComponent<ITemporaryBuilding>(out _))
            KeepForLater(prefab);
        else if (FindCoveredPlot(prefab) is { } shared)
            Raise(arrival, prefab, shared);
        else
            return false;
        return true;
    }

    static void KeepForLater(GameObject prefab)
    {
        GameHandler.Instance.Reserve.Add(prefab.name);
        ArrivalNotice.Show(null, CardInfo.Of(prefab).Name + ": no space yet", "Find it under Special in the Build menu");
    }

    static void Raise(Arrival arrival, GameObject prefab, PlacementResult plot)
    {
        var building = Instantiate(prefab).GetComponent<Building>();
        PlanetOccupant.On(building.gameObject, OccupantKind.Building).Settle(plot);
        WorldObjects.Targets.Add(building.gameObject);
        ((IComesByItself)building).Appear();
        ArrivalNotice.Show(building, arrival.Title, arrival.Detail);
        Arrived?.Invoke();
    }

    static PlacementResult? FindAirspace(GameObject prefab)
    {
        var planet = PlanetHost.Active.Planet;
        var footprint = PlanetFootprint.For(prefab);
        var homes = Building_Normal_Residence.All;
        float start = homes.Count > 0
            ? Reach.ArcOf(homes[Random.Range(0, homes.Count)]) : Random.value * planet.Frame.Circumference;
        var profile = planet.Surface.Profile;
        for (int step = 0; step < profile.SampleCount; step++)
        {
            int offset = (step + 1) / 2 * (step % 2 == 0 ? -1 : 1);
            var range = ArcRange.Centered(start + offset * profile.Spacing, footprint.Width, planet.Frame.Circumference);
            if (profile.TerrainAt(range.Center) == TerrainKind.Land && planet.Surface.Airspace.IsFree(range))
                return new PlacementResult(PlacementReason.None, SurfaceRow.Front, range);
        }
        return null;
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

    static PlacementResult? FindCoveredPlot(GameObject prefab)
    {
        var planet = PlanetHost.Active.Planet;
        var footprint = PlanetFootprint.For(prefab);
        float start = Random.value * planet.Frame.Circumference;
        return (prefab.GetComponent<Building>().Posts > 0 ? planet.Placement.FindOverlapping(footprint, start, HeightOf, ResidentsReach()) : null)
            ?? planet.Placement.FindOverlapping(footprint, start, HeightOf);
    }

    // Low buildings leave most of a visitor in sight. Whatever isn't a finished building must not be covered.
    static float? HeightOf(IPlanetOccupant occupant) =>
        occupant is PlanetOccupant { Kind: OccupantKind.Building } place && place.TryGetComponent<Building>(out var building)
            && !building.fromConstruction && building.Facade != null ? building.Facade.localBounds.size.y : null;

    static System.Func<float, bool> ResidentsReach()
    {
        var homes = FindObjectsByType<Building_Normal_Residence>().Where(home => home.Ready && home.Inhabitants.Count > 0).Select(Reach.ArcOf).ToList();
        return arc => homes.Any(home => Reach.Land.SameLand(home, arc) || Reach.Transit is { } transit && transit.Connects(home, arc));
    }

    static IReadOnlyList<Arrival> Missing(ArrivalGroup group)
    {
        var present = StandingBuildings.Names();
        var reserve = GameHandler.Instance.Reserve;
        return group.Members.Where(arrival => !present.Contains(arrival.Prefab) && reserve.CountOf(arrival.Prefab) == 0).ToList();
    }
}
