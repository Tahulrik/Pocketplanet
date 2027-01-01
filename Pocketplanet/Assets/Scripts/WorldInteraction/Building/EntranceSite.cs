using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Bunker entrances stand like any building, but only where they lead to a bunker.</summary>
sealed class EntranceSite : IBuildSite
{
	readonly IBuildSite street;
	readonly EntranceRoutes entrances;
	readonly PlanetFrame frame;

	internal EntranceSite(IBuildSite street, EntranceRoutes entrances, PlanetFrame frame)
	{
		this.street = street;
		this.entrances = entrances;
		this.frame = frame;
	}

	public BuildSpot Find(Vector2 pointer)
	{
		var spot = street.Find(pointer);
		return !spot.Fits || entrances.LeadsFrom(frame.ToCoord(spot.Position).Arc).Count > 0
			? spot
			: new BuildSpot(spot.Position, PlacementReason.NoBunker, spot.Width, spot.Picture, spot.Row);
	}

	public bool Build(BuildSpot spot) => street.Build(spot);
}
