using System.Collections.Generic;
using Citizens;
using UnityEngine;

namespace Buildings
{
	/// <summary>A building that makes goods for the shops in its range.</summary>
	internal interface IGoodsSource
	{
		/// <summary>Whether a shop that stands here gets these goods. None stands for a general store, which takes any.</summary>
		bool SuppliesAt(float arc, Goods goods);
	}

	/// <summary>Whether a shop has everything it sells. Without a factory for each of its goods it stays closed.</summary>
	internal static class GoodsSupply
	{
		static readonly List<IGoodsSource> sources = new();

		/// <summary>Off means every shop has its goods without a factory.</summary>
		internal static bool Required { get; set; } = true;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		static void Reset() => Required = true;

		internal static void Register(IGoodsSource source) => sources.Add(source);
		internal static void Unregister(IGoodsSource source) => sources.Remove(source);

		internal static bool Covers(Building_Normal_Service shop) =>
			!Required || !shop.IsShop || Reach.Land == null || CoversAt(Reach.ArcOf(shop), shop.Products);

		/// <summary>Whether a shop at this place would get all of these goods.</summary>
		internal static bool CoversAt(float arc, Goods products)
		{
			if (!Required)
				return true;
			if (products == Goods.None)
				return SuppliesAt(arc, products);
			for (int goods = 1; goods <= (int)products; goods <<= 1)
				if (((int)products & goods) != 0 && !SuppliesAt(arc, (Goods)goods))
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
	}
}
