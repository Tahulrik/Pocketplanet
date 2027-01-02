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
			ForgetFires();
			return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
		}

		// The list of fires outlives the scene, so one test's fire would sound the alarm in the next.
		static void ForgetFires() =>
			((System.Collections.IList)Type.GetType("WorldObjects, Assembly-CSharp", true).GetField("BuildingsOnFire").GetValue(null)).Clear();

		public static AsyncOperation LoadNewGame() => Load("New Game");

		public static Component FlyOut(Vector2 position, int gender = 0)
		{
			var fly = Type.GetType("EventHandler, Assembly-CSharp", true).GetMethod("FlyOut",
				System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
			var slot = Enum.ToObject(fly.GetParameters()[2].ParameterType, gender);
			return (Component)fly.Invoke(null, new object[] { Resources.Load<GameObject>("Events/Blockman"), position, slot });
		}
	}
}
#endif
