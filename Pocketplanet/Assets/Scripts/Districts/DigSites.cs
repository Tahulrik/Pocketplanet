using System.Collections.Generic;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Draws everything that is being built underground, also what a building on the street will have below it.</summary>
internal sealed class DigSites
{
    const float Units = 1000;

    readonly RectTransform root;
    readonly PlanetDistricts city;
    readonly Dictionary<IWorkInProgress, DigSite> sites = new();
    readonly List<IWorkInProgress> over = new();

    internal DigSites(RectTransform root, PlanetDistricts city)
    {
        this.root = root;
        // Their own canvas, so the work does not rebuild the whole underground.
        root.gameObject.AddComponent<Canvas>();
        this.city = city;
    }

    /// <summary>The ground below the street was taken or freed.</summary>
    internal void Find(OccupancyTrack track)
    {
        foreach (var entry in track.OccupantsIn(new ArcRange(0, city.Planet.Frame.Circumference, city.Planet.Frame.Circumference)))
            if (entry.Occupant is PlanetOccupant plot && plot.TryGetComponent<Building_ConstructionSite>(out var site) && site.buildingPrefab != null
                && BuriedPart.Of(site.buildingPrefab, entry.Range.Length, out var part))
                Add(site, site, entry.Range.Center, part.Depth, part.Size);
    }

    internal void Draw()
    {
        AddNew(city.Network.Shelters);
        AddNew(city.Vaults.All);
        AddNew(city.Generators.All);
        foreach (var (work, site) in sites)
            if (site.IsOver || !site.IsFinished && IsGivenUp(work, site.Place))
                over.Add(work);
            else
                site.Draw();
        foreach (var work in over)
            Remove(work);
        over.Clear();
    }

    void AddNew(IReadOnlyList<BuriedBuilding> rooms)
    {
        for (int i = 0; i < rooms.Count; i++)
            if (rooms[i].IsUnderConstruction)
                Add(rooms[i], rooms[i], rooms[i].Arc, BuriedBuilding.Depth, rooms[i].Size);
            else if (rooms[i].Growth is { } growth)
                Add(rooms[i], growth, rooms[i].Arc, BuriedBuilding.DepthOfFloor(rooms[i].Level + 1), BuriedBuilding.FloorSize);
    }

    static bool IsGivenUp(IWorkInProgress work, MonoBehaviour place) =>
        place == null || work is TimedWork && place is BuriedBuilding room && room.Growth != work;

    void Add(MonoBehaviour place, IWorkInProgress work, float arc, float depth, Vector2 size)
    {
        if (sites.ContainsKey(work))
            return;
        var site = new DigSite(root, place, work, size * Units);
        var frame = city.Planet.Frame;
        site.Root.anchoredPosition = frame.Outward(arc) * ((frame.Radius - depth) * Units);
        site.Root.localRotation = frame.UprightRotation(arc);
        sites.Add(work, site);
    }

    void Remove(IWorkInProgress work)
    {
        Object.Destroy(sites[work].Root.gameObject);
        sites.Remove(work);
    }
}
