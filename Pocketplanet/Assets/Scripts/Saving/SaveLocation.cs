using UnityEngine;

namespace Saving
{
	/// <summary>Decides whether this game is saved, and where.</summary>
	public static class SaveLocation
	{
		public const string EditorSwitch = "PocketPlanet.SaveCity";

		/// <summary>Another file than the player's own, for tests and trials.</summary>
		public static CityFile Trial { get; set; }

		/// <summary>Off during test runs, which expect a new game.</summary>
		public static bool PlayersFileAllowed { get; set; } = true;

		/// <summary>Null when the game is not to be saved.</summary>
		internal static CityFile File => Trial ?? (StartedByHand && IsPlayersGame ? CityFile.Default : null);

		/// <summary>Whether somebody plays, and no script or test.</summary>
		internal static bool StartedByHand => PlayersFileAllowed && !Application.isBatchMode && HasFocus;

#if UNITY_EDITOR
		// Play Mode is also started from the command line, by scripts that need a new game.
		static bool HasFocus => UnityEditorInternal.InternalEditorUtility.isApplicationActive;
		static bool IsPlayersGame => UnityEditor.EditorPrefs.GetBool(EditorSwitch, true) && !TestLevels.TestLevel.IsChosen;
#else
		static bool HasFocus => true;
		static bool IsPlayersGame => true;
#endif
	}
}
