using System.Collections.Generic;
using UnityEngine;

sealed class TrainActionProvider : IContextActionProvider
{
	public bool Handles(GameObject target) => target.TryGetComponent<Train>(out _);

	public IEnumerable<ContextAction> ActionsFor(GameObject target)
	{
		var train = target.GetComponent<Train>();
		yield return new ContextAction("Follow", _ => CameraRig.Controller.Follow(target.transform), icon: ActionIcons.Follow);
		yield return new ContextAction("Info", menu => menu.ShowInfo(train.Describe()), closesMenu: false, icon: ActionIcons.Info);
	}
}
