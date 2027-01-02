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
	public class GiantRobotTests : TownTest
	{
		const string Hangar = "RobotHangar";

		static Component Robot => (Component)Object.FindAnyObjectByType(GameType("Military.GiantRobot"));
		static bool IsStanding => Robot != null && Get<bool>(Robot, "IsStanding");
		static object Condition(Component hangar) => Get<object>(hangar, "Robot");
		static float HealthOf(Component hangar) => Get<float>(Condition(hangar), "Health");
		static string Look(Component hangar) => Get<SpriteRenderer>(hangar, "Facade").sprite.name;
		static float Health(Component monster) => Get<float>(monster, "Health");
		static void GodMode(bool on) => GameType("GodMode").GetProperty("Enabled", Members).SetValue(null, on);
		static void Protect(bool on) => GameType("GodMode").GetProperty("ProtectCity", Members).SetValue(null, on);
		static Component[] Hangars => Object.FindObjectsByType(GameType("Buildings.RobotHangar")).Cast<Component>().ToArray();

		static object Robots => GameType("ArrivalGroup").GetField("Robot", Members).GetValue(null);
		static bool Arrives() => (bool)Call(GameType("BuildingArrival"), "TryArrive", Robots);
		static bool IsExpected() => (bool)Call(GameType("BuildingArrival"), "IsExpected", Robots);

		[TearDown]
		public void LeaveGodMode()
		{
			GodMode(false);
			Protect(false);
		}

		Component Summon(float arc)
		{
			var before = Object.FindObjectsByType(GameType("BlockZillaBehaviour")).Cast<Component>().ToArray();
			Call(GameType("EventHandler"), "TriggerBlockZilla", Enum.Parse(GameType("EventCategory"), "Blockzilla"),
				(Vector2)Frame.ToWorld(new PlanetCoord(arc, 0)), Resources.Load<GameObject>("Events/Blockzilla"), true);
			var monster = Object.FindObjectsByType(GameType("BlockZillaBehaviour")).Cast<Component>().Except(before).Single();
			monster.transform.position = Frame.ToWorld(new PlanetCoord(arc, 0));
			return monster;
		}

		IEnumerator StartFight(Action<Component> found)
		{
			yield return Build(Hangar, Middle(Here));
			var monster = Summon(Middle(Here) + 3);
			found(monster);
			yield return Until(() => IsStanding, 30);
		}

		[UnityTest]
		public IEnumerator ItSleepsUntilAMonsterIsInSight()
		{
			yield return Build(Hangar, Middle(Here));
			yield return Until(Waits(3), 5);
			Assert.IsNull(Robot);
			var monster = Summon(Middle(Here) + 3);
			yield return null;
			while (Get<bool>(monster, "isSpawning"))
			{
				Assert.IsNull(Robot);
				yield return null;
			}
			yield return Until(() => Robot != null, 3);
			Assert.AreEqual("RobotHangarEmpty", Look(Made));
			Assert.IsFalse(Get<bool>(Made, "CanLeaveNow"));
		}

		static Func<bool> Waits(float seconds)
		{
			float end = Time.time + seconds;
			return () => Time.time >= end;
		}

		[UnityTest]
		public IEnumerator ItHurtsTheMonster_AndGoesHomeWhenItIsGone()
		{
			Component monster = null;
			yield return StartFight(found => monster = found);
			var clash = GameType("Clash");
			object Outcome(string name) => Enum.Parse(GameType("Outcome"), name);
			float before = Health(monster);
			Call(clash, "Contact", monster, Robot, false, Outcome("Block"));
			Assert.AreEqual(before, Health(monster));
			Call(clash, "Contact", monster, Robot, false, Outcome("Hit"));
			Assert.AreEqual(before - 20f, Health(monster), .001f);
			Call(clash, "Contact", monster, Robot, false, Outcome("Counter"));
			Assert.AreEqual(144f, HealthOf(Made), .001f);
			Assert.Less(ArcRange.Distance(ArcOf(Robot), ArcOf(monster), Frame.Circumference), 2f);
			Object.Destroy(monster.gameObject);
			yield return Until(() => Robot == null, 30);
			yield return null;
			yield return null;
			Assert.AreEqual(Hangar, Look(Made));
			Assert.IsTrue(Get<bool>(Made, "CanLeaveNow"));
		}

		[UnityTest]
		public IEnumerator KnockedOut_ItFliesHomeAndStaysThereUntilItIsRepaired()
		{
			yield return StartFight(_ => { });
			Call(Robot, "TakeHit", 1000f);
			Assert.IsFalse(IsStanding);
			yield return Until(() => Robot == null, 40);
			Assert.Less(HealthOf(Made), 90f);
			yield return Until(Waits(5), 8);
			Assert.IsNull(Robot);
			Call(Condition(Made), "Restore", 1000f);
			yield return Until(() => Robot != null, 3);
		}

		[UnityTest]
		public IEnumerator WithoutItsHangar_ItCanStillBeBeaten_AndLeavesForGood([Values(false, true)] bool protectedCity)
		{
			Component monster = null;
			yield return StartFight(found => monster = found);
			Call(Made, "Kill");
			yield return Until(() => Made == null, 8);
			Protect(protectedCity);
			Call(Robot, "TakeHit", 1000f);
			Assert.AreEqual(protectedCity, IsStanding);
			Object.Destroy(monster.gameObject);
			yield return Until(() => Robot == null, 30);
		}

		[UnityTest]
		public IEnumerator TwoRobots_DontGoAfterTheSameMonster()
		{
			yield return Build(Hangar, Middle(Here));
			yield return Build(Hangar, Middle(Here) + 2.5f);
			Summon(Middle(Here) - 3);
			yield return Until(() => IsStanding, 30);
			Assert.AreEqual(1, Object.FindObjectsByType(GameType("Military.GiantRobot")).Length);
		}

		[UnityTest]
		public IEnumerator AnArrival_IsReadyOnceItIsUp_AndIsTheOnlyOne()
		{
			Assert.IsTrue(Arrives());
			var hangar = Hangars.Single();
			yield return null;
			Assert.IsFalse(Get<bool>(hangar, "Ready"));
			yield return Until(() => Get<bool>(hangar, "Ready"), 8);
			Assert.AreEqual(Vector3.zero, hangar.transform.Find("Graphics").localPosition);
			for (int i = 0; i < 5; i++)
				yield return PlaceHome(Middle(Here));
			Assert.IsFalse(IsExpected());
			Object.Destroy(hangar.gameObject);
			yield return null;
			Assert.IsTrue(IsExpected());
		}

		[UnityTest]
		public IEnumerator AHangarLostWhileItRises_StopsRising()
		{
			Assert.IsTrue(Arrives());
			var hangar = Hangars.Single();
			yield return Until(Waits(2), 3);
			Call(hangar, "Kill");
			yield return null;
			yield return null;
			Assert.IsNull(hangar.GetComponent(GameType("Buildings.HangarRise")));
		}

		[UnityTest]
		public IEnumerator ASmallCity_GetsNoRobot()
		{
			yield return null;
			Assert.IsFalse(IsExpected());
		}

		[UnityTest]
		public IEnumerator TheDebugMenu_OnlyCallsItInGodMode()
		{
			Call(GameType("BuildingArrival"), "Summon", Robots);
			Assert.IsEmpty(Hangars);
			GodMode(true);
			Call(GameType("BuildingArrival"), "Summon", Robots);
			Call(GameType("BuildingArrival"), "Summon", Robots);
			Assert.AreEqual(1, Hangars.Length);
			yield return null;
		}

		[UnityTest]
		public IEnumerator TheHangar_NeedsNothing_AndCanBeLookedInto()
		{
			foreach (Component plant in Object.FindObjectsByType(GameType("Buildings.UtilityPlant")))
				Object.Destroy(plant.gameObject);
			yield return null;
			yield return Build(Hangar, Middle(Here));
			Assert.IsEmpty((ICollection)Call(GameType("Buildings.BuildingNeeds"), "Of", Made));
			Assert.IsTrue((bool)Call(GameType("CityInterior"), "HasInside", Made.gameObject));
			Assert.AreSame(Map("RobotHangar"), Map("RobotHangarEmpty"));
		}

		static object Map(string sprite) => Call(GameType("Buildings.FacadeMap"), "For", sprite);

		[UnityTest]
		public IEnumerator ASave_KeepsTheRobotsHealth()
		{
			yield return Build(Hangar, Middle(Here));
			Call(Condition(Made), "Restore", 50f);
			var saved = Make("Saving.SavedValues");
			Call(Made, "SaveUpgrades", saved);
			Call(Condition(Made), "Restore", 120f);
			Call(Made, "LoadUpgrades", saved);
			Assert.AreEqual(50f, HealthOf(Made), 3f);
		}
	}
}
#endif
