using System.Collections.Generic;
using Buildings;
using UnityEngine;

/// <summary>The building that Blockzilla is out to destroy.</summary>
internal static class Prey
{
	/// <summary>Any home or shop. Only when none is left, any other building but a bridge.</summary>
	public static Building PickAnother(Building previous)
	{
		var houses = new List<Building>();
		var others = new List<Building>();
		foreach (var building in Object.FindObjectsByType<Building>())
			if (building != previous && building is not Bridge && CanBeHunted(building))
				(building is Building_Normal ? houses : others).Add(building);
		var choice = houses.Count > 0 ? houses : others;
		return choice.Count > 0 ? choice[Random.Range(0, choice.Count)] : null;
	}

	public static bool CanBeHunted(Building building) =>
		building != null && building.Ready && building.TakesDamage && building.Health > 0f;
}
