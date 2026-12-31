using System.Collections.Generic;
using UnityEngine;

sealed class TunnelActionProvider : IContextActionProvider
{
	public bool Handles(GameObject target) => target.TryGetComponent<Tunnel>(out _);

	public IEnumerable<ContextAction> ActionsFor(GameObject target)
	{
		var tunnel = target.GetComponent<Tunnel>();
		yield return new ContextAction(tunnel.Passage.Open ? "Seal" : "Reopen", _ => tunnel.Toggle(),
			closesMenu: false, icon: DistrictArt.Tile(9));
		yield return new ContextAction("Info", menu => menu.ShowInfo(tunnel.Passage.Open
			? "Open for evacuation" : "Sealed\nNobody new comes through"), closesMenu: false, icon: ActionIcons.Info);
	}
}
