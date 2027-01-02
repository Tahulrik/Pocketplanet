#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class FirstTipTests : TownTest
	{
		const int WordsInAPhrase = 3;

		Behaviour Tips => (Behaviour)Game.GetComponent(GameType("FirstTips"));
		object Progress => Get<object>(Tips, "Progress");
		static bool IsOpen => Get<bool>(GameType("TipDialog"), "IsOpen");
		static Component Dialog => (Component)Object.FindAnyObjectByType(GameType("TipDialog"));
		static string Words => string.Join(" ", Dialog.GetComponentsInChildren<Text>().Select(text => text.text));
		static object Kind(string name) => Enum.Parse(GameType("TipKind"), name);
		static IEnumerable<object> Kinds => Enum.GetValues(GameType("TipKind")).Cast<object>();
		bool HasSeen(string kind) => (bool)Call(Progress, "HasSeen", Kind(kind));

		string TextOf(object kind, bool handled)
		{
			var tip = Call(GameType("TipTexts"), "For", kind, Get<object>(Tips, "Answers"), handled);
			return Get<string>(tip, "Title") + ". " + Get<string>(tip, "Text");
		}

		// Tips stay away from tests that don't ask for them.
		void Begin()
		{
			Assert.IsFalse(Tips.enabled);
			Tips.enabled = true;
		}

		static IEnumerator Opens()
		{
			float end = Time.realtimeSinceStartup + 20f;
			while (!IsOpen && Time.realtimeSinceStartup < end)
				yield return null;
			Assert.IsTrue(IsOpen, "No tip came");
		}

		static IEnumerator Close()
		{
			Dialog.GetComponentInChildren<Button>().onClick.Invoke();
			yield return null;
			yield return null;
		}

		[UnityTest]
		public IEnumerator TheFirstFire_StopsTheGameOnce()
		{
			Begin();
			Call(Home, "StartFire");
			yield return Opens();
			Assert.AreEqual(0f, Time.timeScale);
			StringAssert.Contains("A fire station has crews", Words);
			Assert.IsFalse(HasSeen("Fire"));
			yield return Close();
			Assert.IsFalse(IsOpen);
			Assert.AreEqual(8f, Time.timeScale);
			Assert.IsTrue(HasSeen("Fire"));
			Assert.IsFalse((bool)Call(Tips, "IsAwaited", Kind("Fire")));
		}

		[UnityTest]
		public IEnumerator WithAFireStation_TheTextIsACompliment()
		{
			yield return Build(FireStation, Middle(Here) + 3f);
			Begin();
			Call(Home, "StartFire");
			yield return Opens();
			StringAssert.Contains("you planned for a fire station", Words);
			yield return Close();
		}

		[UnityTest]
		public IEnumerator WhatIsOverBeforeItCanBeShown_GetsNoTip()
		{
			Begin();
			Call(Home, "StartFire");
			Call(Home, "StopFire");
			yield return Until(() => false == IsOpen && Time.timeScale > 0f, 1f);
			yield return new WaitForSeconds(6f);
			Assert.IsFalse(IsOpen);
			Assert.IsFalse(HasSeen("Fire"));
		}

		[UnityTest]
		public IEnumerator WithoutPlantsForAWhile_TheBankIsShown()
		{
			yield return Build("Building_Small_Bank", Middle(Here) + 2f);
			Begin();
			yield return new WaitForSeconds(3f);
			Assert.AreEqual(0f, Get<float>(Progress, "WithoutUtilities"));
			foreach (Component plant in Object.FindObjectsByType(GameType("Buildings.UtilityPlant")))
				Object.Destroy(plant.gameObject);
			yield return null;
			Call(Game.GetComponent(GameType("TipWatch")), "LookForPlants", 119f);
			Assert.IsFalse(IsOpen);
			yield return Opens();
			StringAssert.Contains("neither power nor water", Words);
			yield return Close();
		}

		[UnityTest]
		public IEnumerator TheFirstCriminalDen_ExplainsHowToClearIt()
		{
			Begin();
			Assert.IsNotNull(Call(GameType("Buildings.CriminalHideout"), "Appear", false));
			yield return Opens();
			StringAssert.Contains("level 3 Dispatch room", Words);
			yield return Close();
			Assert.IsTrue(HasSeen("Hideout"));
		}

		[UnityTest]
		public IEnumerator TheFirstHero_IsShown_WithoutGivingAwayWhoItIs()
		{
			yield return Build(Shop, Middle(Here) + 2f);
			Component resident = null;
			yield return Outside(Middle(Here) + 1f, found => resident = found);
			LetGo(resident);
			Begin();
			Call(Progress, "MarkSeen", Kind("Fire"));
			Call(GameType("HeroIdentity"), "Assign", resident, false);
			Call(Home, "StartFire");
			yield return Opens();
			StringAssert.Contains("Who could it be?", Words);
			yield return Close();
			Assert.IsTrue(HasSeen("Hero"));
		}

		[UnityTest]
		public IEnumerator WhoeverBringsTheirHome_HasATipApartFromHotelGuests()
		{
			Begin();
			yield return Build("TimeMachine", Middle(Here) + 2f);
			yield return Opens();
			StringAssert.Contains("never book a hotel", Words);
			yield return Close();
			Assert.IsTrue(HasSeen("Character"));
			Assert.IsFalse(HasSeen("Guest"));
		}

		[UnityTest]
		public IEnumerator TheFirstHotelGuest_IsIntroduced()
		{
			yield return Build("TimeMachine", Middle(Here) + 2f);
			var home = Made;
			Begin();
			Call(Progress, "MarkSeen", Kind("Character"));
			var profile = Call(GameType("GuestProfile"), "Of", "Guest_Pip");
			Call(Call(GameType("Citizens.Citizen_Guest"), "Create", "Guest_Pip", profile, home), "BeginStay");
			yield return Opens();
			StringAssert.Contains("first celebrity", Words);
			yield return Close();
			Assert.IsTrue(HasSeen("Guest"));
		}

		[UnityTest]
		public IEnumerator WhatWasSeen_IsSaved()
		{
			yield return null;
			Call(Progress, "MarkSeen", Kind("Crime"));
			Progress.GetType().GetProperty("HasSwiped", Members).SetValue(Progress, true);
			var saved = Make("Saving.SavedValues");
			Call(Progress, "Save", saved);
			var reopened = Make("TipProgress");
			Call(reopened, "Load", saved);
			foreach (var kind in Kinds)
				Assert.AreEqual(kind.ToString() == "Crime", Call(reopened, "HasSeen", kind));
			Assert.IsTrue(Get<bool>(reopened, "HasSwiped"));
		}

		[Test]
		public void NoTwoTips_ShareAPhrase()
		{
			var phrases = Kinds.ToDictionary(kind => kind, kind => PhrasesOf(TextOf(kind, false) + ". " + TextOf(kind, true)));
			foreach (var one in phrases)
				foreach (var other in phrases.Where(other => !Equals(other.Key, one.Key)))
					CollectionAssert.IsEmpty(one.Value.Intersect(other.Value), $"{one.Key} and {other.Key}");
		}

		static HashSet<string> PhrasesOf(string text)
		{
			var words = Regex.Matches(text.ToLowerInvariant(), "[a-z']+").Select(match => match.Value).ToArray();
			return Enumerable.Range(0, words.Length - WordsInAPhrase + 1)
				.Select(start => string.Join(" ", words.Skip(start).Take(WordsInAPhrase))).ToHashSet();
		}
	}
}
#endif
