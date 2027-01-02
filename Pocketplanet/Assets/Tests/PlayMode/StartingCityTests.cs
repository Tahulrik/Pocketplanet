#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class StartingCityTests
	{
		const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
		const float BankArc = 11.9f;

		static System.Type Game(string name) => System.Type.GetType(name + ", Assembly-CSharp", true);
		static Component[] Buildings() => Object.FindObjectsByType(Game("Buildings.Building")).Cast<Component>().ToArray();
		static int PriceOf(string card) => (int)Game("EventCost").GetField("Cost", Any)
			.GetValue(Resources.Load<GameObject>("Buildings/" + card).GetComponent("EventCost"));

		[UnityTest]
		public IEnumerator ANewGameHasOnlyABank()
		{
			yield return TestTown.LoadNewGame();
			yield return null;
			Assert.AreEqual("Building_Small_Bank", Buildings().Single().name);
			Assert.IsEmpty(Object.FindObjectsByType(Game("Citizens.CitizenBehaviour")));
		}

		[UnityTest]
		public IEnumerator ANewPlayerCanAffordPowerWaterAndEightHomes()
		{
			yield return TestTown.LoadNewGame();
			var game = Object.FindAnyObjectByType(Game("GameHandler"));
			int points = (int)Game("GameHandler").GetField("gamePoints").GetValue(game);
			int needed = PriceOf("Utilities/PowerPlant") + PriceOf("Utilities/WaterPlant") + 8 * PriceOf("SmallHouses/Building_Small_001");
			Assert.GreaterOrEqual(points, needed);
		}

		[UnityTest]
		public IEnumerator AFreeHomeOfANewCityStandsOnTheBanksLand()
		{
			yield return TestTown.LoadNewGame();
			yield return null;
			var planet = PlanetHost.Active.Planet;
			var land = new LandMap(planet.Surface.Profile);
			float ArcOf(Component thing) => planet.Frame.ToCoord(thing.transform.position).Arc;
			int home = land.LandAt(ArcOf(Buildings().Single()));
			var handler = Object.FindAnyObjectByType(Game("ConstructionHandler"));
			var prefab = Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001");
			for (int i = 0; i < 8; i++)
				Assert.IsTrue((bool)Game("ConstructionHandler").GetMethod("TryBuildAtRandom", Any).Invoke(handler, new object[] { prefab }));
			foreach (Component site in Object.FindObjectsByType(Game("Buildings.Building_ConstructionSite")))
				Assert.AreEqual(home, land.LandAt(ArcOf(site)));
		}

		[UnityTest]
		public IEnumerator TheStartingTownUsesEveryLayer()
		{
			yield return TestTown.Load();
			yield return null;
			CollectionAssert.AreEquivalent(SurfaceRows.FrontToBack,
				Buildings().Select(building => building.GetComponent<PlanetOccupant>().Row).Distinct());
		}

		[UnityTest]
		public IEnumerator EveryTestLevelRuns([Values("Starting Town", "Every Building", "Shops", "Emergency Services", "Travel")] string level)
		{
			yield return TestTown.Load(level);
			yield return new WaitForSeconds(2);
			Assert.Greater(Buildings().Length, 1);
			var bank = Buildings().Single(building => building.name == "Building_Small_Bank");
			Assert.AreEqual(BankArc, PlanetHost.Active.Planet.Frame.ToCoord(bank.transform.position).Arc, .2f, "The bank was pushed away");
		}

		[UnityTest]
		public IEnumerator ATestLevelIsOnlyUsedOnce()
		{
			yield return TestTown.Load();
			yield return null;
			Assert.Greater(Buildings().Length, 1);
			yield return UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
				new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
			yield return null;
			Assert.AreEqual(1, Buildings().Length);
		}
	}
}
#endif
