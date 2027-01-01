using System;
using Buildings;
using UnityEngine;

/// <summary>What the menus of all buried buildings have in common.</summary>
static class BuriedActions
{
	const int RepairCost = 1;

	internal static ContextAction Repair(BuriedBuilding room, int price)
	{
		bool standing = !room.HasCollapsed;
		return Buy(standing ? "Repair" : "Rebuild", null, standing ? RepairCost : price, ActionIcons.Repair,
			() => room != null && room.HasCollapsed != standing && (standing ? room.Repair() : room.Rebuild()));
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
		Func<bool> offered = null) =>
		new ContextAction(label, _ =>
		{
			if (CanPay(cost) && purchase())
				GameHandler.Instance.SpendGamePoint(cost);
		}, benefit ?? $"{cost} pt", closesMenu: false, icon: icon, availableWhen: () => CanPay(cost) && (offered == null || offered()));

	internal static bool CanPay(int cost) => GameHandler.Instance.gamePoints >= cost;
}
