using System.Collections.Generic;
using Citizens;

namespace Buildings
{
	/// <summary>Shops earn more with deliveries from a factory. Once any factory makes their goods, a shop that gets none has to close.</summary>
	internal sealed class GoodsEffect : IEffectRule
	{
		const string NoGoods = "No goods";
		readonly List<Building_Normal_Service> inReach = new();
		readonly List<Building_Normal_Service> leftOut = new();

		public void OnOthers(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is not Factory factory)
				return;
			FindShops(factory, candidate.Arc, city);
			for (int i = 0; i < inReach.Count; i++)
				if (!HasOtherSource(inReach[i], factory))
				{
					if (i < factory.MostCustomers)
						found.Add(new BuildingEffect(inReach[i], EffectKind.Goods, $"Income +{factory.StockBonus}%", true));
					else if (!GoodsSupply.Covers(inReach[i]))
						found.Add(new BuildingEffect(inReach[i], EffectKind.Goods, "Gets goods", true));
				}
			foreach (var shop in leftOut)
				found.Add(new BuildingEffect(shop, EffectKind.Goods, NoGoods, false));
		}

		public void OnItself(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is Building_Normal_Service shop && !GoodsSupply.CoversAt(candidate.Arc, shop.Products))
				found.Add(new BuildingEffect(null, EffectKind.Goods, NoGoods, false));
			if (candidate.Building is not Factory factory)
				return;
			// They may stand on the other side of the planet, so the factory tells it too.
			FindShops(factory, candidate.Arc, city);
			if (leftOut.Count > 0)
				found.Add(new BuildingEffect(null, EffectKind.Goods, $"{NoGoods} for {leftOut.Count} {(leftOut.Count == 1 ? "shop" : "shops")}", false));
		}

		// The nearest come first, as the vans only serve a few. A shop that is closed already has nothing to lose.
		void FindShops(Factory factory, float arc, IReadOnlyList<Building> city)
		{
			inReach.Clear();
			leftOut.Clear();
			foreach (var building in city)
				if (building is Building_Normal_Service shop && (shop.Products & factory.Product) != 0)
				{
					if (factory.WouldReach(Reach.ArcOf(shop), arc))
						inReach.Add(shop);
					else if (!HasOtherSource(shop, factory) && GoodsSupply.Covers(shop))
						leftOut.Add(shop);
				}
			inReach.Sort((a, b) => Drive(arc, a).CompareTo(Drive(arc, b)));
		}

		static float Drive(float arc, Building_Normal_Service shop) => Reach.Roads.Walk(arc, Reach.ArcOf(shop));

		static bool HasOtherSource(Building_Normal_Service shop, Factory factory) =>
			GoodsSupply.SuppliesAt(Reach.ArcOf(shop), factory.Product, factory);
	}
}
