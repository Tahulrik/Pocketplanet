using System.Collections.Generic;
using System.Linq;
using Buildings;
using UnityEngine;

/// <summary>Raises a home one level on the plot it has, or gives it another look at the same level.</summary>
internal static class HomeActions
{
	const int LookPrice = 1;

	public static IEnumerable<ContextAction> For(Building_Normal_Residence home)
	{
		if (HomeCatalog.Above(home) is { } bigger)
			yield return Upgrade(home, bigger);
		if (HomeCatalog.Looks(home).Count > 1)
			yield return ChooseLook(home);
	}

	static ContextAction Upgrade(Building_Normal_Residence home, Building_Normal_Residence bigger)
	{
		int price = UpgradePrice.Today(bigger.buildingSize == BuildingSize.Large ? UpgradePrice.ThirdLevel : UpgradePrice.SecondLevel);
		return new ContextAction("Upgrade", menu => Build(menu, home, bigger, price), GameHandler.Instance.PriceTag(price),
			closesMenu: false, icon: BuildingIcons.BiggerHome, availableWhen: () => CanPay(home, price))
			.AskFirst($"{bigger.DisplayName}\nRoom for {bigger.MaxInhabitants} residents\n{TimeFor(home, bigger)}");
	}

	static ContextAction ChooseLook(Building_Normal_Residence home)
	{
		var now = home.Facade.sprite;
		var choices = HomeCatalog.Looks(home).Select((look, i) => (look, number: i + 1)).Where(choice => choice.look.Facade.sprite != now)
			.Select(choice => new ContextAction($"Look {choice.number}", menu => Build(menu, home, choice.look, LookPrice),
				closesMenu: false, icon: choice.look.Facade.sprite, availableWhen: () => CanPay(home, LookPrice))
				.AskFirst($"Another look\nThe home stays as big as it is\n{TimeFor(home, choice.look)}")).ToArray();
		return new ContextAction("Look", choices, BuildingIcons.Look, GameHandler.Instance.PriceTag(LookPrice), () => CanPay(home, LookPrice));
	}

	static bool CanPay(Building_Normal_Residence home, int price) =>
		home != null && home.CanRenovate && GameHandler.Instance.gamePoints >= price;

	static string TimeFor(Building_Normal_Residence home, Building_Normal_Residence plan) =>
		$"{WorkTimes.Describe(WorkTimes.ToRenovate(home.buildingSize, plan.buildingSize))} of work";

	static void Build(IContextMenu menu, Building_Normal_Residence home, Building_Normal_Residence plan, int price)
	{
		if (!CanPay(home, price) || !GameHandler.Instance.ConstructionHandler.UpgradeSelectedBuilding(home, plan.gameObject))
		{
			menu.ShowInfo("Not possible right now");
			return;
		}
		GameHandler.Instance.SpendGamePoint(price);
		menu.Close();
	}
}
