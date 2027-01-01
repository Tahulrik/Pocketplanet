using Buildings;

internal static class LandmarkActions
{
	public static ContextAction Grow(GrowingLandmark landmark)
	{
		int next = landmark.Level + 1;
		int price = LevelRules.PriceOf(next);
		return new ContextAction("Upgrade", menu =>
			{
				if (landmark != null && landmark.TryGrow(GameHandler.Instance))
					menu.Close();
				else
					menu.ShowInfo("Upgrade unavailable");
			}, GameHandler.Instance.PriceTag(price), closesMenu: false, icon: ActionIcons.Upgrade,
				availableWhen: () => landmark != null && landmark.CanGrow && GameHandler.Instance.gamePoints >= price)
			.AskFirst($"Level {next}\n{landmark.NextBenefit}\nHealth +{LevelRules.HealthPerLevel}\n"
				+ $"{WorkTimes.Describe(LevelRules.SecondsFor(next))} of work, for good", open =>
				SelectedRange.Preview(open ? landmark : null, landmark.NextReach));
	}
}
