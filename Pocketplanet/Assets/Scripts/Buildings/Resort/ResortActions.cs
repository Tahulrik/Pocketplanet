using Buildings;
using PocketPlanet.Planet;

internal static class ResortActions
{
	public static ContextAction Upgrade(Resort resort)
	{
		var next = resort.Level.Next;
		return new ContextAction("Upgrade", new[]
		{
			new ContextAction(next.NameOf(resort.Kind), menu =>
			{
				if (resort != null && resort.Level.Next == next && resort.TryUpgrade(GameHandler.Instance))
					menu.Close();
				else
					menu.ShowInfo("Upgrade unavailable");
			}, $"{next.Guests - resort.Level.Guests} more guests · 2 rooms", closesMenu: false, icon: resort.PictureOf(next))
				.AskFirst($"{next.NameOf(resort.Kind)}\n{next.Guests - resort.Level.Guests} more guests · 2 rooms\n{WorkTimes.Describe(WorkTimes.ForResort(next))} of work, for good")
		}, ActionIcons.Upgrade, GameHandler.Instance.PriceTag(next.Price),
			() => resort != null && resort.CanUpgrade && GameHandler.Instance.gamePoints >= next.Price);
	}
}
