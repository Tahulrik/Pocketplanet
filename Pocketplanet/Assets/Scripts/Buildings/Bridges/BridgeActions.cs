using System.Collections.Generic;
using System.Linq;
using Buildings;

internal static class BridgeActions
{
	public static ContextAction Upgrade(Bridge bridge)
	{
		var upgrades = BridgeKinds.All.Select(BridgeUpgrade.To).Prepend(BridgeUpgrade.Walkway).Where(upgrade => !bridge.Has(upgrade)).ToList();
		List<ContextAction> choices = upgrades.ConvertAll(upgrade => Choice(bridge, upgrade));
		return new ContextAction("Upgrade", choices, ActionIcons.Upgrade, GodMode.Enabled ? "Free" : $"From {PointSign.Amount(upgrades.Min(upgrade => upgrade.Cost))}",
			() => bridge != null && choices.Any(choice => choice.IsAvailable));
	}

	public static string Describe(Bridge bridge) =>
		$"{BridgeKinds.NameOf(bridge.Kind)} · {bridge.Span:0.0} long\n{Users(bridge)}"
		+ (bridge.IsUpgrading ? "\n" + bridge.WorkReport : "");

	static string Users(Bridge bridge) => bridge.IsBroken ? "Nobody can cross until it is repaired"
		: bridge.HasWalkway ? "For vehicles and people on foot" : "For vehicles only";

	static ContextAction Choice(Bridge bridge, BridgeUpgrade upgrade) =>
		new ContextAction(upgrade.ShortName, menu =>
		{
			if (bridge != null && bridge.TryUpgrade(upgrade, GameHandler.Instance))
				menu.Close();
			else
				menu.ShowInfo("Upgrade unavailable");
		}, UpgradePrice.Label(upgrade.Cost), closesMenu: false, icon: upgrade.Look is { } look ? BridgeArt.Icon(look) : ActionIcons.Upgrade,
			availableWhen: () => bridge != null && bridge.CanUpgrade && UpgradePrice.CanPay(GameHandler.Instance, upgrade.Cost))
			.AskFirst(Question(upgrade), isOpen =>
			{
				if (bridge != null)
					bridge.Preview(isOpen ? upgrade.Look : null);
			});

	static string Question(BridgeUpgrade upgrade) =>
		$"{upgrade.Name}\n{(upgrade.Look.HasValue ? "Only the look changes" : "People can cross on foot, for good")}\n{WorkTimes.Describe(upgrade.Seconds)} of work";
}
