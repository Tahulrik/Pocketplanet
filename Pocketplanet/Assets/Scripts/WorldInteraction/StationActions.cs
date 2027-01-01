using Buildings;
using Citizens;
using UnityEngine;

internal static class StationActions
{
	const string Question = "Bigger building\nRange +{0:0}% · Health +{1}\n{2} of work, for good";

	public static ContextAction Upgrade(EmergencyStation station) =>
		station.IsUpgraded ? ModuleChoices(station) : CoreUpgrade(station);

	static ContextAction ModuleChoices(EmergencyStation station) => new("Upgrade", new[]
		{
			ModuleChoice(station, StationModule.Garage),
			ModuleChoice(station, StationModule.Helipad)
		}, ActionIcons.Upgrade, $"{StationFleet.ModuleCost} pt",
		() => station != null && station.CanAddModule && GameHandler.Instance.gamePoints >= StationFleet.ModuleCost);

	static ContextAction ModuleChoice(EmergencyStation station, StationModule module)
	{
		var offer = station.Offer(module);
		return new ContextAction(offer.Name, menu =>
		{
			if (station != null && station.TryAddModule(module, GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Upgrade unavailable");
		}, $"{StationFleet.ModuleCost} pt", closesMenu: false, icon: offer.Picture)
			.AskFirst($"{offer.Name}\n{offer.Benefit}\n{WorkTimes.Describe(WorkTimes.StationModule)} of work, for good");
	}

	static ContextAction CoreUpgrade(EmergencyStation station)
	{
		RangeView view = null;
		return new ContextAction("Upgrade", menu =>
		{
			if (station != null && station.TryUpgradeCore(GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Upgrade unavailable");
		}, GameHandler.Instance.PriceTag(StationCore.UpgradeCost), closesMenu: false, icon: ActionIcons.Upgrade,
			availableWhen: () => station != null && station.CanUpgradeCore && GameHandler.Instance.gamePoints >= StationCore.UpgradeCost)
			.AskFirst(string.Format(Question, GrowthPercent, StationCore.UpgradeHealth,
				WorkTimes.Describe(WorkTimes.StationCore)), open =>
			{
				if (open)
					view = ShowGrowth(station);
				else if (view != null)
					Object.Destroy(view.gameObject);
			});
	}

	public static string Describe(EmergencyStation station)
	{
		string progress = station.WorkProgress is { } done ? $"\nBuilding · {Mathf.FloorToInt(done * 100)}%" : "";
		string guests = station.Guests is { } stay
			? $"{(station is Building_PublicService_PoliceStation ? "Cells" : "Beds")} {stay.Count} / {stay.Places}" : "";
		return (guests + progress).TrimStart();
	}

	static float GrowthPercent => (StationCore.UpgradedRange / StationCore.StartingRange - 1f) * 100f;

	static RangeView ShowGrowth(EmergencyStation station)
	{
		if (Reach.Land == null)
			return null;
		var view = RangeView.Create();
		view.Show(Reach.ArcOf(station), station.ServiceRange, StationCore.UpgradedRange);
		return view;
	}
}
