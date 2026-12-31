using Buildings;
using UnityEngine;

internal static class BridgeActions
{
	public static ContextAction Walkway(Bridge bridge) =>
		new ContextAction("Upgrade", new[]
		{
			new ContextAction("Walkway", menu =>
			{
				if (bridge != null && bridge.TryAddWalkway(GameHandler.Instance))
					menu.Close();
				else
					menu.ShowInfo("Upgrade unavailable");
			}, "People can cross", closesMenu: false, icon: ActionIcons.Upgrade)
				.AskFirst($"Walkway\nPeople can cross on foot\n{UpgradeWork.SecondsFor(Bridge.WalkwayCost):0} seconds of work, for good")
		}, ActionIcons.Upgrade, $"{Bridge.WalkwayCost} pt",
			() => bridge != null && bridge.CanAddWalkway && GameHandler.Instance.gamePoints >= Bridge.WalkwayCost);

	public static string Describe(Bridge bridge) =>
		$"{BridgeKinds.NameOf(bridge.Kind)} · {bridge.Span:0.0} long\n{Users(bridge)}";

	static string Users(Bridge bridge) =>
		bridge.HasWalkway ? "For vehicles and people on foot"
		: bridge.IsAddingWalkway ? $"Walkway {Mathf.FloorToInt(bridge.WalkwayProgress * 100f)}%"
		: "For vehicles only";
}
