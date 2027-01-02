#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

namespace TestLevels
{
	/// <summary>What stands in each test level, next to the bank of a new game.</summary>
	public static class LevelCatalog
	{
		public const string NewGame = "New Game";
		public const string StartingTown = "Starting Town";
		public const string EveryBuilding = "Every Building";
		public const string Shops = "Shops";
		public const string EmergencyServices = "Emergency Services";
		public const string Travel = "Travel";

		const string Home = "Building_Small_001";
		const float City = 12f;
		const float OtherLand = 28f;
		const float Sea = 19.5f;

		static readonly LevelBuilding[] Town =
		{
			new("Building_Normal_Store_Hardware", 13.05f, SurfaceRow.Front),
			new(Home, 10.7f, SurfaceRow.Front),
			new(Home, 11.2f, SurfaceRow.Middle, Home + " (1)"),
			new("Building_Small_002", 12.57f, SurfaceRow.Middle),
			new("Building_Small_003", 13.65f, SurfaceRow.Middle),
			new(Home, 9.5f, name: Home + " (2)"),
			new(Home, 14.9f, name: Home + " (3)"),
			new("PowerPlant", 10.1f, SurfaceRow.Back),
			new("WaterPlant", 14.2f, SurfaceRow.Back)
		};

		internal static IEnumerable<LevelBuilding> BuildingsOf(string level) => level switch
		{
			NewGame => Enumerable.Empty<LevelBuilding>(),
			StartingTown => Town,
			// Not everything fits on the first land, and somebody has to work on the other one.
			EveryBuilding => Town.Concat(Homes(6, City)).Concat(Homes(6, OtherLand)).Concat(Missing()),
			// The factories take the most room, and have to stand in range of the shops.
			Shops => Town.Concat(Factories()).Concat(Near(City, "Building_Normal_Store_Donut", "Building_Normal_Store_Barber",
				"Building_Normal_Store_Electric", "Building_Special_ItalianRestaurant")).Concat(Homes(10, City)),
			EmergencyServices => Town.Concat(Homes(8, City)).Concat(Near(City, "Special_Building_Hospital_White", "Special_Building_Politi",
				"Special_Building_BrandStation", "Special_Building_Missile_Silo")),
			Travel => Town.Concat(Near(Sea, "Bridge")).Concat(Homes(4, City)).Concat(Near(City, "Harbor", "Airport", "SubwayStation"))
				.Concat(Homes(4, OtherLand)).Concat(Near(OtherLand, "Harbor", "Airport", "SubwayStation")),
			_ => throw new System.ArgumentException($"There is no test level called {level}.")
		};

		static IEnumerable<LevelBuilding> Homes(int amount, float arc) => Enumerable.Repeat(new LevelBuilding(Home, arc), amount);

		// One for each shop of this level. For cars, one of them has to switch.
		static IEnumerable<LevelBuilding> Factories() => new[] { Goods.Food, Goods.Construction, Goods.Haircuts, Goods.Electronics }
			.Select(product => new LevelBuilding("Factory", City, product: product));

		static IEnumerable<LevelBuilding> Near(float arc, params string[] prefabs) => prefabs.Select(prefab => new LevelBuilding(prefab, arc));

		static bool IsAnotherLook(Building building) =>
			building is Building_Normal_Residence home && HomeCatalog.Looks(home)[0] != home;

		static IEnumerable<LevelBuilding> Missing() => Resources.LoadAll<GameObject>("Buildings")
			.Where(prefab => prefab.TryGetComponent<Building>(out var building) && building is not Building_Normal_Service_Bank
				&& Town.All(known => known.Prefab != prefab.name) && !IsAnotherLook(building))
			.OrderByDescending(prefab => prefab.GetComponent<AttractionBuilding>() != null).ThenBy(prefab => prefab.name).Select(prefab => new LevelBuilding(prefab.name, City));
	}
}
#endif
