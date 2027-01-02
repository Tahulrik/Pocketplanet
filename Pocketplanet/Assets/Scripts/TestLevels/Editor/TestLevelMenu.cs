using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TestLevels
{
	static class TestLevelMenu
	{
		const string Menu = "Pocket Planet/Test Levels/";

		[MenuItem(Menu + LevelCatalog.NewGame)]
		static void NewGame() => Play(LevelCatalog.NewGame);

		[MenuItem(Menu + LevelCatalog.StartingTown)]
		static void StartingTown() => Play(LevelCatalog.StartingTown);

		[MenuItem(Menu + LevelCatalog.EveryBuilding)]
		static void EveryBuilding() => Play(LevelCatalog.EveryBuilding);

		[MenuItem(Menu + LevelCatalog.Shops)]
		static void Shops() => Play(LevelCatalog.Shops);

		[MenuItem(Menu + LevelCatalog.EmergencyServices)]
		static void EmergencyServices() => Play(LevelCatalog.EmergencyServices);

		[MenuItem(Menu + LevelCatalog.Travel)]
		static void Travel() => Play(LevelCatalog.Travel);

		static void Play(string level)
		{
			if (Application.isPlaying)
			{
				Debug.LogWarning("Stop the game before starting a test level.");
				return;
			}
			// Play would be refused, and the level would wait for the next ordinary game.
			if (EditorUtility.scriptCompilationFailed)
			{
				Debug.LogWarning("Fix the compile errors before starting a test level.");
				return;
			}
			if (EditorSceneManager.GetActiveScene().path != TestLevel.Scene)
			{
				if (EditorSceneManager.GetActiveScene().isDirty)
				{
					Debug.LogWarning("The open scene has unsaved changes. Save it before starting a test level.");
					return;
				}
				EditorSceneManager.OpenScene(TestLevel.Scene);
			}
			TestLevel.Choose(level);
			EditorApplication.EnterPlaymode();
		}
	}
}
