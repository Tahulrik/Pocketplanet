using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

internal sealed class FireSite : IBuildSite
{
    readonly (Building building, SpriteRenderer front)[] candidates;

    internal FireSite()
    {
        var buildings = Object.FindObjectsByType<Building>();
        candidates = new (Building, SpriteRenderer)[buildings.Length];
        for (int i = 0; i < buildings.Length; i++)
            candidates[i] = (buildings[i], buildings[i].Facade);
    }

    public BuildSpot Find(Vector2 pointer)
    {
        var target = TargetAt(pointer);
        bool fits = target != null && target.CanStartFire;
        return new BuildSpot(pointer, fits ? PlacementReason.None : PlacementReason.RuleViolation,
            row: fits ? BuildRowSelection.ActiveRow : null);
    }

    public bool Build(BuildSpot spot) =>
        spot.Fits && TargetAt(spot.Position) is { } building && building.TryStartFire();

    Building TargetAt(Vector2 point)
    {
        if (!GodMode.Enabled || CityInterior.IsOpen || PlanetDistricts.IsUnderground || Saving.CitySaver.IsLoading)
            return null;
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
