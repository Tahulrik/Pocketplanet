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
		static float Threshold => Get<float>(GameType("HappinessEvents"), "Threshold");
		static int Heroes => Object.FindObjectsByType(GameType("HeroIdentity")).Length;
		Component Arrival => Game.GetComponent(GameType("HeroArrival"));
		object Mood => Get<object>(Game, "Mood");

		void CheckAt(float happiness)
		{
			Set(Mood, "average", happiness);
			Call(Game.GetComponent(GameType("HappinessEvents")), "Check");
		}

		IEnumerator OneManAndOneWoman()
		{
			yield return StreetOfHomes();
			var people = People("Citizen_Civilian");
			for (int i = 0; i < people.Length; i++)
				Set(people[i].GetComponent(GameType("Citizen")), "gender", Enum.ToObject(GameType("Citizen+Gender"), i % 2));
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

		[UnityTest]
		public IEnumerator HappinessAwardsOneAvailableEventPerCrossing()
		{
			yield return OneManAndOneWoman();
			CheckAt(Threshold - 1f);
			Assert.AreEqual(0, Heroes);
			CheckAt(Threshold);
			bool heroesFirst = Heroes == 2;
			bool RobotPresent() => Object.FindAnyObjectByType(GameType("Buildings.RobotHangar")) != null;
			Assert.AreNotEqual(heroesFirst, RobotPresent());
			CheckAt(Threshold);
			Assert.AreEqual(heroesFirst, Heroes == 2);
			Assert.AreNotEqual(heroesFirst, RobotPresent());
			CheckAt(0f);
			CheckAt(Threshold);
			Assert.AreEqual(2, Heroes);
			Assert.IsTrue(RobotPresent());
		}

		[UnityTest]
		public IEnumerator CheatsEarnNothing()
		{
			yield return OneManAndOneWoman();
			GodMode(true);
			CheckAt(100f);
			GodMode(false);
			var level = Mood.GetType().GetProperty("Fixed", Members);
			level.SetValue(Mood, 100);
			CheckAt(100f);
			level.SetValue(Mood, null);
			Assert.AreEqual(0, Heroes);
		}

		[UnityTest]
		public IEnumerator ACityThatEarnedThem_GetsThemBack_HoweverUnhappyItIs()
		{
			yield return OneManAndOneWoman();
			Call(Arrival, "Begin");
			var saved = Make("Saving.SavedValues");
			Call(Arrival, "Save", saved);
			foreach (Component hero in Object.FindObjectsByType(GameType("HeroIdentity")))
				Object.Destroy(hero);
			yield return null;
			Assert.AreEqual(0, Heroes);
			Set(Mood, "average", -50f);
			Call(Arrival, "Load", saved);
			Assert.AreEqual(2, Heroes);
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
		public IEnumerator HeroesPreferPrivacyButCanShareAndNeverChooseTheStreet()
		{
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			yield return Build("RobotHangar", Middle(Here) + 2f);
			var hangar = Made;
			var survey = Game.GetComponent(GameType("Buildings.WealthGrowth"));
			Call(survey, "Measure");
			var buildings = Get<IEnumerable>(survey, "Buildings").Cast<Component>().ToArray();
			var others = buildings.Where(place => place != Home && place != hangar && !Get<bool>(place, "IsOnFire")).ToArray();
			var occupants = Get<IList>(Home, "PeopleInside");
			occupants.Add(person.gameObject);
			foreach (var other in others)
				Set(other, "IsOnFire", true);
			try
			{
				var selection = GameType("HeroHideout");
				Assert.AreSame(hangar, Call(selection, "Find", person));
				Set(hangar, "IsOnFire", true);
				Assert.AreSame(Home, Call(selection, "Find", person));
				Set(Home, "IsOnFire", true);
				Assert.IsNull(Call(selection, "Find", person));
			}
			finally
			{
				occupants.Remove(person.gameObject);
				foreach (var place in others.Append(Home).Append(hangar))
					Set(place, "IsOnFire", false);
			}
		}

		[UnityTest]
		public IEnumerator LosingTheHideoutCancelsTheChange()
		{
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			yield return Until(() => person.transform.GetChild(0).gameObject.activeInHierarchy, 10);
			var identity = Call(GameType("HeroIdentity"), "Assign", person, false);
			Assert.IsTrue((bool)Call(GameType("BuildingArrival"), "TryArrive", Get<object>(GameType("ArrivalGroup"), "Raid")));
			yield return Until(() => ActionOf(person)?.GetType().Name == "HeroDuty" && Get<bool>(person, "inBuilding"), 12);
			var duty = ActionOf(person);
			var hideout = Get<Component>(duty, "Hideout");
			Set(hideout, "IsOnFire", true);
			Call(duty, "ExecuteAction");
			Set(hideout, "IsOnFire", false);
			Assert.IsNull(Get<Component>(identity, "Avatar"));
			Assert.IsFalse(Get<bool>(person, "inBuilding"));
			Assert.IsTrue(person.transform.GetChild(0).gameObject.activeInHierarchy);
			Assert.AreNotSame(duty, ActionOf(person));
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
			yield return Until(() => ActionOf(person)?.GetType().Name == "HeroDuty" && Get<bool>(person, "inBuilding"), 12);
			Assert.IsNotNull(Get<Component>(ActionOf(person), "Hideout"));
			float entered = Time.time;
			yield return Until(() => Get<Component>(identity, "Avatar") != null, 12);
			Assert.GreaterOrEqual(Time.time - entered, 2f - .001f);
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
		public IEnumerator GrantingAHeroEarnsNothing()
		{
			Assert.IsNotNull(Call(GameType("HeroIdentity"), "Choose"));
			CheckAt(Threshold - 1f);
			var saved = Make("Saving.SavedValues");
			Call(Arrival, "Save", saved);
			Assert.IsFalse((bool)Call(saved, "Flag", "earned"));
			yield return null;
		}
	}
}
#endif
