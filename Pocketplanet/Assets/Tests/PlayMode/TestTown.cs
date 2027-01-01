#if UNITY_EDITOR
using System;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PocketPlanet.PlayTests
{
	/// <summary>Starts the game with a test level. A new game has only a bank, which is too little for most tests.</summary>
	static class TestTown
	{
		public const string StartingTown = "Starting Town";

		public static AsyncOperation Load(string level = StartingTown)
		{
			Type.GetType("TestLevels.TestLevel, Assembly-CSharp", true).GetMethod("Choose").Invoke(null, new object[] { level });
			return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
		}

		public static AsyncOperation LoadNewGame() => Load("New Game");
	}
}
#endif
