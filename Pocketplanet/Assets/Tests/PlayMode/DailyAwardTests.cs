#if UNITY_EDITOR
using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class DailyAwardTests : TownTest
	{
		const int Hour = 3600;
		const long Now = 1800000000;

		object Income => Get<object>(Game, "Income");
		int Points => Get<int>(Game, "gamePoints");
		static object Award(int morale, float wealth) => Call(GameType("DailyAward"), "For", morale, wealth);
		static int Rate(int worth) => (int)Call(GameType("PointRates"), "PerHour", worth);
		object Bank => Object.FindAnyObjectByType(GameType("BankEventHandler"));
		static int Worth(Component building) => (int)Call(GameType("BuildingWorth"), "Of", building);
		static int StandingWorth => (int)Call(GameType("BuildingWorth"), "OfStandingCity", Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(GameType("Buildings.Building"))));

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

		void SilenceTheBank() => ((Behaviour)Bank).enabled = false;

		void Earn(float minutes)
		{
			for (float passed = 0; passed < minutes; passed += .5f)
				Call(Income, "Advance", 30f);
		}

		[TestCase(-50, 0)]
		[TestCase(20, 10)]
		[TestCase(50, 15)]
		public void TheEconomyPart_FollowsTheBudget(int morale, int expected) =>
			Assert.AreEqual(expected, Get<int>(Award(morale, 0), "Economy"));

		[TestCase(-100, 0)]
		[TestCase(0, 5)]
		[TestCase(60, 8)]
		[TestCase(100, 10)]
		public void TheWealthPart_FollowsTheWealthOfTheCity(float wealth, int expected) =>
			Assert.AreEqual(expected, Get<int>(Award(0, wealth), "Wealth"));

		[TestCase(-50, -100, 50)]
		[TestCase(50, 100, 75)]
		public void EvenThePoorestCity_GetsTheFlatPart(int morale, float wealth, int expected) =>
			Assert.AreEqual(expected, Get<int>(Award(morale, wealth), "Total"));

		[TestCase(1, 6)]
		[TestCase(20, 10)]
		[TestCase(60, 18)]
		[TestCase(500, 18)]
		public void ABiggerCity_EarnsFasterUpToALimit(int worth, int expected) => Assert.AreEqual(expected, Rate(worth));

		[Test]
		public void TodaysAward_ReplacesTodaysPoints_AndMissedDaysKeepTheirs()
		{
			var news = NewsOf(Award(20, 0), 3, -1, 3, 3);
			Assert.AreEqual(5, Call(news, "TakePoints"));
			Assert.AreEqual(Get<int>(Award(20, 0), "Total"), Get<int>(Call(news, "TakeAward"), "Total"));
			Assert.IsTrue(Get<bool>(news, "IsEmpty"));
		}

		[Test]
		public void AnUnpaidAward_SurvivesSaving_AndIsPaidOnce()
		{
			var saved = Make("Saving.SavedValues");
			Call(NewsOf(Award(50, 100), 3), "Save", saved);
			var reopened = Make("BankNews");
			Call(reopened, "Load", saved);
			Assert.AreEqual(75, Get<int>(Call(reopened, "TakeAward"), "Total"));

			saved = Make("Saving.SavedValues");
			Call(reopened, "Save", saved);
			var again = Make("BankNews");
			Call(again, "Load", saved);
			Assert.IsFalse(Get<bool>(again, "HasAward"));
		}

		[Test]
		public void AnUnpaidAward_IsAddedToTheNextOne()
		{
			var news = NewsOf(Award(20, 0), 3);
			Call(news, "Add", Days(3), Award(20, 0));
			Assert.AreEqual(130, Get<int>(Call(news, "TakeAward"), "Total"));
		}

		[TestCase(-1, false)]
		[TestCase(3, true)]
		public void OnlyALoss_ComesBeforeTheAward(int missed, bool awardFirst) =>
			Assert.AreEqual(awardFirst, Get<bool>(NewsOf(Award(20, 0), missed, 3), "IsAwardNext"));

		[UnityTest]
		public IEnumerator ALossFromMissedDays_LeavesTheAwardWhole()
		{
			yield return Build("Building_Small_Bank", Middle(Here) + 1.5f);
			var bank = Object.FindAnyObjectByType(GameType("BankEventHandler"));
			yield return Until(() => Get<int>(bank, "DayNumber") > 0, 60);
			var news = Get<object>(bank, "news");
			yield return Until(() => Get<bool>(news, "IsEmpty"), 60);
			Set(Game, "gamePoints", 3);
			Call(news, "Add", Days(-1, -1, -1, -1, -1, -1, 3), Award(-50, -100));
			yield return Until(() => Get<bool>(news, "IsEmpty"), 60);
			Assert.AreEqual(50, Points);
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
		public IEnumerator Time_KeepsBringingPoints_AndWaitsAtFullVaults()
		{
			SilenceTheBank();
			yield return Build("Building_Small_Bank", Middle(Here) + 1.5f);
			Set(Game, "gamePoints", 0);
			Earn(120);
			Assert.That(Points, Is.EqualTo(2 * Get<int>(Income, "PerHour")).Within(1));
			Earn(1200);
			Assert.AreEqual(100, Points);
			Set(Game, "gamePoints", 0);
			Call(Income, "Advance", 0f);
			Assert.AreEqual(0, Points, "Nothing was kept back while the vaults were full");
		}

		[TestCase(30, 0)]
		[TestCase(Hour / 2, .5f)]
		[TestCase(Hour, 1)]
		[TestCase(10 * Hour, 1)]
		[TestCase(-Hour, 0)]
		public void TimeAway_IsPaidOnce_UpToALimit(int seconds, float hours)
		{
			SilenceTheBank();
			Set(Game, "gamePoints", 0);
			Set(Income, "pot", 0f);
			Call(Income, "NoticeAbsence", Now);
			Set(Income, "secondsAway", 0f);
			Call(Income, "NoticeAbsence", Now + seconds);
			Call(Income, "Advance", 0f);
			int expected = Mathf.Min(10, Mathf.RoundToInt(Get<int>(Income, "PerHour") * hours));
			Assert.AreEqual(expected, Points);
			Call(Income, "NoticeAbsence", Now + seconds + 1);
			Call(Income, "Advance", 0f);
			Assert.AreEqual(expected, Points);
		}

		[UnityTest]
		public IEnumerator TimeAway_ComesAfterTheNewDay()
		{
			yield return Until(() => Get<int>(Bank, "DayNumber") > 0 && !Get<bool>(Bank, "OwesPoints"), 60);
			SilenceTheBank();
			Set(Income, "pot", 0f);
			Set(Game, "gamePoints", 0);
			((Behaviour)Bank).enabled = true;
			Set(Bank, "loadedDate", DateTime.Today.AddDays(-1));
			Set(Income, "secondsAway", (float)Hour);
			Call(Income, "Advance", 0f);
			Assert.AreEqual(0, Points, "The bank has not read the new day yet");
			Set(Bank, "loadedDate", DateTime.Today);
			Call(Get<object>(Bank, "news"), "Clear");
			Call(Income, "Advance", 0f);
			Assert.Greater(Points, 0);
		}

		[Test]
		public void TimeAway_SurvivesSaving_AndOlderSavesHaveNone()
		{
			Set(Income, "lastSeen", Now);
			Set(Income, "pot", .5f);
			Set(Income, "secondsAway", 90f);
			var saved = Make("Saving.SavedValues");
			Call(Income, "Save", saved);
			Call(Income, "Load", Make("Saving.SavedValues"));
			Call(Income, "NoticeAbsence", Now);
			Assert.AreEqual(0, Get<float>(Income, "secondsAway"));
			Call(Income, "Load", saved);
			Assert.AreEqual(.5f, Get<float>(Income, "pot"), .001f);
			Call(Income, "NoticeAbsence", Now + 100);
			Assert.AreEqual(190, Get<float>(Income, "secondsAway"), .001f);
		}

		[UnityTest]
		public IEnumerator TheLineBelowTheCounter_TellsWhatIsComing()
		{
			yield return Until(() => Get<int>(Bank, "DayNumber") > 0, 60);
			var forecast = Game.GetComponent(GameType("PointsForecast"));
			Set(Game, "gamePoints", 0);
			Call(forecast, "Refresh");
			Assert.AreEqual($"+{Get<int>(Income, "PerHour")} per hour", Get<Text>(forecast, "rate").text);
			StringAssert.StartsWith("New day +", Get<Text>(forecast, "newDay").text);
			Set(Game, "gamePoints", 500);
			Call(forecast, "Refresh");
			Assert.AreEqual("Vaults full", Get<Text>(forecast, "rate").text);
		}
	}
}
#endif
