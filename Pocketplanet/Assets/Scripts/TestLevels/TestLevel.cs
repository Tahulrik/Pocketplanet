#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TestLevels
{
	/// <summary>Adds buildings to a new game, so that trying something out needs no building first. Only in the editor, and never saved.</summary>
	public static class TestLevel
	{
		public const string Scene = "Assets/Scenes/Main.unity";
		const string Key = "PocketPlanet.TestLevel";
		const int Points = 100;

		/// <summary>Waiting for the next start of the main scene. Entering Play Mode reloads the code, so the editor remembers it.</summary>
		static string Chosen
		{
			get => SessionState.GetString(Key, "");
			set => SessionState.SetString(Key, value);
		}

		internal static bool IsChosen => Chosen != "";

		/// <summary>The next start of the main scene has this level, and leaves the saved city alone.</summary>
		public static void Choose(string level) => Chosen = level;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		static void Listen()
		{
			SceneManager.sceneLoaded -= Begin;
			SceneManager.sceneLoaded += Begin;
		}

		// Runs after every Awake and before the first Start, so the level starts like buildings of the scene.
		static void Begin(Scene scene, LoadSceneMode mode)
		{
			if (!IsChosen || scene.path != Scene)
				return;
			string level = Chosen;
			Chosen = "";
			if (Saving.CitySaver.IsLoading)
				return;
			KeepBankInPlace();
			foreach (var building in LevelCatalog.BuildingsOf(level))
				Place(building);
			if (level is not (LevelCatalog.NewGame or LevelCatalog.StartingTown))
				GameHandler.Instance.RestorePoints(Points);
			if (level == LevelCatalog.EveryBuilding)
				GameHandler.Instance.StartCoroutine(DigOneOfEach());
		}

		static void KeepBankInPlace()
		{
			var bank = Object.FindAnyObjectByType<Building_Normal_Service_Bank>().gameObject;
			PlanetOccupant.On(bank, OccupantKind.Building).SettleOnNearestValidSpot(PlanetFootprint.For(bank));
		}

		static void Place(LevelBuilding wanted)
		{
			var prefab = Resources.LoadAll<GameObject>("Buildings").First(one => one.name == wanted.Prefab);
			var planet = PlanetHost.Active.Planet;
			var spot = planet.Placement.FindNearestValid(PlanetFootprint.For(prefab), wanted.Arc, planet.Frame.Circumference / 2f, wanted.Row);
			if (!spot.HasValue)
			{
				Debug.LogWarning($"The test level has no room for {wanted.Name}.");
				return;
			}
			var building = Object.Instantiate(prefab);
			building.name = wanted.Name;
			if (wanted.Product is { } product)
				building.GetComponent<Factory>().Make(product);
			PlanetOccupant.On(building, OccupantKind.Building).Settle(spot.Value);
		}

		static IEnumerator DigOneOfEach()
		{
			while (PlanetDistricts.Current == null)
				yield return null;
			foreach (var kind in Resources.LoadAll<BuriedBuilding>("Buildings"))
				DigNearBank(kind);
		}

		static void DigNearBank(BuriedBuilding kind)
		{
			var districts = PlanetDistricts.Current;
			float bank = Reach.ArcOf(districts.Bank);
			for (float away = 0f; away < BuriedBuilding.Width * 8f; away += BuriedBuilding.Width / 4f)
				if (districts.Dig(kind, bank + away) != null || districts.Dig(kind, bank - away) != null)
					return;
			Debug.LogWarning($"The test level has no room for {kind.name}.");
		}
	}
}
#endif
