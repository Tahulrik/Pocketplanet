using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class FireSite : IBuildSite
{
    (Building building, SpriteRenderer front)[] candidates;
    int placementVersion;
    Building target;

    void RefreshCandidates()
    {
        if (candidates != null && placementVersion == Building.PlacementVersion)
            return;
        placementVersion = Building.PlacementVersion;
        var buildings = Object.FindObjectsByType<Building>();
        candidates = new (Building, SpriteRenderer)[buildings.Length];
        for (int i = 0; i < buildings.Length; i++)
            candidates[i] = (buildings[i], buildings[i].Facade);
    }

    public BuildSpot Find(Vector2 pointer)
    {
        target = TargetAt(pointer);
        bool fits = target != null && target.CanStartFire;
        return new BuildSpot(pointer, fits ? PlacementReason.None : PlacementReason.RuleViolation,
            row: fits ? BuildRowSelection.ActiveRow : null);
    }

    public bool Build(BuildSpot spot) =>
        spot.Fits && GodMode.Enabled && target != null && target.Ready && target.TryStartFire();

    Building TargetAt(Vector2 point)
    {
        if (!GodMode.Enabled || CityInterior.IsOpen || PlanetDistricts.IsUnderground || Saving.CitySaver.IsLoading)
            return null;
        RefreshCandidates();
        Building closest = null;
        float best = float.PositiveInfinity;
        foreach (var (building, front) in candidates)
        {
            if (building == null || !building.Ready || !WorldPicker.IsVisible(front)
                || !RowDepthStyle.IsInteractiveObject(building.gameObject) || !WorldPicker.Covers(front, point, 0))
                continue;
            float distance = ((Vector2)front.bounds.center - point).sqrMagnitude;
            if (distance >= best)
                continue;
            closest = building;
            best = distance;
        }
        return closest;
    }
}
