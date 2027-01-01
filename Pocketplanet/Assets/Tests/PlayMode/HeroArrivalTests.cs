#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class HeroArrivalTests : TownTest
	{
		static readonly DateTime FirstDay = new(2027, 1, 30);

		static int DaysNeeded => Get<int>(GameType("HeroRules"), "Days");
		static int Heroes => Object.FindObjectsByType(GameType("Citizen_Blockman")).Length;
		Component Arrival => Game.GetComponent(GameType("HeroArrival"));

		void CountDays(int from, int count)
		{
			for (int day = from; day < from + count; day++)
				Call(Arrival, "CountDay", FirstDay.AddDays(day));
		}

		static void GodMode(bool on) => GameType("GodMode").GetProperty("Enabled", Members).SetValue(null, on);

		[TearDown]
		public void LeaveGodMode() => GodMode(false);

		[UnityTest]
		public IEnumerator ThePlayer_CanOnlyPlaceHimInGodMode()
		{
			yield return null;
			var card = Object.FindObjectsByType(GameType("DragObjectToWorld"), FindObjectsInactive.Include).Cast<Component>()
				.Single(one => Get<string>(Get<object>(one, "Info"), "Name") == "Blockman").transform.parent.gameObject;
			foreach (bool on in new[] { false, true, false })
			{
				GodMode(on);
				yield return null;
				yield return null;
				Assert.AreEqual(on, card.activeSelf);
			}
		}

		[TestCase(20, 80f, 75f, true)]
		[TestCase(19, 100f, 100f, false)]
		[TestCase(50, 79f, 100f, false)]
		[TestCase(50, 100f, 74f, false)]
		public void ACity_HasToBeBigHappyAndWealthy(int buildings, float happiness, float wealth, bool enough) =>
			Assert.AreEqual(enough, Call(GameType("HeroRules"), "AreMet", buildings, happiness, wealth));

		[UnityTest]
		public IEnumerator HeComesOnTheLastDay_AndOnlyOnce()
		{
			CountDays(0, DaysNeeded - 1);
			Assert.AreEqual(0, Heroes);
			CountDays(DaysNeeded - 1, 1);
			yield return null;
			Assert.AreEqual(1, Heroes);
		}

		[UnityTest]
		public IEnumerator OneDay_CountsOnce()
		{
			for (int i = 0; i < DaysNeeded * 2; i++)
				CountDays(0, 1);
			yield return null;
			Assert.AreEqual(0, Heroes);
		}

		[UnityTest]
		public IEnumerator ASkippedDay_CountsAgainOnTheSameDate()
		{
			for (int i = 0; i < DaysNeeded; i++)
			{
				Assert.AreEqual(0, Heroes);
				Call(Arrival, "BeginDay");
				CountDays(0, 1);
			}
			yield return null;
			Assert.AreEqual(1, Heroes);
		}

		[UnityTest]
		public IEnumerator ACityThatEarnedHim_GetsHimBack()
		{
			CountDays(0, DaysNeeded);
			var saved = Make("Saving.SavedValues");
			Call(Arrival, "Save", saved);
			foreach (Component hero in Object.FindObjectsByType(GameType("Citizen_Blockman")))
				Object.Destroy(hero.gameObject);
			yield return null;
			Assert.AreEqual(0, Heroes);
			Call(Arrival, "Load", saved);
			yield return null;
			Assert.AreEqual(1, Heroes);
		}

		[UnityTest]
		public IEnumerator DaysAreKept_ButNotAHeroFromGodMode()
		{
			Call(GameType("EventHandler"), "SpawnBlockman", Resources.Load<GameObject>("Events/Blockman"), Vector2.up * 2f);
			CountDays(0, DaysNeeded - 1);
			var saved = Make("Saving.SavedValues");
			Call(Arrival, "Save", saved);
			Assert.AreEqual(DaysNeeded - 1, Call(saved, "Whole", "days", 0));
			Assert.IsFalse((bool)Call(saved, "Flag", "earned"));
			yield return null;
		}
	}
}
#endif
