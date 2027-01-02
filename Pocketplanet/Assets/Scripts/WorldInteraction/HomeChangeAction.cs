using Citizens;

/// <summary>Lets the player choose where a citizen lives.</summary>
internal static class HomeChangeAction
{
	public static ContextAction For(Citizen_Civilian resident, IPersonScreen screen) =>
		new ContextAction("Home", _ => screen.Pick(new HomeChoice(resident)), icon: ActionIcons.Home);
}
