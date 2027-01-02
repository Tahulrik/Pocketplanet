using System;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Buildings stand on the ground in the active layer, or in a mountain's own layer.</summary>
sealed class SurfaceSite : IBuildSite
{
	readonly IPlanet planet;
	readonly Footprint footprint;
	readonly Buildings.IPlacementPreview preview;
	readonly Action<Vector2> release;

	internal SurfaceSite(IPlanet planet, GameObject prefab, Action<Vector2> release)
	{
		this.planet = planet;
		this.release = release;
		footprint = PlanetFootprint.For(prefab);
		preview = prefab.GetComponent<Buildings.IPlacementPreview>();
	}

	public BuildSpot Find(Vector2 pointer)
	{
		float arc = planet.Frame.ToCoord(pointer).Arc;
		var row = BuildRowSelection.ActiveRow;
		var result = row.HasValue ? planet.Placement.CheckPointedAt(footprint, arc, row.Value) : planet.Placement.Check(footprint, arc);
		return new BuildSpot(planet.Frame.ToWorld(new PlanetCoord(result.Range.Center, 0f)), result.Reason, result.Range.Length,
			preview?.PictureAt(result), row.HasValue ? result.Row : null);
	}

	public bool Build(BuildSpot spot)
	{
		release(spot.Position);
		return true;
	}
}
