using System.Collections.Generic;
using Buildings;
using UnityEngine;

internal static class BuildingEvents
{
	public static string Promote(IReadOnlyList<Building_Normal_Service> services, bool targeted)
	{
		Goods missing = targeted ? Missing(services) : Goods.None;
		Building_Normal_Service_Store selected = null;
		ShopType next = null;
		int best = -1;
		int matches = 0;
		foreach (var service in services)
		{
			if (service is not Building_Normal_Service_Store shop || shop == null || !shop.Open || shop.IsUnderWork)
				continue;
			foreach (var choice in ShopType.All)
			{
				if (!shop.GainsFrom(choice, missing) || !GoodsSupply.CoversAt(Citizens.Reach.ArcOf(shop), choice.Products))
					continue;
				int score = Priority(choice.Products & missing);
				if (score < best)
					continue;
				if (score > best)
				{
					best = score;
					matches = 0;
				}
				if (Random.Range(0, ++matches) != 0)
					continue;
				selected = shop;
				next = choice;
			}
		}
		if (selected == null || !selected.TryUpgrade(next))
			return null;
		return best > 0 ? $"Building a needed {next.Name}" : $"Free upgrade to {next.Name} started";
	}

	static Goods Missing(IReadOnlyList<Building_Normal_Service> services)
	{
		var missing = Goods.Food | Goods.Cars;
		foreach (var service in services)
			if (service != null && service.DoesBusiness)
				missing &= ~ProductsSoon(service);
		return missing;
	}

	static Goods ProductsSoon(Building_Normal_Service service) =>
		service is Building_Normal_Service_Store shop ? shop.FutureProducts : service.Products;

	static int Priority(Goods added) => (added & Goods.Food) != 0 ? 2 : (added & Goods.Cars) != 0 ? 1 : 0;

	public static string Demote(GameHandler game)
	{
		Building_Normal_Service_Store selected = null;
		int count = 0;
		foreach (var service in game.Finances.Services)
			if (service is Building_Normal_Service_Store shop && shop != null &&
				shop.CanLoseLevel && Random.Range(0, ++count) == 0)
				selected = shop;
		if (selected != null && selected.LoseLevel() is { } lost)
			return $"{lost.Name} closed, now {selected.DisplayName}";

		Building_Normal_Residence home = null;
		foreach (var candidate in Object.FindObjectsByType<Building_Normal_Residence>())
			if (candidate.IsOperational && candidate.CanRenovate &&
				candidate.buildingSize is BuildingSize.Medium or BuildingSize.Large && Random.Range(0, ++count) == 0)
				home = candidate;
		if (home == null)
			return null;
		return game.ConstructionHandler.UpgradeSelectedBuilding(home, HomeCatalog.Below(home).gameObject)
			? "House downsized" : null;
	}

	public static string Abandon()
	{
		Building selected = null;
		int count = 0;
		foreach (var candidate in Object.FindObjectsByType<Building>())
			if (candidate is Building_Normal_Residence or Building_Normal_Service_Store && candidate.CanAbandon && Random.Range(0, ++count) == 0)
				selected = candidate;
		if (selected == null || !selected.TryAbandon())
			return null;
		return selected is Building_Normal_Residence ? "House abandoned" : "Shop abandoned";
	}
}
