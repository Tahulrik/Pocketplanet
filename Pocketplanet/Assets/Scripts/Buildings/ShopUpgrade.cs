using System;
using System.Collections.Generic;
using System.Linq;

namespace Buildings
{
	[Flags]
	internal enum Goods { None = 0, Food = 1, Cars = 2, Construction = 4, Haircuts = 8, Electronics = 16 }

	internal sealed class ShopUpgrade
	{
		public static readonly ShopUpgrade Root = new("Store", Goods.None,
			new ShopUpgrade("Doughnuts", Goods.Food, "Donut"),
			new ShopUpgrade("Tool shop", Goods.Construction, "Hardware"),
			new ShopUpgrade("Barber", Goods.Haircuts, "Barber"),
			new ShopUpgrade("Electronics", Goods.Electronics, "Electric"),
			new ShopUpgrade("Market", Goods.Food,
				new ShopUpgrade("Supermarket", Goods.Food),
				new ShopUpgrade("Car plaza", Goods.Food | Goods.Cars)),
			new ShopUpgrade("Dealership", Goods.Cars,
				new ShopUpgrade("Auto mall", Goods.Cars),
				new ShopUpgrade("Car plaza", Goods.Cars | Goods.Food)));

		public string StorePrefab { get; }
		public bool IsTrade => StorePrefab != null;
		public string Name { get; }
		public Goods Products { get; }
		public ShopUpgrade Parent { get; private set; }
		public IReadOnlyList<ShopUpgrade> Choices { get; }
		const int TradeChange = 1;
		const float SecondsPerStep = 6f;
		public int Cost => IsTrade ? TradeChange : Depth == 1 ? UpgradePrice.SecondLevel : UpgradePrice.ThirdLevel;
		public float WorkSeconds => Depth * SecondsPerStep;
		public int Depth => Parent == null ? 0 : Parent.Depth + 1;
		/// <summary>Its names from below the root down. Two upgrades share the name Car plaza.</summary>
		public string Path => Parent == null ? "" : Parent.Path + "/" + Name;

		public static ShopUpgrade At(string path) => (path ?? "").Split('/', StringSplitOptions.RemoveEmptyEntries)
			.Aggregate(Root, (branch, name) => branch.Choices.FirstOrDefault(choice => choice.Name == name) ?? branch);

		bool Specialist => Parent != null && Parent.Products == Products;

		public bool LeadsTo(ShopUpgrade goal)
		{
			for (var step = goal; step != null; step = step.Parent)
				if (step == this)
					return true;
			return false;
		}

		public float Price(Goods product, int salesBonus) => BasePrice(product) * (1f + salesBonus / 100f);

		int BasePrice(Goods product)
		{
			if (product == Goods.Cars)
				return Specialist && Products == Goods.Cars ? 30 : 50;
			if (IsTrade || (Products & Goods.Food) == 0)
				return 4;
			return Specialist ? 2 : 3;
		}

		ShopUpgrade(string name, Goods products, string prefab)
			: this(name, products)
		{
			StorePrefab = "Buildings/Special/Building_Normal_Store_" + prefab;
		}

		ShopUpgrade(string name, Goods products, params ShopUpgrade[] choices)
		{
			Name = name;
			Products = products;
			Choices = choices;
			foreach (var choice in choices)
				choice.Parent = this;
		}
	}
}
