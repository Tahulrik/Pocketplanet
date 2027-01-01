using Buildings;
using Citizens;

/// <summary>What the info texts say about the shops around a home and about what a shop does for the people around it.</summary>
internal static class ShopReport
{
	public static string Of(Building_Normal_Residence home)
	{
		if (Reach.Land == null)
			return "";
		int kinds = ShopAppeal.KindsAt(Reach.ArcOf(home));
		string food = ShopAppeal.HasFood(kinds) ? "" : " · No open food shop";
		return kinds == 0 ? "\nNo open shops in range" : $"\nShops: Happiness +{ShopAppeal.Bonus(kinds)}{food}";
	}

	public static string Of(Building_Normal_Service shop) =>
		shop.IsShop ? $"\nStock {shop.Stock.Count} / {shop.StockLimit}" : "";

	public static string Appeal(Building_Normal_Service_Store shop) =>
		shop.IsInService ? $" · Happiness +{ShopAppeal.Bonus(shop.Kinds)} in range" : "";

	public static string Meals(Citizen_Civilian person) => !person.Needs.Hungry ? "Fed"
		: Reach.Land == null || DailyPlaces.Of(person).HaveFood ? "Hungry" : "Hungry, no open food shop in range";
}
