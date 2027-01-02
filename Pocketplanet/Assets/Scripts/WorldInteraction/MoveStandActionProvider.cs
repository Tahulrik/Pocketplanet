using System.Collections.Generic;
using Buildings;
using UnityEngine;

/// <summary>For the plot that waits for a building.</summary>
internal sealed class MoveStandActionProvider : IContextActionProvider
{
	public bool Handles(GameObject target) => target.TryGetComponent<MoveStand>(out _);

	public IEnumerable<ContextAction> ActionsFor(GameObject target)
	{
		var stand = target.GetComponent<MoveStand>();
		yield return new ContextAction("Building", _ => CameraRig.Controller.FocusOn(stand.Building.transform),
			icon: ActionIcons.Follow, availableWhen: () => stand != null && stand.Building != null);
		yield return new ContextAction("Info", menu => menu.ShowInfo(Describe(stand)), closesMenu: false, icon: ActionIcons.Info);
	}

	static string Describe(MoveStand stand) =>
		$"{SelectionNameplate.BuildingName(stand.Building)}\nMoves here · {WorkTimes.Left(stand.SecondsLeft)}";
}
