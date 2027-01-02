using PocketPlanet.Planet;
using Saving;

namespace Buildings
{
	/// <summary>What a move costs, how long it takes and where a building may go.</summary>
	internal static class MoveRules
	{
		internal const int Price = 2;

		/// <summary>Taking it down and putting it up again is as much work as building it.</summary>
		public static float SecondsFor(Building building) => WorkTimes.ToBuild(building.gameObject);

		/// <summary>The plot it needs. Its own pictures have the size of the layer it stands in, so the prefab is measured.</summary>
		public static Footprint FootprintOf(Building building)
		{
			var prefab = new BuildingCatalog().Find(BuildingCatalog.NameOf(building.gameObject));
			return PlanetFootprint.For(prefab != null ? prefab : building.gameObject);
		}
	}
}
