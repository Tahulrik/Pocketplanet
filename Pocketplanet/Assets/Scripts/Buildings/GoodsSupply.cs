using System.Collections.Generic;

namespace Buildings
{
	/// <summary>A building that makes goods for the shops in its range.</summary>
	internal interface IGoodsSource
	{
		Goods Product { get; }
		bool Supplies(Building_Normal_Service shop, Goods goods);
		/// <summary>The same for a shop that would stand here.</summary>
		bool SuppliesAt(float arc, Goods goods);
	}

	/// <summary>Whether a shop has everything it sells. Goods nobody makes need no factory yet, unless all of them are required.</summary>
	internal static class GoodsSupply
	{
		static readonly List<IGoodsSource> sources = new();

		internal static bool Required { get; set; }

		internal static void Register(IGoodsSource source) => sources.Add(source);
		internal static void Unregister(IGoodsSource source) => sources.Remove(source);

		internal static bool Covers(Building_Normal_Service shop)
		{
			for (int goods = 1; goods <= (int)shop.Products; goods <<= 1)
				if (((int)shop.Products & goods) != 0 && NeedsFactory((Goods)goods) && !IsSupplied(shop, (Goods)goods))
					return false;
			return true;
		}

		/// <summary>Whether a shop at this place would get all of these goods.</summary>
		internal static bool CoversAt(float arc, Goods products)
		{
			for (int goods = 1; goods <= (int)products; goods <<= 1)
				if (((int)products & goods) != 0 && NeedsFactory((Goods)goods) && !SuppliesAt(arc, (Goods)goods))
					return false;
			return true;
		}

		/// <summary>Whether any source but this one brings them there.</summary>
		internal static bool SuppliesAt(float arc, Goods goods, IGoodsSource except = null)
		{
			foreach (var source in sources)
				if (source != except && source.SuppliesAt(arc, goods))
					return true;
			return false;
		}

		static bool NeedsFactory(Goods goods)
		{
			if (Required)
				return true;
			foreach (var source in sources)
				if ((source.Product & goods) != 0)
					return true;
			return false;
		}

		static bool IsSupplied(Building_Normal_Service shop, Goods goods)
		{
			foreach (var source in sources)
				if (source.Supplies(shop, goods))
					return true;
			return false;
		}
	}
}
