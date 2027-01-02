#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class DailyEventTests : TownTest
	{
		static object Rule(string kind) => Get<Array>(GameType("EventRule"), "All").Cast<object>()
			.Single(rule => Get<object>(rule, "Kind").ToString() == kind);

		static object Reopen(object source)
		{
			var values = Make("Saving.SavedValues");
			Call(source, "Save", values);
			var copy = Make(source.GetType().Name);
			Call(copy, "Load", values);
			return copy;
		}

		static void Spend(object day, string kind)
		{
			var rule = Rule(kind);
			Assert.IsTrue((bool)Call(day, "Allows", rule, 0m), kind);
			Call(day, "Spend", rule);
		}

		[Test]
		public void EveryWeekBalancesSeverityEvenAcrossReloads()
		{
			var day = Make("DailyEvents");
			var random = new Random(224);
			for (int week = 0; week < 3; week++)
			{
				int positive = 0, negative = 0;
				var moods = new string[7];
				for (int i = 0; i < 7; i++)
				{
					Call(day, "Begin", 1m, random);
					moods[i] = Get<string>(day, "Mood");
					int gains = Get<int>(day, "PositiveLeft");
					int losses = Get<int>(day, "NegativeLeft");
					Assert.AreEqual(4, gains + losses);
					positive += gains;
					negative += losses;
					for (int j = 0; j < gains; j++)
						Spend(day, "Grant");
					for (int j = 0; j < losses; j++)
						Spend(day, "Fee");
					Assert.IsTrue(Get<bool>(day, "Finished"));
					day = Reopen(day);
				}
				Assert.AreEqual(14, positive);
				Assert.AreEqual(14, negative);
				CollectionAssert.AreEquivalent(new[] { "Good", "Good", "Bad", "Bad", "Neutral", "Neutral", "Neutral" }, moods);
			}
		}

		[Test]
		public void TwoSmallGainsBalanceOneRobberyAndUseUpTheAttackForTheWeek()
		{
			var day = Make("DailyEvents");
			var random = new Random(87);
			Call(day, "SetLogin", true, -.25m);
			Call(day, "Begin", -.25m, random);
			Assert.AreEqual("Neutral", Get<string>(day, "Mood"));
			Spend(day, "WealthGain");
			Spend(day, "WealthGain");
			Assert.IsFalse((bool)Call(day, "Allows", Rule("Meteor"), -1m));
			var robbery = Rule("Robber");
			Assert.IsTrue((bool)Call(day, "Allows", robbery, -.25m));
			Call(day, "Spend", robbery);
			Assert.IsTrue(Get<bool>(day, "Finished"));
			day = Reopen(day);
			for (int i = 1; i <= 7; i++)
			{
				Call(day, "Begin", -.5m, random);
				Assert.AreEqual(i == 7, Call(day, "Allows", Rule("Meteor"), -.5m));
			}
		}

		[Test]
		public void SwitchingAfterAnEventChangesEligibilityWithoutRefillingTheDay()
		{
			var day = Make("DailyEvents");
			var random = new Random(17);
			Call(day, "Begin", -.5m, random);
			Call(day, "SetLogin", true, -.5m);
			Assert.AreEqual("Bad", Get<string>(day, "Mood"));
			Spend(day, "WealthLoss");
			Call(day, "SetLogin", false, -.5m);
			Assert.AreEqual(1, Get<int>(day, "PositiveLeft"));
			Assert.AreEqual(2, Get<int>(day, "NegativeLeft"));
			day = Reopen(day);
			Call(day, "Begin", .5m, random);
			Call(day, "SetLogin", true, .5m);
			Assert.AreEqual("Good", Get<string>(day, "Mood"));
			Assert.AreEqual(4, Get<int>(day, "PositiveLeft"));
			Assert.AreEqual(3, Get<int>(day, "NegativeLeft"));
			Spend(day, "WealthGain");
			Assert.IsFalse((bool)Call(day, "Allows", Rule("Meteor"), .5m));
			Call(day, "SetLogin", false, .5m);
			Assert.IsTrue((bool)Call(day, "Allows", Rule("Meteor"), .5m));
			Call(day, "SetLogin", true, .5m);
			day = Reopen(day);
			Assert.IsTrue(Get<bool>(day, "LoggedIn"));
			Assert.AreEqual(3, Get<int>(day, "PositiveLeft"));
			Assert.AreEqual(3, Get<int>(day, "NegativeLeft"));
		}

		[TestCase("Grant", 10)]
		[TestCase("Fee", -10)]
		[TestCase("Home", 50)]
		[TestCase("ShopUpgrade", 25)]
		[TestCase("NeededShop", 100)]
		[TestCase("Robber", -25)]
		[TestCase("Extortion", -40)]
		[TestCase("CriminalDen", -75)]
		[TestCase("FamilyHideout", -100)]
		[TestCase("HideoutCleared", 25)]
		[TestCase("Meteor", -50)]
		[TestCase("Demotion", -50)]
		[TestCase("Abandonment", -300)]
		[TestCase("Festival", 25)]
		[TestCase("CleanPlant", 50)]
		public void SavingsCutoffsIncludeTheBoundary(string kind, int percent)
		{
			var rule = Rule(kind);
			Assert.IsTrue((bool)Call(rule, "MeetsSavings", percent / 100m));
			Assert.IsFalse((bool)Call(rule, "MeetsSavings", (percent - Math.Sign(percent)) / 100m));
			Assert.IsFalse((bool)Call(rule, "MeetsSavings", -percent / 100m));
		}

		[TestCase("Festival", 40f)]
		[TestCase("CleanPlant", 60f)]
		public void BothCityReadingsMustQualify(string kind, float threshold)
		{
			var rule = Rule(kind);
			Assert.IsTrue((bool)Call(rule, "MeetsCity", threshold, threshold, 5));
			Assert.IsFalse((bool)Call(rule, "MeetsCity", threshold - 1, 100f, 5));
			Assert.IsFalse((bool)Call(rule, "MeetsCity", 100f, threshold - 1, 5));
			Assert.IsFalse((bool)Call(rule, "MeetsCity", 100f, 100f, 0));
		}

		[UnityTest]
		public IEnumerator APlayedDayAfterTimeAwayAddsExactlyFourToTheUnspentScore()
		{
			var bank = Object.FindAnyObjectByType(GameType("BankEventHandler"));
			yield return Until(() => Get<int>(bank, "DayNumber") > 0, 60);
			Call(bank, "SetLogin", true);
			var day = Get<object>(bank, "Events");
			Spend(day, "WealthGain");
			int Remaining() => Get<int>(day, "PositiveLeft") + Get<int>(day, "NegativeLeft");
			Assert.AreEqual(3, Remaining());
			var later = DateTime.Today.AddDays(8);
			Call(bank, "LoadToday", later);
			Assert.AreEqual(7, Remaining());
			Call(bank, "LoadToday", later);
			Assert.AreEqual(7, Remaining());
		}

		[UnityTest]
		public IEnumerator DeliverySpendsOnlyTheRemainingScoreAndRemembersTheWait()
		{
			var delivery = Make("EventDelivery");
			var day = Get<object>(delivery, "Today");
			Call(day, "SetLogin", true, .5m);
			Call(delivery, "Begin", .5m);
			for (int i = 0; i < 3; i++)
				Spend(day, "WealthGain");
			Assert.AreEqual("Wealth down: 1", Call(delivery, "Deliver", Game, .5m));
			Assert.IsTrue(Get<bool>(day, "Finished"));
			var reopened = Reopen(delivery);
			Assert.AreEqual(45f, Get<float>(reopened, "wait"));
			Assert.IsNull(Call(reopened, "Deliver", Game, .5m));
			yield return null;
		}

		[UnityTest]
		public IEnumerator AFreeClearanceUsesEventScoreOnlyWhenItFindsASite()
		{
			var delivery = Make("EventDelivery");
			var day = Get<object>(delivery, "Today");
			Call(day, "SetLogin", true, .25m);
			Call(delivery, "Begin", .25m);
			var rule = Rule("HideoutCleared");
			int points = Get<int>(Game, "gamePoints");
			Assert.IsNull(Call(delivery, "TryDeliver", rule, Game));
			Assert.AreEqual(2, Get<int>(day, "PositiveLeft"));
			Call(GameType("Buildings.CriminalHideout"), "Establish", Home, 0);
			Assert.IsNotNull(Call(delivery, "TryDeliver", rule, Game));
			Assert.IsNull(Get<object>(Home, "Hideout"));
			Assert.AreEqual(0, Get<int>(day, "PositiveLeft"));
			Assert.AreEqual(points, Get<int>(Game, "gamePoints"));
			yield return null;
		}

		[UnityTest]
		public IEnumerator AnImpossibleCrimeKeepsTheProtectionForARealAttack()
		{
			Object.Destroy(Home.gameObject);
			yield return null;
			var guests = Get<object>(GameType("CityGuests"), "Current");
			Call(guests, "LearnPlan");
			object Try(string kind) => Call(GameType("BudgetEffects"), "TryStart", Get<object>(Rule(kind), "Kind"), Game);
			Assert.IsNull(Try("Robber"));
			Assert.AreEqual(1, Get<int>(guests, "FoiledAttacks"));
			Assert.AreEqual("Attack called off", Try("Meteor"));
			Assert.AreEqual(0, Get<int>(guests, "FoiledAttacks"));
		}

		[UnityTest]
		public IEnumerator TheBankCanSwitchBackWithoutPayingAgain()
		{
			yield return Build("Building_Small_Bank", Middle(Here) + 1.5f);
			var bank = Object.FindAnyObjectByType(GameType("BankEventHandler"));
			yield return Until(() => Get<int>(bank, "DayNumber") > 0, 60);
			int number = Get<int>(bank, "DayNumber");
			var news = Get<object>(bank, "news");
			bool pending = Get<bool>(news, "HasAward");
			var day = Get<object>(bank, "Events");
			int initial = Get<int>(day, "PositiveLeft");
			Assert.IsTrue((bool)Call(GameType("BankDialog"), "Open", Made));
			Button Find(string name) => Object.FindObjectsByType<Button>().Single(button => button.name == name);
			Assert.IsFalse(Get<bool>(day, "LoggedIn"));
			Find("Account tab").onClick.Invoke();
			Assert.IsTrue(Get<bool>(day, "LoggedIn"));
			Assert.AreEqual("Good", Get<string>(day, "Mood"));
			var saved = Make("Saving.SavedValues");
			Call(bank, "Save", saved);
			Find("Log out").onClick.Invoke();
			Assert.IsFalse(Get<bool>(day, "LoggedIn"));
			Assert.AreEqual(initial, Get<int>(day, "PositiveLeft"));
			Assert.AreEqual(number, Get<int>(bank, "DayNumber"));
			Assert.AreEqual(pending, Get<bool>(news, "HasAward"));
			Find("Close bank").onClick.Invoke();
			Call(bank, "Load", saved);
			Assert.IsTrue(Get<bool>(day, "LoggedIn"));
			yield return null;
		}
	}
}
#endif
