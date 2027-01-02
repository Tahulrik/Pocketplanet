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
	public class MilitaryBaseTests : TownTest
	{
		const string MilitaryBase = "Special_Building_MilitaryBase";
		const int BlockzillaOrder = 1;

		static Component[] Soldiers => People("Citizen_PublicServant_Soldier");
		static bool IsHome(Component soldier) => Get<bool>(soldier, "inBuilding") && ActionOf(soldier) == null;

		static Component Machine(string type) =>
			Object.FindObjectsByType(GameType("Military." + type)).Cast<Component>().FirstOrDefault();

		static int OrderOf(Component machine) => machine.GetComponent<SpriteRenderer>().sortingOrder;

		Component Summon(float arc)
		{
			var before = Object.FindObjectsByType(GameType("BlockZillaBehaviour")).Cast<Component>().ToArray();
			Call(GameType("EventHandler"), "TriggerBlockZilla", Enum.Parse(GameType("EventCategory"), "Blockzilla"),
				(Vector2)Frame.ToWorld(new PlanetCoord(arc, 0)), Resources.Load<GameObject>("Events/Blockzilla"), true);
			var monster = Object.FindObjectsByType(GameType("BlockZillaBehaviour")).Cast<Component>().Except(before).Single();
			monster.transform.position = Frame.ToWorld(new PlanetCoord(arc, 0));
			return monster;
		}

		IEnumerator BuildBase(float arc, params string[] modules)
		{
			yield return Build(MilitaryBase, arc);
			if (modules.Length == 0)
				yield break;
			Call(Made, "EnlargeCore");
			foreach (string module in modules)
				Call(Made, "EndModule", Enum.Parse(GameType("Buildings.StationModule"), module), true);
		}

		[TearDown]
		public void NeedNoStaff() => StaffingOffDuringTests.Switch(false);

		// So that residents look for work at the base. The plants keep running without staff.
		void SendPlantsOverseas()
		{
			foreach (Component plant in Object.FindObjectsByType(GameType("Buildings.UtilityPlant")))
			{
				Set(plant, "reserve", float.PositiveInfinity);
				plant.transform.position = Frame.ToWorld(new PlanetCoord(Shores(There)[0] + .3f, 0));
			}
		}

		static float Health(Component monster) => Get<float>(monster, "Health");

		// A new monster has no health until its first frame.
		static bool IsHurt(Component monster) => Health(monster) is > 0f and < 100f;

		[UnityTest]
		public IEnumerator SoldiersShootANearbyMonster_AndGoHomeWhenItIsGone()
		{
			yield return BuildBase(Middle(Here));
			var monster = Summon(Middle(Here) + 2);
			yield return Until(() => IsHurt(monster), 40);
			Assert.Greater(Soldiers.Length, 0);
			Object.Destroy(monster.gameObject);
			yield return Until(() => Soldiers.All(IsHome), 40);
		}

		[UnityTest]
		public IEnumerator NobodyFires_WhileItIsStillBehindThePlanet()
		{
			yield return BuildBase(Middle(Here));
			var monster = Summon(Middle(Here) + 1.8f);
			yield return Until(() => Soldiers.Length > 0, 2);
			while (Get<bool>(monster, "isSpawning"))
			{
				Assert.IsNull(GameObject.Find("Bullet"));
				yield return null;
			}
			Assert.AreEqual(100f, Health(monster));
		}

		[UnityTest]
		public IEnumerator ATankShellsFromADistance_InFrontOfTheMonster_AndRearmsAtHome()
		{
			yield return BuildBase(Middle(Here), "Garage");
			var tank = Machine("Tank");
			Assert.IsFalse(tank.GetComponent<SpriteRenderer>().enabled, "It waits in the garage");
			var monster = Summon(Middle(Here) + 4);
			yield return Until(() => Get<bool>(tank, "IsOut"), 10);
			yield return Until(() => GameObject.Find("Tank shell") != null, 40);
			Assert.Greater(OrderOf(tank), BlockzillaOrder);
			Assert.Greater(GameObject.Find("Tank shell").GetComponentInChildren<Renderer>().sortingOrder, BlockzillaOrder);
			Assert.Greater(ArcRange.Distance(ArcOf(tank), ArcOf(monster), Frame.Circumference), 1f);
			yield return Until(() => !Get<bool>(tank, "IsOut"), 90);
			Assert.IsFalse(Get<bool>(tank, "IsFree"), "It takes on ammunition first");
			Assert.Less(Health(monster), 100f);
		}

		[UnityTest]
		public IEnumerator TheRayOnlyWrecksADeployedTankAndReleasesItsDriver()
		{
			yield return BuildBase(Middle(Here), "Garage");
			var tank = Machine("Tank");
			Call(tank, "DisableByRay");
			Assert.IsFalse(Get<bool>(Get<object>(tank, "crash"), "IsLost"));
			Summon(Middle(Here) + 4);
			yield return Until(() => Get<bool>(tank, "Exposed"), 15);
			var driver = Get<Component>(tank, "Driver");
			Call(tank, "DisableByRay");
			Assert.IsFalse(Get<bool>(tank, "Exposed"));
			yield return Until(() => !Get<bool>(tank, "IsOut"), 5);
			Assert.IsTrue(Get<bool>(Get<object>(tank, "crash"), "IsLost"));
			Assert.IsFalse(Get<bool>(Get<object>(driver, "Travel"), "Riding"));
		}

		[UnityTest]
		public IEnumerator AJetCanRepelARaiderWithoutAMonster()
		{
			yield return BuildBase(Middle(Here), "Helipad");
			Assert.IsTrue((bool)Call(GameType("BuildingArrival"), "TryArrive", Get<object>(GameType("ArrivalGroup"), "Raid")));
			var ship = (Component)Object.FindAnyObjectByType(GameType("Buildings.AlienShip"));
			yield return Until(() => ship == null, 30);
			yield return Until(() => !Get<bool>(Machine("FighterJet"), "IsOut"), 30);
		}

		[UnityTest]
		public IEnumerator AJetCrossesTheSea_AndPassesInFrontOfTheMonsterAndBehindIt()
		{
			yield return BuildBase(Middle(Here), "Helipad");
			var jet = Machine("FighterJet");
			var monster = Summon(Middle(There));
			bool inFront = false, behind = false;
			yield return Until(() =>
			{
				if (ArcRange.Distance(ArcOf(jet), ArcOf(monster), Frame.Circumference) < .5f)
				{
					inFront |= OrderOf(jet) > BlockzillaOrder;
					behind |= OrderOf(jet) < BlockzillaOrder;
				}
				return inFront && behind;
			}, 60);
			yield return Until(() => IsHurt(monster), 30);
			yield return Until(() => !Get<bool>(jet, "IsOut"), 60);
			Assert.AreEqual("Deck", jet.transform.parent.name);
			yield return Until(() => Soldiers.All(IsHome), 10);
		}

		[UnityTest]
		public IEnumerator AMonsterOverseas_IsOutOfReachForSoldiersAndTanks()
		{
			yield return BuildBase(Middle(Here), "Garage");
			Summon(Middle(There));
			yield return new WaitForSeconds(6);
			Assert.IsEmpty(Soldiers);
			Assert.IsFalse(Get<bool>(Machine("Tank"), "IsOut"));
		}

		[UnityTest]
		public IEnumerator ATankCutOffFromHome_ReportsBack()
		{
			yield return BuildBase(Middle(Here), "Garage");
			var tank = Machine("Tank");
			var monster = Summon(Middle(Here) + 4);
			yield return Until(() => Get<bool>(tank, "IsOut"), 10);
			tank.GetType().BaseType.GetProperty("Arc", Members).SetValue(tank, Middle(There));
			yield return Until(() => !Get<bool>(tank, "IsOut"), 5);
			Assert.Greater(Health(monster), 0f);
		}

		[UnityTest]
		public IEnumerator AJetWhoseMonsterDies_FliesToTheNextOne()
		{
			yield return BuildBase(Middle(Here), "Helipad");
			var jet = Machine("FighterJet");
			var first = Summon(Middle(Here) + 3);
			yield return Until(() => Get<bool>(jet, "isCircling"), 30);
			Summon(Middle(There));
			yield return new WaitForSeconds(.6f);
			Object.Destroy(first.gameObject);
			float before = ArcOf(jet);
			yield return Until(() =>
			{
				float now = ArcOf(jet);
				float step = ArcRange.Distance(before, now, Frame.Circumference);
				before = now;
				Assert.LessOrEqual(step, 6f * Time.deltaTime + .1f);
				return !Get<bool>(jet, "IsOut") || OnLand(jet, There) && Get<bool>(jet, "isCircling");
			}, 60);
		}

		[UnityTest]
		public IEnumerator ATankTrip_GivesThePostBackToTheResident()
		{
			yield return BuildBase(Middle(Here) + 1, "Garage");
			StaffingOffDuringTests.Switch(true);
			SendPlantsOverseas();
			yield return Until(() => Get<bool>(Made, "HasFreeCrew"), 240, "Nobody came to work");
			var tank = Machine("Tank");
			var monster = Summon(Middle(Here) + 4);
			yield return Until(() => Get<bool>(tank, "IsOut"), 20);
			Object.Destroy(monster.gameObject);
			yield return Until(() => !Get<bool>(tank, "IsOut"), 60);
			yield return new WaitForSeconds(3);
			Assert.IsEmpty(Get<IDictionary>(Get<object>(Made, "roster"), "standIns"));
		}

		[UnityTest]
		public IEnumerator WhenTheBaseIsGone_ItsMachinesAreToo()
		{
			yield return BuildBase(Middle(Here), "Garage", "Helipad");
			Summon(Middle(Here) + 4);
			yield return Until(() => Get<bool>(Machine("Tank"), "IsOut") && Get<bool>(Machine("FighterJet"), "IsOut"), 20);
			Call(Made, "Kill");
			yield return Until(() => Machine("Tank") == null && Machine("FighterJet") == null, 20);
			Assert.IsEmpty(Soldiers);
		}

		[UnityTest]
		public IEnumerator TheArmoryMakesWeaponsStronger()
		{
			yield return BuildBase(Middle(Here));
			var armory = Get<IEnumerable>(Made, "InteriorRooms").Cast<object>().First();
			float before = (float)Call(Made, "Strengthen", 10f);
			Set(armory, "<IsUnderConstruction>k__BackingField", true);
			Call(armory, "FinishWork");
			Assert.Greater((float)Call(Made, "Strengthen", 10f), before);
		}
	}
}
#endif
