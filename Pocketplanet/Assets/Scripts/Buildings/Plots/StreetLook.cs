using System.Collections.Generic;
using System.Linq;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Keeps a new home from looking like the ones next to it.</summary>
	internal static class StreetLook
	{
		const float Nearby = 1.8f;
		const float WidthTolerance = .001f;

		/// <summary>The planned building, or another look of it when a neighbour has that look already.</summary>
		public static GameObject Vary(GameObject prefab, PlacementResult place)
		{
			if (!prefab.TryGetComponent<Building_Normal_Residence>(out var home))
				return prefab;
			var seen = new HashSet<Sprite>(Neighbours(place).Select(neighbour => neighbour.Facade.sprite));
			if (!seen.Contains(home.Facade.sprite))
				return prefab;
			var others = HomeCatalog.Looks(home).Where(look => !seen.Contains(look.Facade.sprite)
				&& PlanetFootprint.For(look.gameObject).Width <= place.Range.Length + WidthTolerance).ToArray();
			return others.Length == 0 ? prefab : others[Random.Range(0, others.Length)].gameObject;
		}

		static IEnumerable<Building> Neighbours(PlacementResult place)
		{
			float circumference = PlanetHost.Active.Planet.Frame.Circumference;
			foreach (var occupant in Object.FindObjectsByType<PlanetOccupant>())
				if (occupant.Placement is { } other && other.Row == place.Row
					&& ArcRange.Distance(other.Range.Center, place.Range.Center, circumference) < Nearby
					&& HomeOn(occupant) is { } home)
					yield return home;
		}

		static Building HomeOn(PlanetOccupant occupant)
		{
			var standing = occupant.TryGetComponent<Building_ConstructionSite>(out var site) ? site.buildingPrefab : occupant.gameObject;
			return standing != null && standing.TryGetComponent<Building_Normal_Residence>(out var home) ? home : null;
		}
	}
}
