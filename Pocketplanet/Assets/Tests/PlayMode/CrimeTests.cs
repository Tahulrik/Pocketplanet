#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class CrimeTests : TownTest
	{
		static int Level(Component person) => Get<int>(Get<object>(person, "Wealth"), "Level");
		static object Wealth(Component building) => Get<object>(building, "Wealth");
		static bool IsStopped(Component person) => Get<bool>(ActionOf(person), "actionPaused");
		static Component SendMobster(Component hideout) =>
			(Component)Call(GameType("Citizens.Citizen_Criminal_Mafia"), "SpawnAt", hideout);

		[UnityTest]
		public IEnumerator ARobberOnlyMakesTheirVictimUnhappier()
		{
			Component victim = null, robber = null;
			yield return Mug((person, criminal) => (victim, robber) = (person, criminal));
			int before = Level(victim);
			yield return Until(() => Get<float>(robber, "Rest") > 0, 120);
			Assert.IsTrue(robber != null);
			Assert.IsFalse(Get<bool>(Get<object>(robber, "Offences"), "Ready"));
			Call(robber, "PlanCrime");
			Assert.IsNull(ActionOf(robber));
			Assert.AreEqual(before, Level(victim));
			Assert.IsFalse(IsStopped(victim));
		}

		[UnityTest]
		public IEnumerator AVictimGoesOn_WhenTheRobber([Values("is gone", "is stunned")] string robberState)
		{
			Component victim = null, robber = null;
			yield return Mug((person, criminal) => (victim, robber) = (person, criminal));
			Assert.IsTrue(IsStopped(victim));
			if (robberState == "is gone")
				Object.Destroy(robber.gameObject);
			else
				SetAction(robber, "StunAction", robber, robber.gameObject, 20f, Vector2.zero, ActionOf(robber));
			yield return null;
			yield return null;
			Assert.IsFalse(IsStopped(victim));
		}

		[UnityTest]
		public IEnumerator AVictimOfTwoRobbers_StaysPutForTheOther()
		{
			Component victim = null, robber = null;
			yield return Mug((person, criminal) => (victim, robber) = (person, criminal));
			var other = (Component)Call(Home, "SpawnRobber");
			SetAction(other, "RobPersonAction", other, victim);
			yield return Until(() => Get<bool>(other, "committedCrime"), 10);
			Object.Destroy(robber.gameObject);
			yield return null;
			yield return null;
			Assert.IsTrue(other != null && IsStopped(victim));
		}

		[UnityTest]
		public IEnumerator ARobberWaitsUntilSomebodyComesOutside()
		{
			Component victim = null;
			yield return Outside(Middle(Here) + 1, person => victim = person);
			foreach (var person in People("Citizen_Civilian"))
			{
				Hold(person);
				Set(person, "inBuilding", true);
			}
			var robber = (Component)Call(Home, "SpawnRobber");
			yield return new WaitForSeconds(10);
			Assert.IsTrue(robber != null && !Get<bool>(robber, "committedCrime"));
			Set(victim, "inBuilding", false);
			yield return Until(() => Get<bool>(robber, "committedCrime"), 30);
		}

		[UnityTest]
		public IEnumerator AMobsterTakesAWealthLevel([Values("shop", "home")] string target)
		{
			if (target == "shop")
				yield return Build(Shop, Middle(Here) + 2);
			else
				yield return PlaceHome(Middle(Here) + 2);
			var building = Made;
			var mobster = SendMobster(Home);
			Set(mobster, "PayingChance", 1f);
			yield return Until(() => Get<List<GameObject>>(building, "PeopleInside").Contains(mobster.gameObject), 60);
			Assert.IsTrue(Get<bool>(mobster, "committedCrime"));
			yield return Until(() => Get<bool>(Wealth(building), "IsFalling"), 20);
			Assert.AreEqual(-40, Get<float>(Wealth(building), "push"), 3f);
			yield return Until(() => Get<float>(mobster, "Rest") > 0, 60);
			Assert.IsTrue(mobster != null);
			Assert.IsFalse(Get<bool>(Get<object>(mobster, "Offences"), "Ready"));
			Assert.IsFalse(Get<List<GameObject>>(building, "PeopleInside").Exists(person => person == null));
		}

		[UnityTest]
		public IEnumerator AMobsterGoneWhileStunnedInside_LeavesNoTrace()
		{
			yield return Build(Shop, Middle(Here) + 2);
			var inside = Get<List<GameObject>>(Made, "PeopleInside");
			var mobster = SendMobster(Home);
			yield return Until(() => inside.Contains(mobster.gameObject), 60);
			SetAction(mobster, "StunAction", mobster, mobster.gameObject, 20f, Vector2.zero, ActionOf(mobster));
			Object.Destroy(mobster.gameObject);
			yield return null;
			Assert.IsFalse(inside.Exists(person => person == null));
		}

		[UnityTest]
		public IEnumerator AMobsterOutOfJail_FindsSomethingToDo()
		{
			yield return Build(Shop, Middle(Here) + 2);
			var mobster = SendMobster(Home);
			yield return null;
			yield return null;
			Call(GameType("Buildings.CellBlock"), "Release", mobster);
			Assert.IsNotNull(ActionOf(mobster));
		}

		[UnityTest]
		public IEnumerator EachCrimeBringsItsOwnOffenderWithoutNeedingADen()
		{
			yield return Build(Shop, Middle(Here) + 2);
			yield return Until(() => People("Citizen_Civilian").Length > 0, 60);
			object Trigger(string name) => Call(GameType("BudgetEffects"), "TryStart", Enum.Parse(GameType("BudgetEvent"), name), Game);
			Assert.AreEqual("Robber arrived", Trigger("Robber"));
			Assert.AreEqual(0, People("Citizen_Criminal_Mafia").Length);
			Assert.AreEqual("Mafia arrived", Trigger("Extortion"));
			Assert.AreEqual(1, People("Citizen_Criminal_Mafia").Length);
			Assert.AreEqual(1, People("Citizen_Criminal_Robber").Length);
			Assert.IsNull(Get<object>(Home, "Hideout"));
		}

		[UnityTest]
		public IEnumerator EachSiteProtectsOnlyItsOwnRoleUntilPoliceClearIt()
		{
			yield return Build("Building_Special_ItalianRestaurant", Middle(Here) + 1);
			var restaurant = Made;
			yield return Until(() => People("Citizen_Civilian").Length > 0, 60);
			var first = People("Citizen_Civilian").First();
			var post = Make("Citizens.Jobs.JobPost", restaurant);
			Call(post, "Hire", first);
			var sites = GameType("Buildings.CriminalHideout");
			var den = Call(sites, "Establish", Home, 0);
			var family = Call(sites, "Establish", restaurant, 0);
			Assert.IsFalse((bool)Call(den, "Clear"));
			var newcomer = ((GameObject)Call(Home, "CreatePerson")).GetComponent(GameType("Citizens.Citizen_Civilian"));
			Assert.AreEqual("Robber", Get<string>(Get<object>(newcomer, "Crime"), "Title"));
			Call(post, "Hire", newcomer);
			Assert.AreEqual("Robber and mafia", Get<string>(Get<object>(newcomer, "Crime"), "Title"));
			var record = Get<object>(first, "Crime");
			Call(Get<object>(first, "Job"), "Quit");
			Call(record, "Serve", first);
			Assert.AreEqual("Robber and mafia", Get<string>(record, "Title"));
			yield return Build(Police, Middle(Here) - 1);
			Call(Game, "RestorePoints", 2);
			StationRoomsTests.Improve(Made, 1);
			Assert.IsFalse((bool)Call(den, "Clear"));
			Assert.AreEqual(2, Get<int>(Game, "gamePoints"));
			StationRoomsTests.Improve(Made, 1);
			Call(Game, "RestorePoints", 0);
			Assert.IsFalse((bool)Call(den, "Clear"));
			Call(Game, "RestorePoints", 2);
			Assert.IsTrue((bool)Call(den, "Clear"));
			Assert.IsFalse((bool)Call(den, "Clear"));
			Assert.AreEqual(1, Get<int>(Game, "gamePoints"));
			Assert.IsTrue(Get<bool>(record, "Robber"));
			Call(record, "Serve", first);
			Assert.AreEqual("Mafia", Get<string>(record, "Title"));
			Assert.IsTrue((bool)Call(family, "Clear"));
			Assert.AreEqual(0, Get<int>(Game, "gamePoints"));
			Call(record, "Serve", first);
			Assert.IsNull(Get<object>(first, "Crime"));
		}

		[UnityTest]
		public IEnumerator ThreeInterventionsRechargeTogetherAfterTheLastUse()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 60);
			var person = People("Citizen_Civilian").First();
			var hero = Call(GameType("HeroIdentity"), "Assign", person, false);
			var charges = Get<object>(hero, "Actions");
			Assert.IsTrue((bool)Call(charges, "UseAt", 100L));
			Assert.IsTrue((bool)Call(charges, "UseAt", 200L));
			var saved = Make("Saving.SavedValues");
			Call(charges, "Save", saved, "power");
			var loaded = Make("Citizens.SpecialActions", 3);
			Call(loaded, "Load", saved, "power");
			Assert.IsTrue((bool)Call(loaded, "UseAt", 300L));
			Call(loaded, "Save", saved, "power");
			Call(charges, "Load", saved, "power");
			Assert.IsFalse((bool)Call(charges, "UseAt", 300L + 86400 - 1));
			Assert.AreEqual(3, Call(charges, "RemainingAt", 300L + 86400));
		}

		[UnityTest]
		public IEnumerator TheMafiaOnlyComes_WhenThereIsSomethingToTake()
		{
			Assert.IsNull(Call(GameType("CrimeEvents"), "StartExtortion"));
			yield return Build(Shop, Middle(Here) + 2);
			Assert.AreEqual("Mafia arrived", Call(GameType("CrimeEvents"), "StartExtortion"));
			Assert.AreSame(Home, Get<Component>(People("Citizen_Criminal_Mafia")[0], "HomeBuilding"));
		}

		[UnityTest]
		public IEnumerator Extortion_TakesTheBuffsOfEverybodyInside_AndNobodyElses()
		{
			Component inside = null, outside = null;
			yield return Outside(Middle(Here), person => inside = person);
			yield return PlaceHome(Middle(Here) + 4);
			yield return Until(() => (outside = People("Citizen_Civilian").FirstOrDefault(one => one != inside)) != null, 60);
			yield return Build(Shop, Middle(Here) + 2);
			foreach (var person in new[] { inside, outside })
			{
				((Behaviour)Get<object>(person, "mood")).enabled = false;
				Moods.Become(Get<object>(person, "mood"), 40);
			}
			Get<IList>(Made, "PeopleInside").Add(inside.gameObject);
			var mobster = (Component)Call(GameType("Citizens.Citizen_Criminal_Mafia"), "SpawnAt", Home);
			SetAction(mobster, "ExtortBuildingAction", mobster, Made);
			yield return Until(() => Get<bool>(mobster, "committedCrime"), 60);
			Get<IList>(Made, "PeopleInside").Remove(inside.gameObject);
			Assert.AreEqual(10, Get<int>(Get<object>(inside, "mood"), "Happiness"));
			Assert.AreEqual(40, Get<int>(Get<object>(outside, "mood"), "Happiness"));
		}

		IEnumerator Mug(Action<Component, Component> begun)
		{
			Component victim = null;
			yield return Outside(Middle(Here) + 1, person => victim = person);
			var robber = (Component)Call(Home, "SpawnRobber");
			SetAction(robber, "RobPersonAction", robber, victim);
			yield return Until(() => Get<bool>(robber, "committedCrime"), 60);
			begun(victim, robber);
		}
	}
}
#endif
