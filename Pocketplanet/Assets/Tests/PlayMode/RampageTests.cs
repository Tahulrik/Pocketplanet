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
	public class RampageTests : TownTest
	{
		const float FarAway = 6f;

		Component Summon(float arc)
		{
			Event("TriggerBlockZilla", "Blockzilla", "Events/Blockzilla", arc);
			return Only("BlockZillaBehaviour");
		}

		Component SummonHero(float arc)
		{
			Event("TriggerBlockman", "BlockMan", "Events/Blockman", arc);
			return Only("Citizen_Blockman");
		}

		void Event(string trigger, string category, string prefab, float arc) =>
			Call(GameType("EventHandler"), trigger, Enum.Parse(GameType("EventCategory"), category),
				(Vector2)Frame.ToWorld(new PlanetCoord(arc, 0)), Resources.Load<GameObject>(prefab), true);

		static Component Only(string type) => Object.FindObjectsByType(GameType(type)).Cast<Component>().Single();
		static Component Caller(Component monster) => monster.GetComponentInChildren(GameType("Blockzilla_AnimationCaller"));
		static float Health(Component target) => Get<float>(target, "Health");
		static bool Burns(Component building) => Get<bool>(building, "IsOnFire");
		static bool IsIntercepted(Component monster) => Get<bool>(monster, "IsIntercepted");

		[UnityTest]
		public IEnumerator HeWalksToAHouse_AndBringsItDown()
		{
			var monster = Summon(ArcOf(Home) - FarAway);
			yield return Until(() => Home == null || Health(Home) <= 0f, 90, "The house still stands");
			Assert.Less(ArcRange.Distance(ArcOf(monster), Middle(Here), Frame.Circumference), 2f);
		}

		[UnityTest]
		public IEnumerator HeFinishesAStrongHouse_EvenWhenItIsTheLastOne()
		{
			foreach (Component plant in Object.FindObjectsByType(GameType("Buildings.UtilityPlant")))
				Object.Destroy(plant.gameObject);
			Set(Home, "MaxHealth", 450f);
			Set(Home, "Health", 450f);
			var monster = Summon(ArcOf(Home) - 1f);
			yield return Until(() => Home == null || Health(Home) <= 0f, 150, "The house still stands");
			yield return Until(() => monster == null, 200, "He is still here");
		}

		[UnityTest]
		public IEnumerator WhatHePasses_IsDamagedButStaysUp()
		{
			yield return Build(Shop, ArcOf(Home) - FarAway / 2);
			var passed = Made;
			var monster = Summon(ArcOf(Home) - FarAway);
			yield return null;
			yield return null;
			Set(Get<object>(monster, "hunt"), "prey", Home);
			yield return Until(() => ArcRange.Distance(ArcOf(monster), ArcOf(Home), Frame.Circumference) < 1.3f, 90);
			Assert.Less(Health(passed), Get<float>(passed, "MaxHealth") * .9f);
			Assert.Greater(Health(passed), Get<float>(passed, "MaxHealth") * .4f);
		}

		[UnityTest]
		public IEnumerator OneStrikeSetsSeveralHousesOnFire([Values("AttackParticle", "SpitFireball")] string strike)
		{
			yield return PlaceHome(Middle(Here) + 1f);
			var monster = Summon(Middle(Here) - 1f);
			yield return null;
			yield return null;
			Call(monster, "Face", 1f);
			if (strike == "SpitFireball")
				Call(Caller(monster), strike, 1.5f);
			else
				Call(Caller(monster), strike);
			yield return new WaitForSeconds(1.2f);
			Assert.IsTrue(Burns(Home) && Burns(Made));
			Assert.Less(Health(Home), Get<float>(Home, "MaxHealth"));
		}

		[UnityTest]
		public IEnumerator WithOnlyTheBankLeft_HeGoesBackToTheSea()
		{
			yield return TestTown.LoadNewGame();
			yield return null;
			yield return null;
			var bank = Only("Buildings.Building_Normal_Service_Bank");
			var monster = Summon(ArcOf(bank) - 1f);
			yield return Until(() => monster == null, 120, "He is still here");
			Assert.AreEqual(Get<float>(bank, "MaxHealth"), Health(bank));
			Assert.IsFalse(Burns(bank));
		}

		[UnityTest]
		public IEnumerator BlockmanIsKnockedOut_ComesRound_AndStepsInAgain()
		{
			Set(Home, "MaxHealth", 99999f);
			Set(Home, "Health", 99999f);
			var monster = Summon(ArcOf(Home) - FarAway);
			yield return Until(() => !Get<bool>(monster, "isSpawning"), 5);
			Set(monster, "Health", 99999f);
			var hero = SummonHero(ArcOf(monster));
			yield return Until(() => IsIntercepted(monster), 40, "He never stepped in");
			Set(Stats(hero), "Health", 1f);
			yield return Until(() => Get<bool>(Get<object>(hero, "knockout"), "IsOut"), 15, "He was not knocked out");
			Assert.IsFalse(IsIntercepted(monster));
			yield return new WaitForSeconds(4f);
			Assert.Less(HeightOf(hero), .1f);
			yield return Until(() => IsIntercepted(monster), 60, "He did not come back");
			Assert.Greater(Health(Stats(hero)), 60f);
		}

		[UnityTest]
		public IEnumerator UnlessSomeoneStepsIn_HeIgnoresBlockman()
		{
			var monster = Summon(ArcOf(Home) - FarAway);
			yield return Until(() => !Get<bool>(monster, "isSpawning"), 5);
			var hero = SummonHero(ArcOf(monster));
			((Behaviour)hero).enabled = false;
			float start = ArcOf(monster);
			yield return new WaitForSeconds(5f);
			Assert.Greater(ArcRange.SignedDelta(start, ArcOf(monster), Frame.Circumference), .5f);
		}

		[UnityTest]
		public IEnumerator TheFireService_PutsOutWhatHeLit()
		{
			NeedStaff(false);
			yield return Build(FireStation, Middle(Here) + 3f);
			var monster = Summon(Middle(Here) - 1f);
			yield return null;
			yield return null;
			Call(monster, "Face", 1f);
			Call(Caller(monster), "AttackParticle");
			Object.Destroy(monster.gameObject);
			Assert.IsTrue(Burns(Home));
			yield return Until(() => !Burns(Home), 90, "It still burns");
			Assert.Greater(Health(Home), 0f);
		}

		[UnityTest]
		public IEnumerator AMeteorOnAHighRoof_AlsoSetsTheLowHouseBesideItOnFire()
		{
			yield return Build("Tower_Small_1", ArcOf(Home) + 1f);
			var tower = Made;
			Call(Object.FindAnyObjectByType(GameType("MeteorHandler")), "SpawnMeteor", (Vector2)tower.transform.position);
			yield return Until(() => Burns(tower), 20);
			Assert.IsTrue(Burns(Home));
			Assert.Less(Health(Home), Get<float>(Home, "MaxHealth"));
		}

		static void NeedStaff(bool needed) => GameType("Citizens.Jobs.LabourMarket").GetProperty("StaffNeeded", Members).SetValue(null, needed);

		[TearDown]
		public void NeedStaffAgain() => NeedStaff(true);
	}
}
#endif
