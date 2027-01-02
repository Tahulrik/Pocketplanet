using UnityEngine;

namespace Buildings
{
	/// <summary>Turns a house into another one where it stands, so everyone who lives there stays.</summary>
	internal static class HouseFront
	{
		public static void Become(Building_Normal_Residence house, Building_Normal_Residence plan)
		{
			house.ResetFacadeEffects();
			house.Facade.sprite = plan.Facade.sprite;
			var picture = house.Facade.sprite.bounds;
			foreach (var box in house.GetComponentsInChildren<BoxCollider2D>())
			{
				box.size = picture.size;
				box.offset = picture.center;
			}
			house.GetComponent<Animator>().runtimeAnimatorController = plan.GetComponent<Animator>().runtimeAnimatorController;
			bool isOtherLevel = house.buildingSize != plan.buildingSize;
			house.buildingSize = plan.buildingSize;
			// A tower of before there were plots can still be on its way, on a plot that was made wider for it.
			BuildingPlot.Pin(house, PlotRules.SizeOf(plan));
			house.Rooms.GrowTo(PlotRules.For(house).RoomsFor(house.buildingSize));
			house.MaxInhabitants = plan.MaxInhabitants;
			// A saved house is found again by the name of its prefab.
			house.name = plan.name;
			if (isOtherLevel)
				house.Renew(plan.MaxHealth);
			BuildingLife.RefitRoof(house);
		}

		/// <summary>The bigger of the two, which the scaffolding has to cover.</summary>
		public static Sprite Bigger(Building house, Building plan)
		{
			var now = house.Facade.sprite;
			var later = plan.Facade.sprite;
			return later.bounds.size.y > now.bounds.size.y ? later : now;
		}
	}
}
