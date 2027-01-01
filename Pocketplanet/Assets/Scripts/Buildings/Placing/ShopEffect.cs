using System.Collections.Generic;
using Citizens;

namespace Buildings
{
	/// <summary>A shop pleases the homes and workplaces in its range with each kind of goods that is new there, and food keeps homes from going hungry.</summary>
	internal sealed class ShopEffect : IEffectRule
	{
		const string Food = "Food";
		const string NoFood = "No food shop";

		public void OnOthers(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is not Building_Normal_Service { IsShop: true } shop)
				return;
			foreach (var building in city)
			{
				float arc = Reach.ArcOf(building);
				if (!HasPeople(building) || !shop.ServesFrom(candidate.Arc, arc))
					continue;
				int before = ShopAppeal.KindsAt(arc, shop);
				int after = before | shop.Kinds;
				if (ShopAppeal.Bonus(after) - ShopAppeal.Bonus(before) is var gained and > 0)
					found.Add(HappinessEffect.Change(building, gained));
				if (building is Building_Normal_Residence && ShopAppeal.HasFood(after) && !ShopAppeal.HasFood(before))
					found.Add(new BuildingEffect(building, EffectKind.Food, Food, true, NoFood));
			}
		}

		public void OnItself(Candidate candidate, IReadOnlyList<Building> city, List<BuildingEffect> found)
		{
			if (candidate.Building is Building_Normal_Residence && !ShopAppeal.HasFood(ShopAppeal.KindsAt(candidate.Arc)))
				found.Add(new BuildingEffect(null, EffectKind.Food, NoFood, false));
		}

		static bool HasPeople(Building building) => building is Building_Normal_Residence || building.Posts > 0;
	}
}
