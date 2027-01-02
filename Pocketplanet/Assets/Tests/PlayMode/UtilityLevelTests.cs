#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class UtilityLevelTests : TownTest
	{
		const string Bank = "Building_Small_Bank";

		[TearDown]
		public void NeedNoStaff() => StaffingOffDuringTests.Switch(false);

		static Component Plant(string name) => GameObject.Find(name).GetComponent(GameType("Buildings.UtilityPlant"));
		static object Growth(Component building) => Get<object>(building, "Growth");
		static void Raise(Component building) => Call(Growth(building), "End", true);
		static bool Works(Component plant) => Get<bool>(plant, "IsOperational");
		static string Picture(Component building) => Get<SpriteRenderer>(building, "Facade").sprite.name;
		static float Width(Component building) => Get<SpriteRenderer>(building, "Facade").sprite.bounds.size.x;
		object Treasury => Get<object>(Game, "Treasury");
		object City => Get<object>(Home, "Utilities");
		object Water => System.Enum.Parse(GameType("Buildings.UtilityKind"), "Water");

		static int InterestOn(int points, Component bank) => (int)Call(GameType("Interest"), "On", points, bank);

		[UnityTest]
		public IEnumerator APlant_RunsOnLongerAtEveryLevel_AndNeedsNobodyAtTheLast([Values("PowerPlant", "WaterPlant")] string name)
		{
			StaffingOffDuringTests.Switch(true);
			var plant = Plant(name);
			Raise(plant);
			Assert.AreEqual(300f, Get<float>(plant, "reserve"), 5f);
			Assert.AreEqual(name + "2", Picture(plant));
			Set(plant, "reserve", 0f);
			Assert.IsFalse(Works(plant));
			Raise(plant);
			Assert.AreEqual(name + "3", Picture(plant));
			Assert.IsTrue(Works(plant));
			Assert.IsFalse(Get<bool>(plant, "IsVital"));
			Assert.AreEqual(0, Get<int>(plant, "Posts"));
			yield return null;
			Assert.IsTrue(Works(plant));
		}

		[UnityTest]
		public IEnumerator ASavedPlant_KeepsItsLevelAndItsReserve()
		{
			var plant = Plant("PowerPlant");
			Raise(plant);
			Set(plant, "reserve", 120f);
			var record = Make("Saving.SavedValues");
			Call(plant, "SaveUpgrades", record);
			yield return Build("PowerPlant", Middle(Here) + 2);
			Call(Made, "Prepare", record);
			Call(Made, "LoadUpgrades", record);
			Assert.AreEqual(2, Get<int>(Growth(Made), "Level"));
			Assert.AreEqual(120f, Get<float>(Made, "reserve"), 5f);
		}

		[UnityTest]
		public IEnumerator ABetterWaterPlant_HelpsAgainstFires()
		{
			var plant = Plant("WaterPlant");
			Raise(plant);
			Assert.AreEqual(2, (int)Call(City, "BestLevel", Water));
			yield return null;
			Assert.AreEqual(.75f, Get<float>(Home, "FireShare"));

		}

		[UnityTest]
		public IEnumerator ABiggerBank_HoldsMorePoints_AndPaysInterest()
		{
			yield return Build(Bank, Middle(Here) + 1.5f);
			Assert.AreEqual(100, Get<int>(Treasury, "Capacity"));
			Assert.AreEqual(0, InterestOn(20, Made));
			float small = Width(Made);
			Raise(Made);
			Assert.AreEqual("Bank2", Picture(Made));
			Assert.Greater(Width(Made), small * 1.4f);
			Assert.LessOrEqual(Width(Made), Get<float>(Made.GetComponent<PlanetFootprint>(), "width") + .001f);
			Assert.AreEqual(150, Get<int>(Treasury, "Capacity"));
			Assert.AreEqual(2, InterestOn(29, Made));
			Assert.AreEqual(3, InterestOn(90, Made));
			Raise(Made);
			Assert.AreEqual(200, Get<int>(Treasury, "Capacity"));
			Assert.AreEqual(4, InterestOn(29, Made));
			Assert.AreEqual(5, InterestOn(90, Made));
			Assert.AreEqual("Bank3", Picture(Made));
		}

		[UnityTest]
		public IEnumerator ASavedBank_KeepsItsLevelAndGoesOnWithTheNext()
		{
			yield return Build(Bank, Middle(Here) + 1.5f);
			Raise(Made);
			Call(Growth(Made), "Begin");
			var record = Make("Saving.SavedValues");
			Call(Made, "SaveUpgrades", record);
			yield return Build(Bank, Middle(Here) - 1.5f);
			Call(Made, "Prepare", record);
			Call(Made, "LoadUpgrades", record);
			Call(Made, "ResumeWork", record);
			Assert.AreEqual(2, Get<int>(Growth(Made), "Level"));
			Assert.IsNotNull(Get<object>(Made, "Work"));
			Raise(Made);
			Assert.AreEqual("Bank3", Picture(Made));
		}

		[UnityTest]
		public IEnumerator TheBankThatGrew_StaysTheOneThatCounts()
		{
			yield return Build(Bank, Middle(Here) + 1.5f);
			var spare = Made;
			yield return Build(Bank, Middle(Here) - 1.5f);
			Raise(Made);
			Assert.AreSame(Made, Get<Component>(Treasury, "Bank"));
			Assert.IsTrue(Get<bool>(spare, "CanBeDemolished"));
			Assert.IsFalse(Get<bool>(Made, "CanBeDemolished"));
		}
	}
}
#endif
