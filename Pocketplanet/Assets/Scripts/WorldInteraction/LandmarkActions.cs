using Buildings;
using UnityEngine;

internal static class LandmarkActions
{
	public static ContextAction Grow(Building building, IGrows plan)
	{
		var growth = plan.Growth;
		int next = growth.Level + 1;
		string health = building.TakesDamage ? $"Health +{LevelRules.HealthPerLevel}\n" : "";
		int price = growth.NextPrice;
		return new ContextAction("Upgrade", menu =>
			{
				if (building != null && growth.TryGrow(GameHandler.Instance))
					menu.Close();
				else
					menu.ShowInfo("Upgrade unavailable");
			}, GameHandler.Instance.PriceTag(price), closesMenu: false, icon: ActionIcons.Upgrade,
				availableWhen: () => building != null && growth.CanGrow && GameHandler.Instance.gamePoints >= price)
			.AskFirst($"Level {next}\n{plan.NextBenefit}\n{Citizens.Jobs.StaffReport.Promise(building, next)}{health}"
				+ $"{WorkTimes.Describe(LevelRules.SecondsFor(next))} of work, for good", open =>
				SelectedRange.Preview(open ? building : null, plan.NextReach));
	}
}
