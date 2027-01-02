using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Buried buildings take free ground below land, at one depth.</summary>
sealed class BuriedSite : IBuildSite
{
	readonly PlanetDistricts city;
	readonly BuriedBuilding kind;

	internal BuriedSite(PlanetDistricts city, BuriedBuilding kind)
	{
		this.city = city;
		this.kind = kind;
	}

	PlanetFrame Frame => city.Planet.Frame;

	public BuildSpot Find(Vector2 pointer)
	{
		float arc = Frame.ToCoord(pointer).Arc;
		var reason = city.Ground.Vacant(arc) ? PlacementReason.None : PlacementReason.Occupied;
		return new BuildSpot(Frame.ToWorld(new PlanetCoord(arc, -BuriedBuilding.Depth)), reason, BuriedBuilding.Width);
	}

	public bool Build(BuildSpot spot)
	{
		var room = city.Dig(kind, Frame.ToCoord(spot.Position).Arc);
		if (room == null)
			return false;
		room.BeginConstruction();
		return true;
	}
}
