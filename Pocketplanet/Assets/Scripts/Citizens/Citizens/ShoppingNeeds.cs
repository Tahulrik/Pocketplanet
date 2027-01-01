using Buildings;
using Citizens.Actions;
using UnityEngine;

namespace Citizens
{
	public sealed partial class ShoppingNeeds
	{
		const float OverseasAppeal = .2f;
		float nextMeal;
		public bool Hungry => Time.time >= nextMeal;
		internal float HungryFor => Time.time - nextMeal;
		public bool OwnsCar { get; private set; }

		internal void Start() => nextMeal = Time.time + Random.Range(40f, 60f);

		internal bool CanEat(Citizen_Civilian person) => Hungry && Destination(person, Goods.Food) != null;

		internal BuyFromStore Errand(Citizen_Civilian person)
		{
			if (Hungry && Destination(person, Goods.Food) is { } food)
				return new BuyFromStore(person, food, Goods.Food);
			if (!OwnsCar && Destination(person, Goods.Cars) is { } dealer)
				return new BuyFromStore(person, dealer, Goods.Cars);
			return null;
		}

		internal static Building_Normal_Service Destination(Citizen_Civilian person, Goods product)
		{
			if (Reach.Land == null)
				return null;
			Building_Normal_Service selected = null;
			float appeal = 0;
			var services = GameHandler.Instance.Finances.Services;
			var places = DailyPlaces.Of(person);
			for (int i = 0; i < services.Count; i++)
			{
				var shop = services[i];
				if (shop == null || !places.AreServedBy(shop))
					continue;
				if (person.Job is { AtWork: true } job && job.Place == shop)
					continue;
				if ((product != Goods.None && !CanBuy(person, shop, product)) || !shop.Trading || !Reach.CanReach(person, shop))
					continue;
				bool near = Reach.SameLand(person, shop) || Reach.ByCar(person, shop);
				if (!near && person.Job is { Place: { IsVital: true } })
					continue;
				float own = near ? 1 : OverseasAppeal;
				appeal += own;
				if (selected == null || Random.value * appeal < own)
					selected = shop;
			}
			return selected;
		}

		internal static Building_Normal_Service_Bank Bank(CitizenBehaviour person)
		{
			foreach (var service in GameHandler.Instance.Finances.Services)
				if (service is Building_Normal_Service_Bank bank && bank != null && bank.Trading && Reach.CanReach(person, bank))
					return bank;
			return null;
		}

		static float Price(Building_Normal_Service shop, Goods product, int salesBonus) =>
			((shop as Building_Normal_Service_Store)?.Type ?? ShopType.Doughnuts).Price(product, salesBonus);

		// Delivered goods earn a shop more, but never make it too expensive for somebody.
		static float LowestPrice(Building_Normal_Service shop, Goods product) =>
			Price(shop, product, shop.SalesBonus - shop.Stock.BonusAt(Time.time));

		static bool CanBuy(Citizen_Civilian person, Building_Normal_Service shop, Goods product) =>
			(shop.Products & product) != 0 && person.stats.MoneyAmount >= LowestPrice(shop, product);

		internal static void Checkout(Citizen_Civilian person, Building_Normal_Service shop, Goods product)
		{
			var needs = person.Needs;
			if (!shop.Trading || !CanBuy(person, shop, product))
				return;
			if (product == Goods.Food && needs.Hungry)
				needs.nextMeal = Time.time + 120f;
			else if (product == Goods.Cars && !needs.OwnsCar)
				needs.OwnsCar = true;
			else
				return;
			float price = Mathf.Min(Price(shop, product, shop.SalesBonus), person.stats.MoneyAmount);
			person.stats.MoneyAmount -= price;
			shop.moneyAmount += price;
		}
	}
}
