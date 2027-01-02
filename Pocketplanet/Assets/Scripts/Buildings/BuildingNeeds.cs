using System.Collections.Generic;
using Citizens.Jobs;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	internal enum NeedKind { Power, Water, Workers, Goods, Missiles, Bunker }

	/// <summary>Short means it still works, but not fully or not for long.</summary>
	internal enum NeedLevel { Supplied, Short, Missing }

	internal readonly struct BuildingNeed
	{
		public NeedKind Kind { get; }
		public NeedLevel Level { get; }
		/// <summary>What the level means for this building, in a few words.</summary>
		public string Meaning { get; }

		public BuildingNeed(NeedKind kind, NeedLevel level, string meaning)
		{
			Kind = kind;
			Level = level;
			Meaning = meaning;
		}
	}

	/// <summary>What a building depends on, and whether it gets it.</summary>
	internal static class BuildingNeeds
	{
		public static List<BuildingNeed> Of(Building building)
		{
			var needs = new List<BuildingNeed>();
			if (!building.Ready)
				return needs;
			if (UsesUtilities(building))
			{
				needs.Add(Utility(NeedKind.Power, UtilityKind.Power, building.transform.position));
				needs.Add(Utility(NeedKind.Water, UtilityKind.Water, building.transform.position));
			}
			if (LabourMarket.StaffNeeded && building.Posts > 0)
				needs.Add(Workers(building));
			if (building is Building_Normal_Service { IsShop: true } shop)
				needs.Add(Stock(shop));
			if (building is Building_PublicService_MissileSilo { HasLauncher: true } silo)
				needs.Add(Ammunition(silo.Missiles));
			if (building is BunkerEntrance entrance && PlanetDistricts.Current is { } city)
				needs.Add(WayDown(city.Entrances, entrance));
			return needs;
		}

		internal static bool UsesUtilities(Building building) =>
			building is not (UtilityPlant or Bridge or BunkerEntrance or SubwayStation or Terminal or RobotHangar or VillainLair or CleanPlant or TimeMachine or AlienShip);

		static BuildingNeed Utility(NeedKind kind, UtilityKind service, Vector2 place)
		{
			var city = PlanetUtilities.For(PlanetHost.Active);
			if (city.HasClean(service))
				return new BuildingNeed(kind, NeedLevel.Supplied, "Supplied by a clean plant");
			bool unattended = false;
			foreach (var plant in city.Plants)
			{
				if (plant.Service != service || !plant.IsOperational)
					continue;
				if (IsAttended(plant))
					return new BuildingNeed(kind, NeedLevel.Supplied, "Supplied by the city");
				unattended = true;
			}
			if (unattended)
				return new BuildingNeed(kind, NeedLevel.Short, "Nobody works at the plant, stops soon");
			return service == UtilityKind.Power && city.HasPower(place)
				? new BuildingNeed(kind, NeedLevel.Short, "Runs on a backup generator")
				: new BuildingNeed(kind, NeedLevel.Missing, $"No {service.ToString().ToLowerInvariant()} plant is working");
		}

		static bool IsAttended(Building building) =>
			!LabourMarket.StaffNeeded || building.Posts == 0 || building.Staff is { AnyoneAtWork: true };

		static BuildingNeed Workers(Building building)
		{
			int present = building.Staff?.Present ?? 0;
			if (present >= building.Posts)
				return new BuildingNeed(NeedKind.Workers, NeedLevel.Supplied, $"{present} of {building.Posts} at work");
			if (present > 0)
				return new BuildingNeed(NeedKind.Workers, NeedLevel.Short, $"{present} of {building.Posts} at work");
			if (building is UtilityPlant plant && PlanetUtilities.For(PlanetHost.Active).HasClean(plant.Service))
				return new BuildingNeed(NeedKind.Workers, NeedLevel.Short, "Nobody at work, a clean plant stands in");
			if (building is UtilityPlant { IsOperational: true } or Factory { Running: true })
				return new BuildingNeed(NeedKind.Workers, NeedLevel.Short, "Nobody at work, stops soon");
			return new BuildingNeed(NeedKind.Workers, NeedLevel.Missing,
				building.Staff is { IsClosed: true } ? "Work slot closed" : building.Staff is { AnyoneHired: true } ? "Nobody at work yet" : "Nobody works here");
		}

		static BuildingNeed Ammunition(MissileStock stock) => new(NeedKind.Missiles,
			StockLevel(stock.Count, stock.Capacity),
			$"{stock.Count} of {stock.Capacity} left{(stock.Count == 0 ? ", refill them" : "")}");

		static NeedLevel StockLevel(int count, int capacity) =>
			count == 0 ? NeedLevel.Missing : count * 2 <= capacity ? NeedLevel.Short : NeedLevel.Supplied;

		static BuildingNeed WayDown(EntranceRoutes routes, BunkerEntrance entrance)
		{
			int bunkers = routes.ReachedFrom(entrance).Count;
			if (bunkers > 0)
				return new BuildingNeed(NeedKind.Bunker, NeedLevel.Supplied, bunkers == 1 ? "Leads to a bunker" : $"Leads to {bunkers} bunkers");
			return routes.AwaitsBunker(entrance)
				? new BuildingNeed(NeedKind.Bunker, NeedLevel.Short, "Its bunker is still being built")
				: new BuildingNeed(NeedKind.Bunker, NeedLevel.Missing, "No bunker nearby, leads nowhere yet");
		}

		static BuildingNeed Stock(Building_Normal_Service shop) => GoodsSupply.Covers(shop)
			? new BuildingNeed(NeedKind.Goods, StockLevel(shop.Stock.Count, shop.StockLimit), $"{shop.Stock.Count} of {shop.StockLimit} in stock")
			: new BuildingNeed(NeedKind.Goods, NeedLevel.Missing, "No working factory nearby makes its goods");
	}
}
