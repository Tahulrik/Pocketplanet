using UnityEditor;
using UnityEngine;

namespace Saving
{
	static class SaveMenu
	{
		const string Switch = "Pocket Planet/Save the City in Play Mode";
		const string Removal = "Pocket Planet/Delete the Saved City";

		static bool IsOn => EditorPrefs.GetBool(SaveLocation.EditorSwitch, true);

		[MenuItem(Switch)]
		static void Toggle() => EditorPrefs.SetBool(SaveLocation.EditorSwitch, !IsOn);

		[MenuItem(Switch, true)]
		static bool ShowState()
		{
			Menu.SetChecked(Switch, IsOn);
			return !Application.isPlaying;
		}

		[MenuItem(Removal)]
		static void Delete()
		{
			if (EditorUtility.DisplayDialog("Delete the saved city", "The next game starts with the starting town. This can't be undone.", "Delete", "Keep"))
				CityFile.Default.Delete();
		}

		[MenuItem(Removal, true)]
		static bool CanDelete() => !Application.isPlaying;
	}
}
