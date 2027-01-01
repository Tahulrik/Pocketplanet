using Buildings;

internal static class LandmarkActions
{
	public static ContextAction Grow(GrowingLandmark landmark) => new ContextAction("Upgrade", menu =>
		{
			if (landmark != null && landmark.TryGrow(GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Upgrade unavailable");
		}, GameHandler.Instance.PriceTag(GrowingLandmark.GrowthPrice), closesMenu: false, icon: ActionIcons.Upgrade,
			availableWhen: () => landmark != null && landmark.CanGrow && GameHandler.Instance.gamePoints >= GrowingLandmark.GrowthPrice)
			.AskFirst($"Bigger building\nHealth +{GrowingLandmark.GrowthHealth}\n{WorkTimes.Describe(WorkTimes.LandmarkGrowth)} of work, for good");
}
