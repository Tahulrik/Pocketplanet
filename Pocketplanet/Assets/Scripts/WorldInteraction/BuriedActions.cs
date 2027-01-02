using System;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>What the menus of all buried buildings have in common.</summary>
static class BuriedActions
{
	const int RepairCost = 1;

	internal static ContextAction Repair(BuriedBuilding room, int price)
	{
		bool standing = !room.HasCollapsed;
		int cost = standing ? RepairCost : price;
		return Buy(standing ? "Repair" : "Rebuild", PointSign.Amount(cost), cost, ActionIcons.Repair,
			() => room != null && room.HasCollapsed != standing && (standing ? room.Repair() : room.Rebuild()), upgrade: false);
	}

	/// <summary>The next level, after a question.</summary>
	internal static ContextAction Grow(BuriedBuilding room, string label, Func<float, ArcRange?> nextReach = null)
	{
		int next = room.Level + 1;
		int price = BuriedRules.PriceOf(next);
		return new ContextAction(label, menu =>
			{
				if (room != null && CanPay(price) && room.Grow())
				{
					UpgradePrice.Pay(GameHandler.Instance, price);
					menu.Close();
				}
				else
					menu.ShowInfo("Upgrade unavailable");
			}, UpgradePrice.Label(price), closesMenu: false, icon: ActionIcons.Upgrade,
				availableWhen: () => room != null && room.CanGrow && CanPay(price))
			.AskFirst($"Level {next}\n{room.NextBenefit}\nHealth +{LevelRules.HealthPerLevel}\n"
				+ $"{WorkTimes.Describe(LevelRules.SecondsFor(next))} of work, for good", open =>
				SelectedRange.Preview(open && nextReach != null ? room : null, nextReach));
	}

	internal static ContextAction Info(BuriedBuilding room, Func<string> describe) =>
		new ContextAction("Info", menu => menu.ShowInfo(room.IsUnderConstruction
			? $"Under construction\n{room.Progress * 100:0}% complete · {WorkTimes.Left(room.SecondsLeft)}" : describe()), closesMenu: false, icon: ActionIcons.Info);

	internal static ContextAction Demolish(Action remove) => new ContextAction("Demolish", new[]
	{
		new ContextAction("Cancel", _ => { }, closesMenu: false),
		new ContextAction("Confirm", _ => remove())
	}, ActionIcons.Demolish);

	internal static ContextAction Buy(string label, string benefit, int cost, Sprite icon, Func<bool> purchase,
		Func<bool> offered = null, bool upgrade = true) =>
		new ContextAction(label, _ =>
		{
			if (!CanPay(cost, upgrade) || !purchase())
				return;
			if (upgrade)
				UpgradePrice.Pay(GameHandler.Instance, cost);
			else
				GameHandler.Instance.SpendGamePoint(cost);
		}, benefit ?? UpgradePrice.Label(cost), closesMenu: false, icon: icon, availableWhen: () => CanPay(cost, upgrade) && (offered == null || offered()));

	internal static bool CanPay(int cost, bool upgrade = true) => upgrade ? UpgradePrice.CanPay(GameHandler.Instance, cost) : GameHandler.Instance.gamePoints >= cost;
}
