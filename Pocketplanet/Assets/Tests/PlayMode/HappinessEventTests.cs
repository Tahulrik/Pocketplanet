#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	/// <summary>Whatever happens to somebody changes their happiness once, and they keep the change.</summary>
	public class HappinessEventTests : TownTest
	{
		static Component Mood(Component person) => Get<Component>(person, "mood");
		static int Happiness(Component person) => Get<int>(Mood(person), "Happiness");
		static void Become(Component person, int happiness) => Set(Mood(person), "happiness", happiness);

		IEnumerator Resident(Action<Component> found)
		{
			yield return Outside(Middle(Here), found);
			yield return new WaitForSeconds(1.1f);
		}

		static object Saved() => Activator.CreateInstance(GameType("Saving.SavedValues"));
		static void Write(object saved, string name, int value) =>
			saved.GetType().GetMethod("Set", new[] { typeof(string), typeof(int) }).Invoke(saved, new object[] { name, value });

		[UnityTest]
		public IEnumerator Fainting_CostsTen_Once()
		{
			Component person = null;
			yield return Resident(found => person = found);
			Become(person, 20);
			Call(Stats(person), "TakeDamage", 9999f);
			Assert.AreEqual(10, Happiness(person));
			Call(Stats(person), "TakeDamage", 9999f);
			yield return new WaitForSeconds(5);
			Assert.AreEqual(10, Happiness(person), "Lying there costs nothing more");
			Call(Stats(person), "Recover", 100f);
			Assert.AreEqual(10, Happiness(person), "Waking up gives nothing back");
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
		public IEnumerator EverydayJoys_StopAtTheirLimit_AndNeverLowerAnybody()
		{
			Component person = null;
			yield return Resident(found => person = found);
			Become(person, 28);
			Call(Mood(person), "EnjoyHoliday", 6);
			Assert.AreEqual(30, Happiness(person));
			Become(person, 70);
			Call(Mood(person), "EnjoyHoliday", 6);
			Assert.AreEqual(70, Happiness(person));
		}

		[UnityTest]
		public IEnumerator LosingAHome_CostsFifteen_AndANewOneGivesTen()
		{
			Component person = null;
			yield return Resident(found => person = found);
			Become(person, 10);
			Call(Home, "Kill");
			Assert.AreEqual(-5, Happiness(person), "Demolished, so nobody saw a disaster");
			LetGo(person);
			yield return PlaceHome(Middle(Here) + 3);
			yield return Until(() => Get<Component>(person, "HomeBuilding") == Made, 60);
			Assert.AreEqual(5, Happiness(person));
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
			Become(person, 110);
			for (int i = 0; i < 3; i++)
			{
				var saved = Saved();
				Call(Mood(person), "Save", saved);
				Call(Mood(person), "Load", saved);
				Call(Mood(person), "KeepLiveMoods", 50, 3);
				Assert.AreEqual(110, Happiness(person));
			}
		}

		[UnityTest]
		public IEnumerator AnOlderSave_KeepsWhatWasFeltThen()
		{
			Component person = null;
			yield return Resident(found => person = found);
			yield return Build("Factory", ArcOf(Home) + 3f);
			var saved = Saved();
			Write(saved, "happinessPoints", 20);
			Call(Mood(person), "Load", saved);
			Call(Mood(person), "KeepLiveMoods", 22, 3);
			Assert.AreEqual(35, Happiness(person), "The budget and the smoke");
			yield return new WaitForSeconds(2);
			Assert.AreEqual(35, Happiness(person), "The smoke was counted already");
		}
	}
}
#endif
