#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class AirAccidentTests : TownTest
	{
		const string MilitaryBase = "Special_Building_MilitaryBase";

		static Component[] All(string type) => Object.FindObjectsByType(GameType(type)).Cast<Component>().ToArray();
		static bool IsInTheAir(Component aircraft) => Get<Vector2?>(aircraft, "InTheAir") != null;
		static bool IsSeen(Component vehicle) => vehicle.GetComponent<SpriteRenderer>().enabled;

		[TearDown]
		public void NeedStaffAgain() => NeedStaff(true);

		static void NeedStaff(bool needed) => GameType("Citizens.Jobs.LabourMarket").GetProperty("StaffNeeded", Members).SetValue(null, needed);

		static void Equip(Component station, string module)
		{
			if (!Get<bool>(station, "IsUpgraded"))
				Call(station, "EnlargeCore");
			Call(station, "EndModule", Enum.Parse(GameType("Buildings.StationModule"), module), true);
		}

		IEnumerator PlaneInFlight(Action<Component, object> found)
		{
			yield return Build("Airport", Middle(Here) - 2);
			var airport = Made;
			yield return Build("Airport", Middle(There) - 1);
			object route = null;
			yield return Until(() => (route = Call(District("Transit"), "RouteOf", airport)) != null, 2);
			var plane = All("Airliner").Single();
			yield return Until(() => Get<float>(plane, "SecondsLeft") > 1.5f, 30);
			Time.timeScale = 2;
			found(plane, route);
		}

		[UnityTest]
		public IEnumerator ADamagedPlane_LandsAtItsAirport_AndIsRepairedThere()
		{
			Component plane = null;
			object route = null;
			yield return PlaneInFlight((one, way) => (plane, route) = (one, way));
			Call(plane, "Damage");
			Assert.IsTrue(Get<bool>(plane, "IsInTrouble"));
			yield return Until(() => !IsInTheAir(plane), 30);
			Assert.IsNull(Get<object>(route, "Fall"), "It crashed");
			float landed = Time.time;
			yield return Until(() => IsInTheAir(plane), 40, "It never left again");
			Assert.Greater(Time.time - landed, 20f);
			Assert.IsFalse(Get<bool>(plane, "IsInTrouble"));
		}

		[UnityTest]
		public IEnumerator AHitPlane_FallsAndBurnsWhereItLands()
		{
			Component plane = null;
			object route = null;
			yield return PlaneInFlight((one, way) => (plane, route) = (one, way));
			Call(plane, "BringDown");
			Assert.IsFalse(IsInTheAir(plane), "It can be hit twice");
			var fall = Get<CrashDive>(route, "Fall");
			yield return Until(() => fall.HasLanded, 5);
			yield return null;
			Assert.IsNull(Get<object>(route, "Fall"));
			yield return Until(() => plane == null, 30);
			Assert.AreEqual(1, All("Airliner").Length, "No new plane came");
		}

		[UnityTest]
		public IEnumerator ALightningBolt_StrikesThePlaneUnderTheCloud()
		{
			Component plane = null;
			yield return PlaneInFlight((one, _) => plane = one);
			var place = Get<Vector2?>(plane, "InTheAir").Value;
			Assert.AreSame(plane, Call(GameType("AirTraffic"), "Near", Frame, Frame.ToCoord(place).Arc + 1f, 2f));
			Assert.IsNull(Call(GameType("AirTraffic"), "Near", Frame, Frame.ToCoord(place).Arc + 4f, 2f));
			Call(plane, "Strike");
			Assert.IsTrue(Get<bool>(plane, "IsInTrouble"));
		}

		[UnityTest]
		public IEnumerator TheFlock_MeetsThePlane()
		{
			Component plane = null;
			yield return PlaneInFlight((one, _) => plane = one);
			yield return Until(() => Get<float>(plane, "SecondsLeft") > 2.5f, 40);
			Time.timeScale = 1;
			Assert.IsNotNull(Call(GameType("BirdStrike"), "Send", plane, Frame));
			Assert.IsFalse(Get<bool>(plane, "IsInTrouble"));
			yield return Until(() => Get<bool>(plane, "IsInTrouble"), 3, "They missed each other");
		}

		[UnityTest]
		public IEnumerator BirdsAlsoFindAPlane_BetweenAirportsCloseTogether()
		{
			var coast = Shores(Here);
			yield return Build("Airport", coast[1] - 1.5f);
			var across = Shores(There);
			float near = across.OrderBy(shore => ArcRange.Distance(shore, coast[1], Frame.Circumference)).First();
			yield return Build("Airport", near == across[0] ? near + 1.5f : near - 1.5f);
			yield return Until(() => All("Airliner").Length == 1, 5);
			Time.timeScale = 2;
			Call(Game.GetComponent("AirAccidents"), "SummonBirds");
			yield return Until(() => All("BirdStrike").Length == 1, 40, "No birds came");
			var plane = All("Airliner").Single();
			yield return Until(() => Get<bool>(plane, "IsInTrouble"), 3, "They missed each other");
		}

		[UnityTest]
		public IEnumerator AShotDownHelicopter_LeavesItsPeopleAshore_AndIsReplaced()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			Equip(Made, "Helipad");
			var helicopter = All("Citizens.Vehicle").Single();
			Component patient = null;
			yield return Outside(Middle(There), one => patient = one);
			Call(Stats(patient), "TakeDamage", 80f);
			yield return Until(() => Get<bool>(patient, "inBuilding") && Land.IsSea(ArcOf(helicopter)) && IsInTheAir(helicopter), 90);
			var pilot = People("Citizen_PublicServant_Paramedic").Single();
			Call(helicopter, "BringDown");
			yield return Until(() => !Get<bool>(patient, "inBuilding"), 5);
			foreach (var person in new[] { patient, pilot })
			{
				Assert.AreEqual("Incapacitated", StatusOf(person));
				Assert.IsFalse(Land.IsSea(ArcOf(person)));
				Assert.IsTrue(person.transform.GetChild(0).gameObject.activeSelf);
			}
			yield return null;
			yield return null;
			Assert.IsFalse(IsSeen(helicopter), "It is back already");
			Assert.IsFalse(Get<bool>(helicopter, "IsFree"));
			yield return Until(() => Get<bool>(helicopter, "IsFree"), 65);
			Assert.IsTrue(IsSeen(helicopter));
			Assert.AreEqual("Deck", helicopter.transform.parent.name);
		}

		[UnityTest]
		public IEnumerator AShotDownPilot_WalksHome()
		{
			NeedStaff(false);
			yield return Build(MilitaryBase, Middle(Here));
			Equip(Made, "Helipad");
			var jet = All("Military.FighterJet").Single();
			Call(GameType("EventHandler"), "TriggerBlockZilla", Enum.Parse(GameType("EventCategory"), "Blockzilla"),
				(Vector2)Frame.ToWorld(new PlanetCoord(Middle(Here) + 4f, 0)), Resources.Load<GameObject>("Events/Blockzilla"), true);
			yield return Until(() => IsInTheAir(jet) && ArcRange.Distance(ArcOf(jet), Middle(Here), Frame.Circumference) > 2f, 40);
			var pilot = Get<Component>(jet, "Driver");
			Call(jet, "BringDown");
			yield return Until(() => !Get<bool>(pilot, "inBuilding"), 5);
			Assert.AreEqual("Incapacitated", StatusOf(pilot));
			foreach (var monster in All("BlockZillaBehaviour"))
				Object.Destroy(monster.gameObject);
			float fell = ArcOf(pilot);
			Call(Stats(pilot), "Recover", 100f);
			yield return new WaitForSeconds(.2f);
			Assert.IsFalse(Get<bool>(pilot, "inBuilding"), "They vanished where they woke up");
			yield return Until(() => Get<bool>(pilot, "inBuilding"), 60, "They never came home");
			Assert.Greater(ArcRange.Distance(fell, ArcOf(pilot), Frame.Circumference), 1f);
			yield return Until(() => Get<bool>(jet, "IsFree"), 65);
			Assert.IsTrue(IsSeen(jet));
		}

		[UnityTest]
		public IEnumerator AThunderstorm_ThrowsBoltsAndPasses()
		{
			yield return new WaitForSeconds(2);
			Call(Game.GetComponent("AirAccidents"), "SummonStorm");
			yield return Until(() => All("Thunderstorm").Length == 1, 2);
			yield return Until(() => GameObject.Find("Lightning") != null, 15, "No lightning");
			yield return Until(() => All("Thunderstorm").Length == 0, 50);
		}
	}
}
#endif
