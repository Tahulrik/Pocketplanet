#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class BankNewsTests : TownTest
	{
		static readonly DateTime Today = new(2027, 1, 10);

		static object DayPlayed(int index, int date) =>
			Activator.CreateInstance(GameType("PlayedDay"), BindingFlags.Instance | BindingFlags.NonPublic, null, new object[] { index, date }, null);

		static int[] DaysSince(int index, int date) =>
			((IEnumerable)Call(DayPlayed(index, date), "NumbersUntil", Today, 411)).Cast<int>().ToArray();

		static string[] Bearable(params string[] events)
		{
			var type = GameType("BudgetEvent");
			var all = Array.CreateInstance(type, events.Length);
			for (int i = 0; i < events.Length; i++)
				all.SetValue(Enum.Parse(type, events[i]), i);
			return ((IEnumerable)Call(GameType("BankNews"), "Bearable", all)).Cast<object>().Select(happening => happening.ToString()).ToArray();
		}

		[Test]
		public void ANewCityBeginsWithTheFirstDay() => CollectionAssert.AreEqual(new[] { 1 }, DaysSince(0, 0));

		[Test]
		public void EveryMissedDayIsRead() => CollectionAssert.AreEqual(new[] { 10, 11, 12 }, DaysSince(8, 20270107));

		[Test]
		public void TheSameDayBringsNothingNew() => CollectionAssert.IsEmpty(DaysSince(8, 20270110));

		[Test]
		public void AfterSkippedDays_TheNextRealDayBringsTheOneAfterThem()
		{
			object day = DayPlayed(8, 20270109);
			for (int skipped = 0; skipped < 3; skipped++)
				day = Call(day, "Skip", 411);
			CollectionAssert.AreEqual(new[] { 13 }, ((IEnumerable)Call(day, "NumbersUntil", Today, 411)).Cast<int>());
			Assert.IsTrue((bool)Call(day, "Covers", Today.AddDays(-1)));
		}

		[Test]
		public void AfterTheLastDay_SkippingBeginsAgain() =>
			Assert.AreEqual(1, Get<int>(Call(DayPlayed(410, 20270110), "Skip", 411), "Number"));

		[UnityTest]
		public IEnumerator EachSkippedDay_PaysItsAward()
		{
			var bank = Object.FindAnyObjectByType(GameType("BankEventHandler"));
			yield return Until(() => Get<int>(bank, "DayNumber") > 0, 60);
			var news = Get<object>(bank, "news");
			yield return Until(() => Get<bool>(news, "IsEmpty"), 60);
			int day = Get<int>(bank, "DayNumber");
			for (int skipped = 1; skipped <= 2; skipped++)
			{
				Set(Game, "gamePoints", 0);
				Assert.IsTrue((bool)Call(bank, "SkipDay"));
				Assert.AreEqual(day + skipped, Get<int>(bank, "DayNumber"));
				yield return Until(() => !Get<bool>(news, "HasAward"), 10);
				Assert.Greater(Get<int>(Game, "gamePoints"), 0);
			}
		}

		[Test]
		public void AfterYearsAwayTheLastDayReadIsTheDayReached()
		{
			var days = DaysSince(8, 20250101);
			Assert.AreEqual(411, days.Length);
			Assert.AreEqual(Get<int>(Call(DayPlayed(8, 20250101), "Next", Today, 411), "Number"), days[^1]);
		}

		[Test]
		public void EveryEventHappensInOrder() => CollectionAssert.AreEqual(new[] { "Home", "ShopUpgrade", "Demotion", "Home" },
			Bearable("Home", "ShopUpgrade", "None", "Demotion", "Home"));

		[Test]
		public void OnlyTheNewestAttackHappens() => CollectionAssert.AreEqual(new[] { "Home", "Meteor", "Demotion" },
			Bearable("Home", "Robber", "Extortion", "Meteor", "Demotion"));

		[UnityTest]
		public IEnumerator NewsArriveOneAfterAnotherAndOnlyOnce()
		{
			var bank = Object.FindAnyObjectByType(GameType("BankEventHandler"));
			yield return Until(() => Get<int>(bank, "DayNumber") > 0, 60);
			var news = Get<object>(bank, "news");
			yield return Until(() => Get<bool>(news, "IsEmpty"), 60);
			// Without a bank there is room for only a few points.
			Set(Game, "gamePoints", 0);
			Set(news, "points", 2);
			var events = Get<object>(news, "events");
			Call(events, "Enqueue", Enum.Parse(GameType("BudgetEvent"), "Home"));
			yield return Until(() => Get<int>(Game, "gamePoints") == 2, 60);
			Assert.IsFalse(Get<bool>(news, "IsEmpty"), "The event waits for its turn");

			var saved = Make("Saving.SavedValues");
			Call(bank, "Save", saved);
			var reopened = Make("BankNews");
			Call(reopened, "Load", saved);
			Assert.AreEqual(0, Call(reopened, "TakePoints"));
			Assert.AreEqual("Home", Call(reopened, "TakeEvent").ToString());

			yield return Until(() => Get<bool>(news, "IsEmpty"), 60);
			Assert.IsNotNull(Object.FindAnyObjectByType(GameType("Buildings.Building_ConstructionSite")));
		}
	}
}
#endif
