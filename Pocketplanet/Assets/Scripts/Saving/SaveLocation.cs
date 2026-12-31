using UnityEngine;

namespace Saving
{
	/// <summary>Decides whether this game is saved, and where.</summary>
	public static class SaveLocation
	{
		public const string EditorSwitch = "PocketPlanet.SaveCity";

		/// <summary>Another file than the player's own, for tests and trials.</summary>
		public static CityFile Trial { get; set; }

		/// <summary>Off during test runs, which expect the starting town.</summary>
		public static bool PlayersFileAllowed { get; set; } = true;

		/// <summary>Null when the game is not to be saved.</summary>
		internal static CityFile File => Trial ?? (PlayersFileAllowed && IsPlayedByHand ? CityFile.Default : null);

#if UNITY_EDITOR
		// Play Mode is also started from the command line, by scripts that need the starting town.
		static bool IsPlayedByHand => !Application.isBatchMode && UnityEditor.EditorPrefs.GetBool(EditorSwitch, true)
			&& UnityEditorInternal.InternalEditorUtility.isApplicationActive;
#else
		static bool IsPlayedByHand => !Application.isBatchMode;
#endif
	}
}
