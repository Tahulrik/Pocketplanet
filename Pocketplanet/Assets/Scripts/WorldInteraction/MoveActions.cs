using Buildings;

internal static class MoveActions
{
	public static ContextAction For(Building building) =>
		new ContextAction("Move", _ => MoveSpotPicker.Open(building), GameHandler.Instance.PriceTag(MoveRules.Price),
			icon: ActionIcons.Move,
			availableWhen: () => building != null && building.CanMove && GameHandler.Instance.gamePoints >= MoveRules.Price);
}
