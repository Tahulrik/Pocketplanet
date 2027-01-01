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
		static float Money(Component person) => Get<float>(Stats(person), "MoneyAmount");
		static object Wealth(Component building) => Get<object>(building, "Wealth");
		static bool IsStopped(Component person) => Get<bool>(ActionOf(person), "actionPaused");
		static Component SendMobster(Component hideout) =>
			(Component)Call(GameType("Citizens.Citizen_Criminal_Mafia"), "SpawnAt", hideout);

		[UnityTest]
		public IEnumerator ARobberTakesACitizensMoney_AndKeepsNothing()
		{
			Component victim = null, robber = null;
			yield return Mug((person, criminal) => (victim, robber) = (person, criminal));
			float before = Money(victim) + Get<float>(ActionOf(robber), "RobbedMoney");
			yield return Until(() => Get<float>(ActionOf(robber), "RobbedMoney") > 10, 30);
			Assert.AreEqual(before - Get<float>(ActionOf(robber), "RobbedMoney"), Money(victim), .1f);
			Assert.AreEqual(0, Money(robber));
			yield return Until(() => robber == null, 120, "The robber never left");
			Assert.AreEqual(before - 50, Money(victim), .1f);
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
			if (target == "shop")
				Set(building, "moneyAmount", 200f);
			var mobster = SendMobster(Home);
			Set(mobster, "PayingChance", 1f);
			yield return Until(() => Get<List<GameObject>>(building, "PeopleInside").Contains(mobster.gameObject), 60);
			Assert.IsTrue(Get<bool>(mobster, "committedCrime"));
			yield return Until(() => Get<bool>(Wealth(building), "IsSettling"), 20);
			Assert.AreEqual(40, Get<float>(Wealth(building), "Value") - Get<float?>(Wealth(building), "goal"), 3f);
			if (target == "shop")
				Assert.AreEqual(180, Get<float>(building, "moneyAmount"), .1f);
			yield return Until(() => mobster == null, 60, "The mobster never left");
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
