using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Something underground that can be selected. Its transform may stand at the street, so ask here where it is.</summary>
internal interface IBuried
{
	PlanetCoord Foot { get; }
	Vector2 Size { get; }
	/// <summary>Changes whenever the actions on offer may have changed.</summary>
	int ActionState { get; }
	/// <summary>How its menu opens: rooms hang theirs under the ground, whatever has space around it gets a full circle.</summary>
	ArchShape MenuShape => ArchShape.Hanging;
}

internal static class Buried
{
	/// <summary>Also finds the bunker around someone who is sheltering.</summary>
	internal static bool TryFind(GameObject target, out IBuried place)
	{
		place = null;
		if (target == null)
			return false;
		if (target.TryGetComponent(out place))
			return true;
		if (target.TryGetComponent<CitizenBehaviour>(out var person) && person.CurrentAction is SeekShelter { Inside: true } stay)
			place = stay.Shelter;
		return place != null;
	}

	internal static Vector2 PositionOf(GameObject target) =>
		TryFind(target, out var place) ? PlanetHost.Active.Planet.Frame.ToWorld(place.Foot) : target.transform.position;
}
