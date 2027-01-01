using System.Collections.Generic;
using System.Linq;
using Buildings;
using UnityEngine;

/// <summary>Changes the type of a shop: what it sells at the first level, or a bigger kind of shop.</summary>
internal static class ShopActions
{
	public static IEnumerable<ContextAction> For(Building_Normal_Service_Store shop)
	{
		yield return Choose(shop, "Trade", BuildingIcons.Shop, type => type.Level == 1);
		yield return Choose(shop, "Upgrade", ActionIcons.Upgrade, type => type.Level > 1);
	}

	static ContextAction Choose(Building_Normal_Service_Store shop, string label, Sprite icon, System.Func<ShopType, bool> belongs)
	{
		var now = shop.Type;
		var types = ShopType.All.Where(type => belongs(type) && type != now).ToArray();
		var choices = types.Select(type => Become(shop, type)).ToArray();
		return new ContextAction(label, choices, icon, Cheapest(shop, types),
			() => shop != null && shop.CanConvert && shop.Type == now);
	}

	static ContextAction Become(Building_Normal_Service_Store shop, ShopType type)
	{
		int price = shop.PriceOf(type);
		string missing = shop.Missing(type);
		string benefit = BenefitOf(type, shop.SalesBonus);
		return new ContextAction(type.Name, menu =>
		{
			if (shop != null && shop.TryUpgrade(type, GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Not possible right now");
		}, detail: missing ?? DetailOf(price, benefit), closesMenu: false,
			availableWhen: () => shop != null && shop.Offers(type) && GameHandler.Instance.gamePoints >= price,
			icon: BuildingSign.Art(type.Sign))
			.AskFirst($"{type.Name}\n{benefit}\n{WorkTimes.Describe(type.WorkSeconds)} of work");
	}

	static string BenefitOf(ShopType type, int bonus) => type.Products switch
	{
		Goods.None => "Goods",
		Goods.Construction => "Tools",
		Goods.Haircuts => "Haircuts",
		Goods.Electronics => "Devices",
		Goods.Food => $"Food · {type.Price(Goods.Food, bonus):0.##}",
		Goods.Cars => $"Cars · {type.Price(Goods.Cars, bonus):0.##}",
		_ => $"Food {type.Price(Goods.Food, bonus):0.##} + cars"
	};

	static string DetailOf(int price, string benefit)
	{
		string tag = GameHandler.Instance.PriceTag(price);
		return GameHandler.Instance.Treasury.VaultsMissingFor(price) > 0 ? tag : $"{tag} · {benefit}";
	}

	static string Cheapest(Building_Normal_Service_Store shop, IEnumerable<ShopType> types)
	{
		var prices = types.Where(shop.Offers).Select(shop.PriceOf).DefaultIfEmpty().ToArray();
		return prices.Max() == 0 ? null : (prices.Min() < prices.Max() ? "From " : "") + GameHandler.Instance.PriceTag(prices.Min());
	}
}
