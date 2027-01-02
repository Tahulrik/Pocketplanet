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
		static int Heroes => Object.FindObjectsByType(GameType("HeroIdentity")).Length;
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
			foreach (bool on in new[] { false, true, false })
			{
				GodMode(on);
				yield return null;
				yield return null;
				var cards = Object.FindObjectsByType(GameType("DragObjectToWorld")).Cast<Component>();
				Assert.AreEqual(on, cards.Any(one => Get<string>(Get<object>(one, "Info"), "Name") == "Blockman"));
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
			foreach (Component hero in Object.FindObjectsByType(GameType("HeroIdentity")))
				Object.Destroy(hero);
			yield return null;
			Assert.AreEqual(0, Heroes);
			Call(Arrival, "Load", saved);
			yield return null;
			Assert.AreEqual(1, Heroes);
		}

		[UnityTest]
		public IEnumerator OnlyOneResidentOfEachGenderCanHaveTheRole()
		{
			yield return StreetOfHomes();
			var people = People("Citizen_Civilian");
			Assert.GreaterOrEqual(people.Length, 3);
			for (int i = 0; i < 3; i++)
				Set(people[i].GetComponent(GameType("Citizen")), "gender", Enum.ToObject(GameType("Citizen+Gender"), i == 2 ? 1 : 0));
			var roles = GameType("HeroIdentity");
			Assert.AreEqual("Blockman", Get<string>(Call(roles, "Assign", people[0], false), "Title"));
			Assert.IsNull(Call(roles, "Assign", people[1], false));
			Assert.AreEqual("Blockwoman", Get<string>(Call(roles, "Assign", people[2], false), "Title"));
			Assert.IsNull(Call(roles, "Choose"));
			Assert.AreEqual(2, Heroes);
		}

		[UnityTest]
		public IEnumerator AResidentRespondsToARaidThenReturnsToCivilianLife()
		{
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			yield return Until(() => person.transform.GetChild(0).gameObject.activeInHierarchy, 10);
			var identity = Call(GameType("HeroIdentity"), "Assign", person, false);
			Assert.IsNull(Get<Component>(identity, "Avatar"));
			Call(Get<object>(GameType("CameraRig"), "Controller"), "Follow", person.transform);
			Assert.IsTrue((bool)Call(GameType("BuildingArrival"), "TryArrive", Get<object>(GameType("ArrivalGroup"), "Raid")));
			yield return Until(() => Get<Component>(identity, "Avatar") != null, 12);
			Assert.IsTrue(Get<bool>(identity, "Known"));
			Assert.IsFalse(person.transform.GetChild(0).gameObject.activeInHierarchy);
			yield return Until(() => Get<Component>(identity, "Avatar") == null, 20);
			Assert.IsTrue(person.transform.GetChild(0).gameObject.activeInHierarchy);
			Assert.AreEqual(1, Heroes);
		}

		[UnityTest]
		public IEnumerator OnlyFollowingTheCivilianThroughTheChangeRevealsBothNames()
		{
			yield return StreetOfHomes();
			var identity = (Component)Call(GameType("HeroIdentity"), "Choose");
			var camera = Get<object>(GameType("CameraRig"), "Controller");
			var names = GameType("CharacterNames");
			string civilian = (string)Call(names, "Of", identity.gameObject);
			string title = Get<string>(identity, "Title");
			Call(identity, "Change");
			var avatar = Get<Component>(identity, "Avatar");
			Call(camera, "Follow", avatar.transform);
			Assert.AreEqual(title, Call(names, "Of", avatar.gameObject));
			Assert.AreEqual(civilian, Call(names, "Of", identity.gameObject));
			Call(identity, "Return");
			Call(camera, "Follow", identity.transform);
			Call(identity, "Change");
			avatar = Get<Component>(identity, "Avatar");
			Assert.AreEqual(title + " · " + civilian, Call(names, "Of", avatar.gameObject));
			Assert.AreEqual(civilian + " · " + title, Call(names, "Of", identity.gameObject));
			Call(identity, "Return");
		}

		[UnityTest]
		public IEnumerator GrantingAHeroDoesNotAdvanceTheEarnedReward()
		{
			Assert.IsNotNull(Call(GameType("HeroIdentity"), "Choose"));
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
