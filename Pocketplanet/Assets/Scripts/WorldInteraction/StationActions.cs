using Buildings;
using System.Collections.Generic;
using UnityEngine;

internal static class StationActions
{
	public static ContextAction Upgrade(EmergencyStation station)
	{
		if (station.Level == 1)
			return CoreUpgrade(station, "Upgrade");
		var choices = new List<ContextAction>();
		if (station.Level < LevelRules.Highest)
			choices.Add(CoreUpgrade(station, $"Level {station.Level + 1}"));
		foreach (var module in new[] { StationModule.Garage, StationModule.Helipad })
			if (station.HasPlaceFor(module))
				choices.Add(ModuleChoice(station, module));
		return new ContextAction("Upgrade", choices, ActionIcons.Upgrade, available: () => choices.Exists(choice => choice.IsAvailable));
	}

	static ContextAction ModuleChoice(EmergencyStation station, StationModule module)
	{
		var offer = station.Offer(module);
		return new ContextAction(offer.Name, menu =>
			{
				if (station != null && station.TryAddModule(module, GameHandler.Instance))
					menu.Close();
				else
					menu.ShowInfo("Upgrade unavailable");
			}, UpgradePrice.Label(StationFleet.ModuleCost), closesMenu: false, icon: offer.Picture,
			availableWhen: () => station != null && station.CanAddModule(module) && UpgradePrice.CanPay(GameHandler.Instance, StationFleet.ModuleCost))
			.AskFirst($"{offer.Name}\n{offer.Benefit}\n{WorkTimes.Describe(WorkTimes.StationModule)} of work, for good");
	}

	static ContextAction CoreUpgrade(EmergencyStation station, string label)
	{
		int next = station.Level + 1;
		int price = LevelRules.PriceOf(next);
		return new ContextAction(label, menu =>
			{
				if (station != null && station.TryUpgradeCore(GameHandler.Instance))
					menu.Close();
				else
					menu.ShowInfo("Upgrade unavailable");
			}, UpgradePrice.Label(price), closesMenu: false, icon: ActionIcons.Upgrade,
				availableWhen: () => station != null && station.CanUpgradeCore && UpgradePrice.CanPay(GameHandler.Instance, price))
			.AskFirst($"Level {next} · Room for {(next < LevelRules.HelipadLevel ? "garages" : "a helipad")}\n"
				+ $"On foot +{GrowthPercent(station.Level):0}% · Health +{LevelRules.HealthPerLevel}\n{Citizens.Jobs.StaffReport.Promise(station, next)}"
				+ $"{WorkTimes.Describe(LevelRules.SecondsFor(next))} of work, for good", open =>
				SelectedRange.Preview(open ? station : null, station.NextReach));
	}

	public static string Describe(EmergencyStation station)
	{
		string progress = station.WorkProgress is { } done ? $"\nBuilding · {Mathf.FloorToInt(done * 100)}%" : "";
		string guests = station.Guests is { } stay
			? $"{(station is Building_PublicService_PoliceStation ? "Cells" : "Beds")} {stay.Count} / {stay.Places}" : "";
		string operations = station is Building_PublicService_PoliceStation police
			? police.SpecialOperations ? "\nSpecial operations unlocked" : "\nDispatch level 3 unlocks special operations"
			: "";
		return (guests + progress + operations).TrimStart();
	}

	static float GrowthPercent(int level) =>
		(LevelRules.At(LevelRules.StationRange, level + 1) / LevelRules.At(LevelRules.StationRange, level) - 1f) * 100f;
}
