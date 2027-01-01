using Buildings;
using UnityEngine;

namespace Citizens
{
	/// <summary>Where somebody spends their days: at home and where they work or last worked. Shops only count near there.</summary>
	internal readonly struct DailyPlaces
	{
		readonly float home;
		readonly float work;

		DailyPlaces(float home, float work)
		{
			this.home = home;
			this.work = work;
		}

		public static DailyPlaces Of(Citizen_Civilian person)
		{
			Component home = person.HomeBuilding;
			Component work = person.LastWorkplace;
			if (home == null)
				home = work != null ? work : person;
			if (work == null)
				work = home;
			return new DailyPlaces(Reach.ArcOf(home), Reach.ArcOf(work));
		}

		public bool AreServedBy(Building_Normal_Service shop) => shop.Serves(home) || shop.Serves(work);

		public bool HaveFood => ShopAppeal.HasFood(ShopKinds);

		public int ShopKinds => home == work ? ShopAppeal.KindsAt(home) : ShopAppeal.KindsAt(home) | ShopAppeal.KindsAt(work);

		public int ShopBonus => home == work ? BonusAt(home) : Mathf.Max(BonusAt(home), BonusAt(work));

		static int BonusAt(float arc) => ShopAppeal.Bonus(ShopAppeal.KindsAt(arc));
	}
}
