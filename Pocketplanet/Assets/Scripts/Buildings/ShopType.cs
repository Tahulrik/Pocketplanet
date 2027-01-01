using System.Collections.Generic;
using System.Linq;

namespace Buildings
{
	/// <summary>What a shop can be. It can change as often as the player likes, once the needs of the new type are met.</summary>
	internal sealed class ShopType
	{
		const int ChangePrice = 1;
		const int UsualFoodPrice = 4;
		const int UsualCarPrice = 50;

		public static readonly ShopType General = new("General store", "Store", 1, Goods.None);
		public static readonly ShopType Doughnuts = new("Doughnuts", "Bakery", 1, Goods.Food);
		public static readonly ShopType Tools = new("Tool shop", "Hardware", 1, Goods.Construction);
		public static readonly ShopType Barber = new("Barber", "Barber", 1, Goods.Haircuts);
		public static readonly ShopType Electronics = new("Electronics", "Electric", 1, Goods.Electronics);
		public static readonly ShopType Market = new("Market", "Market", 2, Goods.Food) { foodPrice = 3 };
		public static readonly ShopType Dealership = new("Dealership", "Dealership", 2, Goods.Cars) { LeastPlot = PlotSize.Medium };
		public static readonly ShopType Supermarket = new("Supermarket", "Supermarket", 3, Goods.Food, Market)
			{ LeastPlot = PlotSize.Wide, foodPrice = 2 };
		public static readonly ShopType AutoMall = new("Auto mall", "Auto mall", 3, Goods.Cars, Dealership)
			{ LeastPlot = PlotSize.Wide, carPrice = 30 };
		public static readonly ShopType CarPlaza = new("Car plaza", "Car plaza", 3, Goods.Food | Goods.Cars, Market, Dealership)
			{ LeastPlot = PlotSize.Wide, foodPrice = 3 };

		public static readonly IReadOnlyList<ShopType> All = new[]
			{ General, Doughnuts, Tools, Barber, Electronics, Market, Dealership, Supermarket, AutoMall, CarPlaza };

		readonly IReadOnlyList<ShopType> steps;
		int foodPrice = UsualFoodPrice;
		int carPrice = UsualCarPrice;

		ShopType(string name, string sign, int level, Goods products, params ShopType[] steps)
		{
			Name = name;
			Sign = sign;
			Level = level;
			Products = products;
			this.steps = steps;
		}

		/// <summary>Also its name in a save and in the files of its fronts, so it never changes.</summary>
		public string Name { get; }
		public string Sign { get; }
		public int Level { get; }
		public Goods Products { get; }
		public PlotSize LeastPlot { get; private set; }
		public float WorkSeconds => WorkTimes.ForShopStep(Level - 1);

		public static ShopType Named(string name) => All.FirstOrDefault(type => type.Name == name);
		public static ShopType Selling(Goods trade) => All.First(type => type.Level == 1 && type.Products == trade);

		public int PriceAfter(IReadOnlyCollection<ShopType> had) => Level == 1 || had.Contains(this) ? ChangePrice
			: UpgradePrice.Today(Level == 2 ? UpgradePrice.SecondLevel : UpgradePrice.ThirdLevel);

		public bool IsOpenTo(PlotSize plot, IReadOnlyCollection<ShopType> had) =>
			had.Contains(this) || plot >= LeastPlot && (steps.Count == 0 || steps.Any(had.Contains));

		/// <summary>What keeps a shop from becoming this, or null. What it has been before it can always be again.</summary>
		public string Missing(PlotSize plot, IReadOnlyCollection<ShopType> had)
		{
			if (IsOpenTo(plot, had))
				return null;
			if (plot < LeastPlot)
				return LeastPlot == PlotSize.Wide ? "Wide plot only" : "Medium or wide";
			return steps.Count == 1 ? $"{steps[0].Name} first" : "Level 2 first";
		}

		public float Price(Goods product, int salesBonus) =>
			(product == Goods.Cars ? carPrice : foodPrice) * (1f + salesBonus / 100f);
	}
}
