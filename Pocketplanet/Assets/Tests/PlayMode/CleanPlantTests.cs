#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class CleanPlantTests : TownTest
	{
		static object Group => GameType("ArrivalGroup").GetField("CleanPlants", Members).GetValue(null);
		static Component[] CleanPlants => Object.FindObjectsByType(GameType("Buildings.CleanPlant")).Cast<Component>().ToArray();
		static Component PowerPlant => GameObject.Find("PowerPlant").GetComponent(GameType("Buildings.UtilityPlant"));
		static bool Arrives() => (bool)Call(GameType("BuildingArrival"), "TryArrive", Group);
		static bool Works(Component building) => Get<bool>(building, "IsOperational");

		static IEnumerator LoseThePlants()
		{
			foreach (Component plant in Object.FindObjectsByType(GameType("Buildings.UtilityPlant")))
				Object.Destroy(plant.gameObject);
			yield return null;
		}

		[UnityTest]
		public IEnumerator SunAndSpring_KeepACityGoingWithoutPlants()
		{
			yield return LoseThePlants();
			Assert.IsFalse(Works(Home));
			yield return Build("SolarFarm", Middle(Here));
			Assert.IsFalse(Works(Home));
			yield return Build("SpringWaterworks", Middle(Here) + 3);
			Assert.IsTrue(Works(Home));
		}

		[UnityTest]
		public IEnumerator ItBothersNobody([Values("SolarFarm", "WindFarm", "SpringWaterworks")] string name)
		{
			yield return Build(name, ArcOf(Home) + 1.6f);
			Assert.AreEqual(0, (int)Call(GameType("Buildings.NeighbourNuisance"), "At", Home));
			Assert.IsEmpty((ICollection)Call(GameType("Buildings.BuildingNeeds"), "Of", Made));
		}

		[UnityTest]
		public IEnumerator AnUnstaffedPlant_KeepsItsReserveWhileTheSunStandsIn()
		{
			yield return Build("SolarFarm", Middle(Here));
			StaffingOffDuringTests.Switch(true);
			var plant = PowerPlant;
			Set(plant, "reserve", 4f);
			yield return new WaitForSeconds(8);
			Assert.IsFalse(Get<bool>(plant, "IsVital"));
			Object.Destroy(Made.gameObject);
			yield return null;
			Assert.IsTrue(Works(plant));
			Assert.IsTrue(Get<bool>(plant, "IsVital"));
		}

		[UnityTest]
		public IEnumerator EachComesOnce_UntilAllStand()
		{
			for (int i = 0; i < 5; i++)
				yield return PlaceHome(Middle(Here));
			for (int i = 0; i < 3; i++)
			{
				Assert.IsTrue((bool)Call(GameType("BuildingArrival"), "IsExpected", Group));
				Assert.IsTrue(Arrives());
			}
			Assert.AreEqual(3, CleanPlants.Select(plant => plant.name).Distinct().Count());
			Assert.IsFalse((bool)Call(GameType("BuildingArrival"), "IsExpected", Group));
			yield return null;
		}

		[TearDown]
		public void NeedNoStaff() => StaffingOffDuringTests.Switch(false);
	}
}
#endif
