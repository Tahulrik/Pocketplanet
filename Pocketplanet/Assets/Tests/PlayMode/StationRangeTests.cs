#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class StationRangeTests : TownTest
	{
		static bool Upgrade(Component station, Component game) => (bool)Call(station, "TryUpgradeCore", game);

		void GivePoints(int points) => Set(Game, "gamePoints", points);

		[UnityTest]
		public IEnumerator APatientOutsideTheRange_IsReachedAfterTheUpgrade()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			Component patient = null;
			yield return Outside(Middle(Here) - 2, one => patient = one);
			Hold(patient);
			Call(Stats(patient), "TakeDamage", 1000f);
			yield return new WaitForSeconds(10);
			Assert.IsEmpty(People("Citizen_PublicServant_Paramedic"));
			GivePoints(40);
			Assert.IsTrue(Upgrade(hospital, Game));
			FinishWork(hospital);
			yield return Until(() => Get<bool>(hospital, "IsUpgraded"), 10);
			yield return Until(() => People("Citizen_PublicServant_Paramedic").Length == 1, 10);
		}

		[UnityTest]
		public IEnumerator AStopOnTheSameContinent_DoesNotExtendTheRange()
		{
			yield return Build("SubwayStation", Middle(Here) - 1);
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			Component person = null;
			yield return Outside(Middle(Here) - 2, one => person = one);
			Assert.IsFalse((bool)Call(hospital, "Serves", person));
		}

		[UnityTest]
		public IEnumerator TheUpgrade_IsPaidOnceAndNeedsEnoughPoints([Values(Hospital, Police, FireStation)] string prefab)
		{
			yield return Build(prefab, Middle(Here) + 2);
			var station = Made;
			float health = Get<float>(station, "Health");
			StringAssert.EndsWith("Small", Picture(station));
			GivePoints(24);
			Assert.IsFalse(Upgrade(station, Game));
			GivePoints(40);
			Assert.IsTrue(Upgrade(station, Game));
			Assert.IsFalse(Upgrade(station, Game));
			Assert.AreEqual(15, Get<int>(Game, "gamePoints"));
			Assert.IsFalse(Get<bool>(station, "IsUpgraded"));
			FinishWork(station);
			yield return Until(() => Get<bool>(station, "IsUpgraded"), 10);
			Assert.AreEqual(health + 100, Get<float>(station, "Health"));
			Assert.AreEqual(2, Get<int>(station, "Level"));
			Assert.AreEqual(FullFront(station), Picture(station));
			Assert.IsNotNull(Get<object>(station, "Openings"));
			yield return null;
			Assert.AreEqual(1, station.GetComponentsInChildren<Component>().Count(part => part.GetType().Name == "RoofFlag"));
		}

		[UnityTest]
		public IEnumerator AStation_HasThePlotOfItsFullSizeFromTheStart([Values(Hospital, Police, FireStation, "Special_Building_MilitaryBase")] string prefab)
		{
			yield return Build(prefab, Middle(Here) + 2);
			float width = Get<Sprite>(Made, "fullFront").bounds.size.x;
			Assert.AreEqual(width, PlanetFootprint.For(Made.gameObject).Width, .002f);
			Assert.Less(Get<SpriteRenderer>(Made, "Facade").sprite.bounds.size.x, width * .7f);
		}

		[UnityTest]
		public IEnumerator AStationSavedBeforeTheyStartedSmall_KeepsItsSize([Values(false, true)] bool upgraded)
		{
			yield return Build(Police, Middle(Here) + 2);
			var record = Make("Saving.SavedValues");
			Call(record, "Set", "core", upgraded ? "1" : "0");
			Call(record, "Set", "extraHealth", upgraded ? "100" : "0");
			Call(Made, "Prepare", record);
			Call(Made, "LoadUpgrades", record);
			Assert.AreEqual(FullFront(Made) + (upgraded ? "Large" : ""), Picture(Made));
			Assert.AreEqual(upgraded ? 3 : 2, Get<int>(Made, "Level"));
			Assert.AreEqual(upgraded ? 200f : 100f, (float)Call(record, "Number", "extraHealth", 0f));
		}

		[UnityTest]
		public IEnumerator AStationSavedWithTwoLevels_KeepsItsLevelAndHelipad([Values(false, true)] bool upgraded)
		{
			yield return Build(Police, Middle(Here) + 2);
			var record = Make("Saving.SavedValues");
			Call(record, "Set", "small", "1");
			Call(record, "Set", "core", upgraded ? "1" : "0");
			if (upgraded)
				Call(record, "Set", "modules", "1");
			Call(Made, "Prepare", record);
			Call(Made, "LoadUpgrades", record);
			Assert.AreEqual(upgraded ? 2 : 1, Get<int>(Made, "Level"));
			Assert.IsFalse((bool)Call(record, "Has", "extraHealth"));
			Assert.AreEqual(upgraded ? 1 : 0, Get<int>(Get<object>(Made, "Fleet"), "Count"));
		}

		[UnityTest]
		public IEnumerator ASavedStation_ComesBackAsBigAsItWas([Values(1, 2, 3)] int level)
		{
			yield return Build(Police, Middle(Here) + 2);
			var saved = Made;
			for (int i = 1; i < level; i++)
				Call(saved, "EnlargeCore");
			var record = Make("Saving.SavedValues");
			Call(saved, "SaveUpgrades", record);
			yield return Build(Police, Middle(Here) - 2);
			Call(Made, "Prepare", record);
			Call(Made, "LoadUpgrades", record);
			Assert.AreEqual(FullFront(saved) + new[] { "Small", "", "Large" }[level - 1], Picture(saved));
			Assert.IsFalse((bool)Call(record, "Has", "extraHealth"));
			Assert.AreEqual(Picture(saved), Picture(Made));
		}

		static string Picture(Component station) => Get<SpriteRenderer>(station, "Facade").sprite.name;
		static string FullFront(Component station) => Get<Sprite>(station, "fullFront").name;

		[UnityTest]
		public IEnumerator TheUpgrade_WaitsForConfirm_AndShowsTheGrowthMeanwhile()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			GivePoints(40);
			Time.timeScale = 1;
			yield return Focus(hospital);
			Press("primary", "Upgrade");
			yield return null;
			var band = Object.FindAnyObjectByType<RangeBand>();
			Assert.Greater(band.Grown.Length, band.Current.Length);
			Press("secondary", "Cancel");
			yield return null;
			yield return null;
			Assert.AreEqual(band.Current.Length, band.Grown.Length);
			Assert.IsFalse(Get<bool>(hospital, "IsUpgraded"));
			Press("primary", "Upgrade");
			Press("secondary", "Confirm");
			yield return null;
			yield return null;
			Assert.AreEqual(band.Current.Length, band.Grown.Length);
			Assert.IsNotNull(Get<object>(hospital, "WorkProgress"));
		}

		[UnityTest]
		public IEnumerator ASelectedBuilding_ShowsItsRange_UntilItIsLetGo([Values(Hospital, Police, FireStation, "Special_Building_MilitaryBase", "Factory")] string prefab)
		{
			yield return Build(prefab, Middle(Here) + 2);
			var building = Made;
			Time.timeScale = 1;
			yield return Focus(building);
			var bands = Object.FindObjectsByType<RangeBand>();
			Assert.AreEqual(1, bands.Length);
			Assert.IsTrue(bands[0].Current.Contains(ArcOf(building)));
			Assert.Greater(bands[0].Current.Length, 0f);
			Assert.Less(bands[0].Current.Length, Frame.Circumference);
			Call(Get<object>(Object.FindAnyObjectByType(GameType("WorldTapSelector")), "Selection"), "Clear");
			yield return null;
			yield return null;
			Assert.IsNull(Object.FindAnyObjectByType<RangeBand>());
		}

		[UnityTest]
		public IEnumerator ABuildingForTheWholeCity_ShowsNoRange([Values("Building_Small_Bank", "Special_Building_Missile_Silo")] string prefab)
		{
			yield return Build(prefab, Middle(Here) + 2);
			Time.timeScale = 1;
			yield return Focus(Made);
			Assert.IsNull(Object.FindAnyObjectByType<RangeBand>());
		}

		[UnityTest]
		public IEnumerator AVehicle_WidensTheRange()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			float arc = ArcOf(hospital);
			float onFoot = RangeOf(hospital, arc).Length;
			Call(hospital, "EnlargeCore");
			float enlarged = RangeOf(hospital, arc).Length;
			Assert.Greater(enlarged, onFoot);
			AddModule(hospital, "Garage");
			float byCar = RangeOf(hospital, arc).Length;
			Assert.Greater(byCar, enlarged);
			AddModule(hospital, "Helipad");
			Assert.AreEqual(Frame.Circumference, RangeOf(hospital, arc).Length, .001f);
		}

		static ArcRange RangeOf(Component building, float arc) =>
			(ArcRange)GameType("Buildings.IHasRange").GetMethod("ReachedFrom").Invoke(building, new object[] { arc });

		static void AddModule(Component station, string module) =>
			Call(station, "EndModule", System.Enum.Parse(GameType("Buildings.StationModule"), module), true);

		static object Arch => Get<object>(Object.FindAnyObjectByType(GameType("ArcMenuView")), "arch");

		static void Press(string ring, string label)
		{
			var buttons = Get<IEnumerable>(Arch, ring).Cast<object>().ToDictionary(button => Get<string>(Get<object>(button, "Action"), "Label"));
			Assert.IsTrue(buttons.ContainsKey(label), $"No {label} among: {string.Join(", ", buttons.Keys)}");
			Call(Arch, "Press", buttons[label]);
		}

		IEnumerator Focus(Component building)
		{
			BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
			Call(Get<object>(Game, "CameraController"), "FocusOn", building.transform);
			yield return new WaitForSeconds(2);
			Call(Get<object>(Object.FindAnyObjectByType(GameType("WorldTapSelector")), "Selection"), "Select", building.gameObject);
			yield return new WaitForSeconds(.5f);
		}
	}
}
#endif
