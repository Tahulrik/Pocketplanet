namespace Buildings
{
	/// <summary>How happy shops make the people near them. Every kind of shop counts once, however many there are.</summary>
	internal static class ShopAppeal
	{
		public const int PerKind = 5;
		public const int Most = 20;
		/// <summary>A shop goes on pleasing people this long while its worker is away for a meal or still on the way.</summary>
		public const float UnattendedSeconds = Citizens.Jobs.JobRules.UnattendedSeconds;
		const int GeneralStore = 1 << 30;

		/// <summary>One bit for each kind of goods. A general store sells none of them and is a kind of its own.</summary>
		public static int KindsOf(Goods products) => products == Goods.None ? GeneralStore : (int)products;

		public static bool HasFood(int kinds) => (kinds & (int)Goods.Food) != 0;

		public static int Bonus(int kinds)
		{
			int bonus = 0;
			for (; kinds != 0 && bonus < Most; kinds &= kinds - 1)
				bonus += PerKind;
			return bonus;
		}

		/// <summary>The kinds that functioning shops bring to a place.</summary>
		public static int KindsAt(float arc, Building_Normal_Service except = null)
		{
			int kinds = 0;
			if (GameHandler.Instance == null)
				return kinds;
			var services = GameHandler.Instance.Finances.Services;
			for (int i = 0; i < services.Count; i++)
			{
				var shop = services[i];
				if (shop != null && shop != except && (shop.Kinds & ~kinds) != 0 && shop.Serves(arc) && shop.IsInService)
					kinds |= shop.Kinds;
			}
			return kinds;
		}
	}
}
