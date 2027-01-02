#if UNITY_EDITOR
using System;
using System.Collections;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class DebugCheatTests : TownTest
	{
		static void SetGodMode(bool on) => GameType("GodMode").GetProperty("Enabled", Members).SetValue(null, on);
		static void Protect(bool on) => GameType("GodMode").GetProperty("ProtectCity", Members).SetValue(null, on);

		[TearDown]
		public void LeaveGodMode()
		{
			SetGodMode(false);
			Protect(false);
		}

		[UnityTest]
		public IEnumerator ProtectionIsIndependentOfGodMode([Values(false, true)] bool tools)
		{
			SetGodMode(tools);
			Protect(true);
			float health = Get<float>(Home, "Health");
			Call(Home, "TakeDamage", 9999f);
			Call(Home, "StartFire");
			Assert.AreEqual(health, Get<float>(Home, "Health"));
			Assert.IsFalse(Get<bool>(Home, "IsOnFire"));

			Protect(false);
			Call(Home, "TakeDamage", 1f);
			Assert.Less(Get<float>(Home, "Health"), health);
			yield break;
		}

		[UnityTest]
		public IEnumerator ProtectionKeepsResidentsSafeButNotRobbers()
		{
			Component person = null;
			yield return Outside(Middle(Here), found => person = found);
			var robber = (Component)Call(Home, "SpawnRobber");
			yield return null;
			Protect(true);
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
			Moods.Become(Get<object>(person, "mood"), 20);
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
			growth.GetType().GetProperty("Fixed", Members).SetValue(growth, 100f);
			Assert.AreEqual(100f, Get<float>(wealth, "Value"));
			Call(wealth, "Lower");
			Call(growth, "Advance", 1f);
			Assert.AreEqual(100f, Get<float>(wealth, "Value"));
			growth.GetType().GetProperty("Fixed", Members).SetValue(growth, null);
			Assert.Less(Get<float>(wealth, "Value"), 100f);
			yield break;
		}

		[UnityTest]
		public IEnumerator AFixedHourHoldsUntilItIsReleased()
		{
			yield return null;
			var hour = GameType("TestTime").GetProperty("Hour", Members);
			var sky = Call(GameType("Buildings.Daylight"), "For", PlanetHost.Active);
			var place = (Vector2)(((Component)sky).transform.position + Camera.main.transform.up);
			foreach (float chosen in new[] { 270f, 90f, 180f })
			{
				hour.SetValue(null, chosen);
				yield return new WaitForSeconds(1);
				Assert.AreEqual(chosen, (float)Call(sky, "HourAt", place), 1f);
			}
			hour.SetValue(null, null);
			yield return new WaitForSeconds(1);
			Assert.AreNotEqual(180f, (float)Call(sky, "HourAt", place), "The sun moves again");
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
