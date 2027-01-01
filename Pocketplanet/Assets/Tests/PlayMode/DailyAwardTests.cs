#if UNITY_EDITOR
using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class DailyAwardTests : TownTest
	{
		const int DailyLimit = 5;

		object Income => Get<object>(Game, "Income");
		int Points => Get<int>(Game, "gamePoints");
		static object Award(int morale, int worth) => Call(GameType("DailyAward"), "For", morale, worth);
		static int Worth(Component building) => (int)Call(GameType("BuildingWorth"), "Of", building);
		static int StandingWorth => (int)Call(GameType("BuildingWorth"), "OfStandingCity");

		static object Days(params int[] points)
		{
			var day = typeof(ValueTuple<,>).MakeGenericType(typeof(int), GameType("BudgetEvent"));
			var days = Array.CreateInstance(day, points.Length);
			for (int i = 0; i < points.Length; i++)
				days.SetValue(Activator.CreateInstance(day, points[i], Enum.ToObject(GameType("BudgetEvent"), 0)), i);
			return days;
		}

		static object NewsOf(object award, params int[] points)
		{
			var news = Make("BankNews");
			Call(news, "Add", Days(points), award);
			return news;
		}

		void SilenceTheBank() => ((Behaviour)Object.FindAnyObjectByType(GameType("BankEventHandler"))).enabled = false;

		void Earn(float minutes)
		{
			for (float passed = 0; passed < minutes; passed += .5f)
				Call(Income, "Advance", 30f);
		}

		[TestCase(-50, 1)]
		[TestCase(5, 6)]
		[TestCase(50, 10)]
		public void TheEconomyPart_FollowsTheBudget(int morale, int expected) =>
			Assert.AreEqual(expected, Get<int>(Award(morale, 0), "Economy"));

		[TestCase(1, 0)]
		[TestCase(8, 4)]
		[TestCase(20, 10)]
		[TestCase(200, 10)]
		public void TheBuildingsPart_GrowsWithTheCityUpToALimit(int worth, int expected) =>
			Assert.AreEqual(expected, Get<int>(Award(0, worth), "Buildings"));

		[Test]
		public void TodaysAward_ReplacesTodaysPoints_AndMissedDaysKeepTheirs()
		{
			var news = NewsOf(Award(5, 8), 3, -1, 3, 3);
			Assert.AreEqual(5, Call(news, "TakePoints"));
			Assert.AreEqual(10, Get<int>(Call(news, "TakeAward"), "Total"));
			Assert.IsTrue(Get<bool>(news, "IsEmpty"));
		}

		[Test]
		public void AnUnpaidAward_SurvivesSaving_AndIsPaidOnce()
		{
			var saved = Make("Saving.SavedValues");
			Call(NewsOf(Award(50, 20), 3), "Save", saved);
			var reopened = Make("BankNews");
			Call(reopened, "Load", saved);
			Assert.AreEqual(20, Get<int>(Call(reopened, "TakeAward"), "Total"));

			saved = Make("Saving.SavedValues");
			Call(reopened, "Save", saved);
			var again = Make("BankNews");
			Call(again, "Load", saved);
			Assert.IsFalse(Get<bool>(again, "HasAward"));
		}

		[Test]
		public void AnUnpaidAward_IsAddedToTheNextOne()
		{
			var news = NewsOf(Award(5, 8), 3);
			Call(news, "Add", Days(3), Award(5, 8));
			Assert.AreEqual(20, Get<int>(Call(news, "TakeAward"), "Total"));
		}

		[TestCase(-1, false)]
		[TestCase(3, true)]
		public void OnlyALoss_ComesBeforeTheAward(int missed, bool awardFirst) =>
			Assert.AreEqual(awardFirst, Get<bool>(NewsOf(Award(5, 8), missed, 3), "IsAwardNext"));

		[UnityTest]
		public IEnumerator ALossFromMissedDays_LeavesTheAwardWhole()
		{
			var bank = Object.FindAnyObjectByType(GameType("BankEventHandler"));
			yield return Until(() => Get<int>(bank, "DayNumber") > 0, 60);
			var news = Get<object>(bank, "news");
			yield return Until(() => Get<bool>(news, "IsEmpty"), 60);
			Set(Game, "gamePoints", 3);
			Call(news, "Add", Days(-1, -1, -1, -1, -1, -1, 3), Award(5, 6));
			yield return Until(() => Get<bool>(news, "IsEmpty"), 60);
			Assert.AreEqual(9, Points);
			StringAssert.Contains("Daily award", Get<string>(bank, "Outcome"));
		}

		[UnityTest]
		public IEnumerator BiggerBuildingsAreWorthMore_AndConnectionsNothing()
		{
			Assert.AreEqual(1, Worth(Home));
			yield return Place(Get<GameObject[]>(Game, "LargeHouses")[0], Middle(There));
			Assert.AreEqual(3, Worth(Made));
			yield return Build("BunkerEntrance", Middle(Here) + 1.5f);
			Assert.AreEqual(0, Worth(Made));
		}

		[UnityTest]
		public IEnumerator AnAbandonedHome_IsWorthNothing()
		{
			int before = StandingWorth;
			Assert.IsTrue((bool)Call(Home, "TryAbandon"));
			Assert.AreEqual(before - 1, StandingWorth);
			yield return null;
		}

		[UnityTest]
		public IEnumerator Buildings_EarnUpToTheDailyLimit_AndGoOnTheNextDay()
		{
			SilenceTheBank();
			Call(Income, "BeginDay");
			Set(Game, "gamePoints", 0);
			yield return Build("Building_Small_Bank", Middle(Here) + 1.5f);
			Earn(200);
			Assert.AreEqual(DailyLimit, Points);
			Call(Income, "BeginDay");
			Earn(20);
			Assert.Greater(Points, DailyLimit);
		}

		[UnityTest]
		public IEnumerator FullVaults_MakeTheIncomeWait()
		{
			SilenceTheBank();
			Call(Income, "BeginDay");
			Set(Game, "gamePoints", 10);
			Earn(200);
			Assert.AreEqual(10, Points);
			Assert.AreEqual(0, Get<int>(Income, "EarnedToday"));
			Set(Game, "gamePoints", 0);
			Earn(20);
			Assert.Greater(Points, 0);
			yield return null;
		}

		[Test]
		public void WhatWasEarnedToday_IsSaved()
		{
			Set(Income, "<EarnedToday>k__BackingField", 7);
			Set(Income, "pot", .5f);
			var saved = Make("Saving.SavedValues");
			Call(Income, "Save", saved);
			Set(Income, "<EarnedToday>k__BackingField", 0);
			Set(Income, "pot", 0f);
			Call(Income, "Load", saved);
			Assert.AreEqual(7, Get<int>(Income, "EarnedToday"));
			Assert.AreEqual(.5f, Get<float>(Income, "pot"), .001f);
		}
	}
}
#endif
