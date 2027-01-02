#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	/// <summary>Good things are buffs that last until something bad happens. Bad things cost happiness once.</summary>
	public class HappinessEventTests : TownTest
	{
		static Component Mood(Component person) => Get<Component>(person, "mood");
		static int Happiness(Component person) => Get<int>(Mood(person), "Happiness");
		static void Become(Component person, int happiness) => Moods.Become(Mood(person), happiness);

		IEnumerator Resident(Action<Component> found)
		{
			yield return Outside(Middle(Here), found);
			yield return new WaitForSeconds(1.1f);
		}

		static object Kind(string name) => Enum.Parse(GameType("Citizens.BuffKind"), name);
		static void Enjoy(Component person, string kind, int strength, string source = "") => Call(Mood(person), "Enjoy", Kind(kind), source, strength);
		static int Buff(Component person, string kind) => (int)Call(Get<object>(Mood(person), "Buffs"), "Of", Kind(kind));

		static object Saved() => Activator.CreateInstance(GameType("Saving.SavedValues"));
		static void Write(object saved, string name, int value) =>
			saved.GetType().GetMethod("Set", new[] { typeof(string), typeof(int) }).Invoke(saved, new object[] { name, value });

		[UnityTest]
		public IEnumerator Fainting_TakesEveryBuff_ButNoDebuff()
		{
			Component person = null;
			yield return Resident(found => person = found);
			Become(person, 40);
			Call(Mood(person), "Suffer", 5);
			Call(Mood(person), "FeelBudget", -5);
			Assert.AreEqual(30, Happiness(person));
			Call(Stats(person), "TakeDamage", 9999f);
			Assert.AreEqual(0, Happiness(person));
			Call(Stats(person), "Recover", 100f);
			Assert.AreEqual(0, Happiness(person), "Waking up gives nothing back");
		}

		[UnityTest]
		public IEnumerator AMedicPuttingSomebodyToSleep_CostsNothing()
		{
			Component person = null;
			yield return Resident(found => person = found);
			Become(person, 20);
			var stats = Stats(person);
			Call(stats, "TakeDamage", Get<float>(stats, "Health") - 1f);
			Call(stats, "FallAsleep");
			Assert.AreEqual("Incapacitated", StatusOf(person));
			Assert.AreEqual(20, Happiness(person));
		}

		[UnityTest]
		public IEnumerator TheSameSource_NeverAddsUp_ButDifferentOnesDo()
		{
			Component person = null;
			yield return Resident(found => person = found);
			Become(person, 10);
			for (int i = 0; i < 5; i++)
				Enjoy(person, "Outings", 4, "Zoo");
			Assert.AreEqual(14, Happiness(person));
			Enjoy(person, "Outings", 4, "Casino");
			Assert.AreEqual(18, Happiness(person));
			Enjoy(person, "Outings", 8, "Zoo");
			Assert.AreEqual(22, Happiness(person), "A better time counts for the difference");
		}

		[UnityTest]
		public IEnumerator EnjoyingSomethingAgain_MakesUpForBadEvents_ButNotForOverspending()
		{
			Component person = null;
			yield return Resident(found => person = found);
			Become(person, 10);
			Enjoy(person, "Chats", 3);
			Call(Mood(person), "SufferRobbery");
			Call(Mood(person), "FeelBudget", -5);
			Assert.AreEqual(-2, Happiness(person));
			for (int i = 0; i < 10; i++)
				Enjoy(person, "Chats", 3);
			Assert.AreEqual(8, Happiness(person));
			Call(Mood(person), "FeelBudget", 5);
			Assert.AreEqual(13, Happiness(person));
		}

		[UnityTest]
		public IEnumerator LostShops_CountAgainAfterBuyingThere()
		{
			Component person = null;
			yield return Resident(found => person = found);
			yield return Build(Shop, Middle(Here) + 2);
			SellFood(Made);
			yield return new WaitForSeconds(1.1f);
			Assert.AreEqual(5, Buff(person, "Shops"));
			Call(Mood(person), "LoseBuffs");
			yield return new WaitForSeconds(1.1f);
			Assert.AreEqual(0, Buff(person, "Shops"), "It is still there, but nothing new");
			Call(Mood(person), "BuyAt", Get<int>(Made, "Kinds"));
			Assert.AreEqual(5, Buff(person, "Shops"));
		}

		[UnityTest]
		public IEnumerator Satellites_LiftWhoeverLivesHere_AndALostOneCostsItsShare()
		{
			Component person = null;
			yield return Resident(found => person = found);
			var life = Get<object>(Mood(person), "life");
			var buffs = Get<object>(Mood(person), "Buffs");
			Call(life, "NoticeSatellites", 2, buffs);
			Call(life, "NoticeSatellites", 2, buffs);
			Assert.AreEqual(6, Buff(person, "Satellites"));
			Call(life, "NoticeSatellites", 1, buffs);
			Assert.AreEqual(3, Buff(person, "Satellites"));
			Call(Mood(person), "LoseBuffs");
			Call(life, "NoticeSatellites", 1, buffs);
			Assert.AreEqual(0, Buff(person, "Satellites"));
			Call(life, "NoticeSatellites", 2, buffs);
			Assert.AreEqual(3, Buff(person, "Satellites"), "A new one");
		}

		[UnityTest]
		public IEnumerator ASatelliteAlreadyInOrbit_LiftsPeople_AlsoAfterTheyFaintedAndWentHome()
		{
			Component person = null;
			yield return Resident(found => person = found);
			var orbit = District("Orbit");
			Call(orbit, "IRocketLoad.Release", new PocketPlanet.Planet.PlanetCoord(ArcOf(Home), 7f));
			yield return new WaitForSeconds(1.1f);
			Assert.AreEqual(3, Buff(person, "Satellites"));
			var saved = Saved();
			Call(Mood(person), "LoseBuffs");
			Call(Mood(person), "Save", saved);
			Call(Mood(person), "Load", saved);
			yield return new WaitForSeconds(1.1f);
			Assert.AreEqual(0, Buff(person, "Satellites"), "Seen before, also after loading");
			Call(Mood(person), "EndVisit", false);
			Assert.AreEqual(0, Buff(person, "Satellites"));
			Call(Mood(person), "EndVisit", true);
			Assert.AreEqual(3, Buff(person, "Satellites"));
		}

		[UnityTest]
		public IEnumerator LosingAHome_CostsFifteen_AndTheNewOneGivesTen()
		{
			Component person = null;
			yield return Resident(found => person = found);
			yield return PlaceHome(Middle(Here) + 3);
			Set(Made, "MaxInhabitants", 50);
			Become(person, 10);
			Call(Home, "Kill");
			Assert.AreSame(Made, Get<Component>(person, "HomeBuilding"));
			Assert.AreEqual(5, Happiness(person), "Demolished, so nobody saw a disaster");
		}

		[UnityTest]
		public IEnumerator ADisasterNearby_CostsFive_AndASecondSoonAfterNothing()
		{
			Component person = null;
			yield return Resident(found => person = found);
			for (int i = 0; i < 2; i++)
			{
				yield return PlaceHome(Middle(Here) + 1.5f + i);
				Become(person, 10);
				Set(Made, "Health", 1f);
				Call(Made, "TakeDamage", 9999f);
				Assert.AreEqual(i == 0 ? 5 : 10, Happiness(person));
			}
		}

		[UnityTest]
		public IEnumerator Hunger_CountsOnce_AndOnlyWhereNoFoodIsSold()
		{
			Component person = null;
			yield return Resident(found => person = found);
			var life = Get<object>(Mood(person), "life");
			Set(Get<object>(person, "Needs"), "nextMeal", Time.time - 61f);
			Assert.AreEqual(10, Call(life, "NoticeTroubles", 1f));
			Assert.AreEqual(0, Call(life, "NoticeTroubles", 600f));
			yield return Build(Shop, Middle(Here) + 2);
			SellFood(Made);
			Call(life, "NoticeTroubles", 121f);
			Assert.AreEqual(0, Call(life, "NoticeTroubles", 1f), "They can eat as soon as they have time");
		}

		[UnityTest]
		public IEnumerator Hunger_IsNotForgottenByLoading()
		{
			Component person = null;
			yield return Resident(found => person = found);
			var life = Get<object>(Mood(person), "life");
			var needs = Get<object>(person, "Needs");
			Set(needs, "nextMeal", Time.time - 61f);
			Call(life, "NoticeTroubles", 1f);
			for (int i = 0; i < 4; i++)
			{
				var saved = Saved();
				Call(needs, "Save", saved);
				Call(needs, "Load", saved);
				Assert.AreEqual(0, Call(life, "NoticeTroubles", 45f));
			}
		}

		[UnityTest]
		public IEnumerator TheBudget_LiftsEverybodyByFiftyAtMost_WheneverTheyMovedIn()
		{
			Component person = null;
			yield return Resident(found => person = found);
			Become(person, 10);
			for (int day = 0; day < 30; day++)
				Call(Mood(person), "FeelBudget", 5);
			Assert.AreEqual(60, Happiness(person));
			var saved = Saved();
			Call(Mood(person), "Save", saved);
			Call(Mood(person), "Load", saved);
			Call(Mood(person), "FeelBudget", 5);
			Assert.AreEqual(60, Happiness(person), "Loading does not start it over");
			for (int day = 0; day < 30; day++)
				Call(Mood(person), "FeelBudget", -5);
			Assert.AreEqual(-40, Happiness(person));
		}

		[UnityTest]
		public IEnumerator ASavedMood_ComesBackAsItWas_AsOftenAsItIsLoaded()
		{
			Component person = null;
			yield return Resident(found => person = found);
			Become(person, 10);
			Enjoy(person, "Guests", 3, "Doctor Who 11.2");
			Enjoy(person, "SpaceStation", 30);
			Call(Mood(person), "Suffer", 4);
			Call(Mood(person), "FeelBudget", -5);
			for (int i = 0; i < 3; i++)
			{
				var saved = Saved();
				Call(Mood(person), "Save", saved);
				Become(person, 77);
				Call(Mood(person), "Load", saved);
				Call(Mood(person), "KeepOldHappiness", 50, null);
				Assert.AreEqual(34, Happiness(person));
				Assert.AreEqual(3, Buff(person, "Guests"));
			}
		}

		[UnityTest]
		public IEnumerator ASaveWithoutBuffs_KeepsItsHappiness([Values(-60, 10, 35, 100)] int happiness)
		{
			Component person = null;
			yield return Resident(found => person = found);
			yield return Build(Shop, Middle(Here) + 2);
			var saved = Saved();
			Write(saved, "happinessPoints", happiness);
			Write(saved, "knownShops", Get<int>(Made, "Kinds"));
			Write(saved, "fromBudget", -15);
			Call(Mood(person), "Load", saved);
			Call(Mood(person), "KeepOldHappiness", 50, null);
			Assert.AreEqual(happiness, Happiness(person));
			Assert.AreEqual(5, Buff(person, "Shops"));
			Assert.AreEqual(-15, Get<int>(Mood(person), "Budget"));
			yield return new WaitForSeconds(1.1f);
			Assert.AreEqual(happiness, Happiness(person));
		}

		[UnityTest]
		public IEnumerator JoysFromAnOldSave_DoNotCountTwice()
		{
			Component person = null;
			yield return Resident(found => person = found);
			var saved = Saved();
			Write(saved, "happinessPoints", 14);
			Write(saved, "knownShops", 0);
			Call(Mood(person), "Load", saved);
			Call(Mood(person), "KeepOldHappiness", 0, null);
			Enjoy(person, "Chats", 3);
			Assert.AreEqual(14, Happiness(person));
			Enjoy(person, "Outings", 4, "Zoo");
			Assert.AreEqual(17, Happiness(person));
		}

		[UnityTest]
		public IEnumerator ManyBadEvents_NeverNeedMoreThanTheWayBackFromTheBottom()
		{
			Component person = null;
			yield return Resident(found => person = found);
			Become(person, 100);
			for (int i = 0; i < 40; i++)
				Call(Mood(person), "Suffer", 10);
			Assert.AreEqual(-100, Happiness(person));
			Call(Mood(person), "LoseBuffs");
			Call(Mood(person), "MoveIntoNewHome");
			Assert.AreEqual(-90, Happiness(person));
		}

		[UnityTest]
		public IEnumerator AnOlderSave_KeepsWhatWasFeltThen()
		{
			Component person = null;
			yield return Resident(found => person = found);
			yield return Build("Factory", ArcOf(Home) + 3f);
			yield return new WaitForSeconds(1.1f);
			var saved = Saved();
			Write(saved, "happinessPoints", 20);
			Call(Mood(person), "Load", saved);
			Call(Mood(person), "KeepOldHappiness", 25, null);
			Assert.AreEqual(35, Happiness(person), "The budget and the smoke");
			yield return new WaitForSeconds(2);
			Assert.AreEqual(35, Happiness(person), "The smoke was counted already");
		}
	}
}
#endif
