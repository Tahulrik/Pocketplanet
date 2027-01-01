#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	/// <summary>Nobody likes to live next to a power or water plant.</summary>
	public class PlantNuisanceTests : TownTest
	{
		static int Nuisance(Component home) => (int)Call(GameType("Buildings.NeighbourNuisance"), "At", home);

		[UnityTest]
		public IEnumerator APlant_BothersOnlyHomesNearby([Values("PowerPlant", "WaterPlant")] string plant)
		{
			yield return PlaceHome(Middle(There));
			var far = Made;
			Assert.AreEqual(0, Nuisance(Home));
			yield return Build(plant, Middle(Here) + 2);
			Assert.AreEqual(plant == "PowerPlant" ? 8 : 5, Nuisance(Home));
			Assert.AreEqual(0, Nuisance(far));
		}

		[UnityTest]
		public IEnumerator OnlyTheWorstNeighbour_Counts()
		{
			yield return Build("WaterPlant", Middle(Here) - 2);
			yield return Build("PowerPlant", Middle(Here) + 2);
			var plant = Made;
			Assert.AreEqual(8, Nuisance(Home));
			yield return Build("Factory", Middle(Here) + 3);
			Assert.AreEqual(10, Nuisance(Home));
			Object.Destroy(Made.gameObject);
			Object.Destroy(plant.gameObject);
			yield return null;
			Assert.AreEqual(5, Nuisance(Home));
		}

		[UnityTest]
		public IEnumerator APlant_BothersNobody_WhileItBurns()
		{
			yield return Build("PowerPlant", Middle(Here) + 2);
			Assert.AreEqual(8, Nuisance(Home));
			Call(Made, "StartFire");
			Assert.AreEqual(0, Nuisance(Home));
		}
	}
}
#endif
