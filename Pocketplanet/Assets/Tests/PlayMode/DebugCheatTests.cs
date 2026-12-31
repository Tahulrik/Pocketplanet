#if UNITY_EDITOR
using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class DebugCheatTests : TownTest
	{
		static void SetGodMode(bool on) => GameType("GodMode").GetProperty("Enabled", Members).SetValue(null, on);

		[TearDown]
		public void LeaveGodMode() => SetGodMode(false);

		[UnityTest]
		public IEnumerator GodModeKeepsBuildingsWholeAndOutOfTheFlames()
		{
			SetGodMode(true);
			float health = Get<float>(Home, "Health");
			Call(Home, "TakeDamage", 9999f);
			Call(Home, "StartFire");
			Assert.AreEqual(health, Get<float>(Home, "Health"));
			Assert.IsFalse(Get<bool>(Home, "IsOnFire"));

			SetGodMode(false);
			Call(Home, "TakeDamage", 1f);
			Assert.Less(Get<float>(Home, "Health"), health);
			yield break;
		}

		[UnityTest]
		public IEnumerator GodModeProtectsResidentsButNotRobbers()
		{
			Component person = null;
			yield return Outside(Middle(Here), found => person = found);
			var robber = (Component)Call(Home, "SpawnRobber");
			yield return null;
			SetGodMode(true);
			Call(Stats(person), "TakeDamage", 9999f);
			Call(Stats(robber), "TakeDamage", 9999f);
			Assert.AreEqual("Alive", StatusOf(person));
			Assert.AreEqual("Incapacitated", StatusOf(robber));
		}

		[UnityTest]
		public IEnumerator AFixedHappinessHoldsForEveryoneUntilItIsReleased()
		{
			Component person = null;
			yield return Outside(Middle(Here), found => person = found);
			var mood = Get<object>(Game, "Mood");
			mood.GetType().GetProperty("BudgetMorale").SetValue(mood, 10);
			int own = Get<int>(Get<object>(person, "mood"), "Happiness");
			var level = mood.GetType().GetProperty("Fixed", Members);
			level.SetValue(mood, 100);
			Assert.AreEqual(100, Get<int>(Get<object>(person, "mood"), "Happiness"));
			Assert.AreEqual(100, Get<int>(mood, "Happiness"));
			level.SetValue(mood, null);
			Assert.AreEqual(own, Get<int>(Get<object>(person, "mood"), "Happiness"));
		}

		[UnityTest]
		public IEnumerator AFixedWealthReachesEveryBuildingAndOutlastsEvents()
		{
			var growth = Game.GetComponent(GameType("Buildings.WealthGrowth"));
			var wealth = Get<object>(Home, "Wealth");
			growth.GetType().GetProperty("Fixed", Members).SetValue(growth, Enum.Parse(GameType("Buildings.WealthLevel"), "Wealthy"));
			Assert.AreEqual(4f, Get<float>(wealth, "Value"));
			Call(wealth, "Lower");
			Call(growth, "Advance", 1f);
			Assert.AreEqual(4f, Get<float>(wealth, "Value"));
			Assert.IsFalse(Get<bool>(wealth, "IsSettling"));
			yield break;
		}

		[UnityTest]
		public IEnumerator UnlimitedFundsSpendNothingAndGiveTheOldBalanceBack()
		{
			Call(Game, "AddGamePoints", 5);
			int before = Get<int>(Game, "gamePoints");
			Call(Game, "SetUnlimitedFunds", true);
			int unlimited = Get<int>(Game, "gamePoints");
			Call(Game, "SpendGamePoint", 500);
			Assert.AreEqual(unlimited, Get<int>(Game, "gamePoints"));
			Call(Game, "AddGamePoints", 2);
			Call(Game, "SetUnlimitedFunds", false);
			Assert.AreEqual(before + 2, Get<int>(Game, "gamePoints"));
			yield break;
		}
	}
}
#endif
