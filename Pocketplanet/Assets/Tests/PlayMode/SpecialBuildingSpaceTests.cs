#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	/// <summary>What happens to a special building that comes when the planet is full.</summary>
	public class SpecialBuildingSpaceTests : TownTest
	{
		static bool Arrives(string group) =>
			(bool)Call(GameType("BuildingArrival"), "TryArrive", GameType("ArrivalGroup").GetField(group, Members).GetValue(null));
		static bool IsMissing(string group) =>
			((ICollection)Call(GameType("BuildingArrival"), "Missing", GameType("ArrivalGroup").GetField(group, Members).GetValue(null))).Count > 0;
		static Component Find(string type) => (Component)Object.FindAnyObjectByType(GameType(type));
		static void GodMode(bool on) => GameType("GodMode").GetProperty("Enabled", Members).SetValue(null, on);
		static GameObject Pick(Vector2 point, float margin) => (GameObject)Call(GameType("WorldPicker"), "Pick", point, margin);

		object Reserve => Get<object>(Game, "Reserve");
		int Waiting(string prefab) => (int)Call(Reserve, "CountOf", prefab);

		static Component Card(string prefab) => Find("BuildDrawer").GetComponentsInChildren(GameType("DragObjectToWorld"), true)
			.Cast<Component>().Single(card => Get<string>(card, "PrefabName") == prefab);
		static bool IsShown(string prefab) => Card(prefab).transform.parent.gameObject.activeSelf;
		static bool CanPlace(string prefab) => Get<bool>(Card(prefab), "CanPlace");
		static string NumberOn(string prefab) => Get<Text>(Card(prefab), "price").text;

		[SetUp]
		public void NoChance() => GameType("BuildingArrival").GetProperty("IsOn", Members).SetValue(null, false);

		[TearDown]
		public void LeaveGodMode()
		{
			GodMode(false);
			GameType("BuildingArrival").GetProperty("IsOn", Members).SetValue(null, true);
		}

		[UnityTest]
		public IEnumerator WithSpace_TheCircusTakesAPlotOfItsOwn()
		{
			yield return StreetOfHomes();
			Assert.IsTrue(Arrives("Circus"));
			Assert.IsFalse(Find("Buildings.Circus").GetComponent<PlanetOccupant>().Overlaps);
		}

		[UnityTest]
		public IEnumerator AFullPlanetHasRoomForOneHoveringHomeAndFourExplorers()
		{
			yield return StreetOfHomes();
			FullPlanet.Fill();
			Assert.IsTrue(Arrives("Aliens"));
			yield return null;
			yield return null;
			var ship = Find("Buildings.AlienShip");
			Assert.IsTrue(PlanetHost.Active.Planet.Surface.Airspace.TryGetRange(ship.GetComponent<PlanetOccupant>(), out _));
			Assert.IsFalse(Arrives("Aliens"));
			Assert.AreEqual(0, Waiting("AlienShip"));
			Assert.AreEqual(4, People("Citizen_Guest").Count(person => person.name.StartsWith("Alien_")));
			Call(ship, "Kill");
			yield return null;
			yield return null;
			Assert.IsFalse(People("Citizen_Guest").Any(person => person.name.StartsWith("Alien_")));
			Assert.IsTrue(IsMissing("Aliens"));
		}

		[UnityTest]
		public IEnumerator OnAFullPlanet_TheCircusStandsBehindTheBuildingsItOverlaps()
		{
			yield return StreetOfHomes();
			FullPlanet.Fill();
			Assert.IsTrue(Arrives("Circus"));
			var circus = Find("Buildings.Circus").GetComponent<PlanetOccupant>();
			Assert.IsTrue(circus.Overlaps);
			var plot = circus.Placement.Value;
			var covered = PlanetHost.Active.Planet.Surface.Row(plot.Row).OccupantsIn(plot.Range).ToArray();
			Assert.IsNotEmpty(covered);
			foreach (var (occupant, _) in covered)
			{
				var building = ((PlanetOccupant)occupant).gameObject;
				Assert.IsNotNull(building.GetComponent(GameType("Buildings.Building")), building.name);
				Assert.Less(OrderOf(circus), OrderOf(building.GetComponent<PlanetOccupant>()));
			}
		}

		[UnityTest]
		public IEnumerator OnAFullPlanet_TheTimeMachineStillComes()
		{
			yield return StreetOfHomes();
			FullPlanet.Fill();
			Assert.IsTrue(Arrives("TimeTraveler"));
			Assert.IsTrue(Find("Buildings.TimeMachine").GetComponent<PlanetOccupant>().OverlapsInFront);
		}

		[UnityTest]
		public IEnumerator InFrontOfAHome_TheTimeMachineLeavesMostOfItToTap([Values(.03f, .2f)] float margin)
		{
			var machine = Object.Instantiate(Prefab("TimeMachine"));
			var home = Home.GetComponent<PlanetOccupant>().Placement.Value;
			var range = ArcRange.Centered(home.Range.Center, .27f, Frame.Circumference);
			Assert.IsTrue(PlanetOccupant.On(machine, OccupantKind.Building).Settle(new PlacementResult(PlacementReason.None, home.Row, range, overlaps: true)));
			BuildRowSelection.Active.Select(home.Row);
			foreach (var person in People("CitizenBehaviour"))
				person.gameObject.SetActive(false);
			yield return null;
			foreach (var person in People("CitizenBehaviour"))
				person.gameObject.SetActive(false);
			Assert.AreEqual(machine, Pick(Get<SpriteRenderer>(machine.GetComponent(GameType("Buildings.Building")), "Facade").bounds.center, margin));
			Assert.Greater(ShareThatSelects(Home, margin), .5f);
			BuildRowSelection.Active.Select(SurfaceRow.Front);
		}

		static float ShareThatSelects(Component building, float margin)
		{
			const int Steps = 9;
			var facade = Get<SpriteRenderer>(building, "Facade");
			var box = facade.localBounds;
			int hits = 0;
			for (int x = 0; x < Steps; x++)
				for (int y = 0; y < Steps; y++)
				{
					var inside = new Vector3((x + .5f) / Steps - .5f, (y + .5f) / Steps - .5f);
					if (Pick(facade.transform.TransformPoint(box.center + Vector3.Scale(inside, box.size)), margin) == building.gameObject)
						hits++;
				}
			return hits / (float)(Steps * Steps);
		}

		static int OrderOf(PlanetOccupant occupant) => occupant.GetComponent<UnityEngine.Rendering.SortingGroup>().sortingOrder;

		[UnityTest]
		public IEnumerator OnAFullPlanet_TheRobotWaitsInTheBuildMenu()
		{
			yield return null;
			Assert.IsFalse(IsShown("RobotHangar"));
			FullPlanet.Fill();
			Assert.IsTrue(Arrives("Robot"));
			Assert.IsFalse(Arrives("Robot"));
			yield return null;
			yield return null;
			Assert.IsNull(Find("Buildings.RobotHangar"));
			Assert.AreEqual(1, Waiting("RobotHangar"));
			Assert.IsFalse(IsMissing("Robot"), "A second one would come");
			Assert.IsTrue(IsShown("RobotHangar"));
			Assert.IsTrue(CanPlace("RobotHangar"));
			Assert.AreEqual("×1", NumberOn("RobotHangar"));
			Assert.AreEqual("Special", Get<object>(Get<object>(Card("SolarFarm"), "Info"), "Category").ToString());
		}

		[UnityTest]
		public IEnumerator ACard_IsGreyWhileOneStands_AndGoneAfterwards()
		{
			Call(Reserve, "Add", "RobotHangar", 1);
			yield return Build("RobotHangar", Middle(Here) + 3);
			Call(Reserve, "Take", "RobotHangar");
			yield return null;
			yield return null;
			Assert.IsTrue(IsShown("RobotHangar"));
			Assert.IsFalse(CanPlace("RobotHangar"));
			Assert.AreEqual("×0", NumberOn("RobotHangar"));
			Call(Made, "Kill");
			yield return null;
			yield return null;
			Assert.IsFalse(IsShown("RobotHangar"));
		}

		[UnityTest]
		public IEnumerator News_LeavesTheDrawerWhereItWasScrolled()
		{
			yield return null;
			var content = Get<ScrollRect>(Find("BuildDrawer"), "tray").content;
			content.anchoredPosition = new Vector2(-200f, content.anchoredPosition.y);
			float before = content.anchoredPosition.x;
			Set(Find("BuildDrawer"), "stale", true);
			Call(Find("BuildDrawer"), "Update");
			Assert.AreEqual(before, content.anchoredPosition.x, .01f);
		}

		[UnityTest]
		public IEnumerator GodMode_BuildsWithoutAnyWaiting()
		{
			yield return null;
			GodMode(true);
			yield return null;
			yield return null;
			Assert.IsTrue(IsShown("RobotHangar") && CanPlace("RobotHangar"));
			Assert.IsTrue(IsShown("Circus"));
		}
	}
}
#endif
