using UnityEngine;

internal static class InsideAction
{
	public static ContextAction For(GameObject target) =>
		new ContextAction("Inside", menu =>
		{
			if (CityInterior.Open(target))
				menu.Close();
			else
				menu.ShowInfo("Building unavailable");
		}, closesMenu: false, icon: ActionIcons.Inside);
}
