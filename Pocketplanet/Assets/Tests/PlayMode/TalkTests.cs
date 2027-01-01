#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class TalkTests : TownTest
	{
		[UnityTest]
		public IEnumerator SpeakerStoppedBySomeoneElse_LetsTheListenerGo()
		{
			for (int i = 1; i < 4; i++)
				yield return PlaceHome(Middle(Here) - 4 + i * 2);
			yield return Until(() => People("Citizen_Civilian").Count(one => !Get<bool>(one, "inBuilding")) >= 3, 180);
			var people = People("Citizen_Civilian").Where(one => !Get<bool>(one, "inBuilding")).Take(3).ToArray();
			foreach (var one in people)
			{
				Put(one, Middle(Here));
				LetGo(one);
			}
			SetAction(people[0], "TalkAction", people[0], people[1], 9999f);
			yield return Until(() => StateOf(people[1]) == "Talking", 5);
			SetAction(people[2], "TalkAction", people[2], people[0], 3f);
			yield return Until(() => StateOf(people[1]) != "Talking", 5, "The listener was forgotten");
		}

		[UnityTest]
		public IEnumerator PeopleWhoStartOnTheSameSpot_TalkFaceToFace()
		{
			Component[] people = null;
			yield return Outside(2, found => people = found);
			SetAction(people[0], "TalkAction", people[0], people[1], 9999f);
			yield return Until(() => StateOf(people[1]) == "Talking", 10);
			AssertFaceToFace(people[0], people[1]);
		}

		[UnityTest]
		public IEnumerator SecondSpeaker_TakesTheOtherSide()
		{
			Component[] people = null;
			yield return Outside(3, found => people = found);
			SetAction(people[0], "TalkAction", people[0], people[1], 9999f);
			SetAction(people[2], "TalkAction", people[2], people[1], 9999f);
			yield return Until(() => StateOf(people[0]) == "Talking" && StateOf(people[2]) == "Talking", 10);
			Assert.Greater(Gap(people[0], people[2]), .2f);
		}

		[UnityTest]
		public IEnumerator HappinessSymbol_ShowsForAChangeOnly_AndDisappears()
		{
			Component[] people = null;
			yield return Outside(1, found => people = found);
			Call(GameType("Citizens.HappinessSymbol"), "Show", people[0], 0);
			Assert.AreEqual(0, Symbols());
			Call(GameType("Citizens.HappinessSymbol"), "Show", people[0], -3);
			Assert.AreEqual(1, Symbols());
			yield return Until(() => Symbols() == 0, 5);
		}

		[UnityTest]
		public IEnumerator FinishedChat_PleasesBoth_AndRobberyUpsets()
		{
			Component[] people = null;
			yield return Outside(2, found => people = found);
			int[] before = people.Select(Happiness).ToArray();
			SetAction(people[0], "TalkAction", people[0], people[1], .5f);
			yield return Until(() => Symbols() == 2, 10);
			Assert.AreEqual(before[0] + 3, Happiness(people[0]));
			Assert.AreEqual(before[1] + 3, Happiness(people[1]));
			Call(Get<Component>(people[1], "mood"), "EnjoyChat");
			Assert.AreEqual(before[1] + 3, Happiness(people[1]), "The next chat comes too soon");
			Call(Get<Component>(people[1], "mood"), "SufferRobbery");
			Assert.AreEqual(before[1] - 7, Happiness(people[1]));
		}

		[UnityTest]
		public IEnumerator FreeCitizen_FindsSomeoneToTalkTo_AfterAShopIsGone()
		{
			Component[] people = null;
			yield return Outside(2, found => people = found);
			yield return Build(Shop, Middle(Here) + 3);
			UnityEngine.Object.Destroy(Made.gameObject);
			yield return null;
			Assert.IsFalse(Get<System.Collections.Generic.List<GameObject>>(GameType("WorldObjects"), "ValidTargets").Any(target => target == null));
			Assert.IsNotNull(Call(GameType("WorldObjects"), "GetPersonTarget", people[0]));
			LetGo(people[1]);
			Assert.IsNotNull(Partner(people[0]));
			Hold(people[1]);
			Assert.AreNotEqual(people[1], Partner(people[0]), "Somebody busy was asked for a chat");
		}

		[UnityTest]
		public IEnumerator ListenerWaitsForWhoeverComesOver()
		{
			Component[] people = null;
			yield return Outside(2, found => people = found);
			Put(people[0], Middle(Here) + 3);
			LetGo(people[1]);
			SetAction(people[0], "TalkAction", people[0], people[1], 9999f);
			yield return Until(() => Get<bool>(people[1], "IsInvited"), 1);
			yield return Until(() => StateOf(people[1]) == "Talking", 15);
			AssertFaceToFace(people[0], people[1]);
			Hold(people[0]);
			yield return Until(() => StateOf(people[1]) != "Talking", 1, "The listener was forgotten");
		}

		static Component Partner(Component speaker) => (Component)Call(GameType("Citizens.Actions.TalkPartner"), "Find", speaker);

		static int Happiness(Component person) => Get<int>(Get<Component>(person, "mood"), "Happiness");

		static int Symbols() => UnityEngine.Object.FindObjectsByType(GameType("Citizens.HappinessSymbol")).Length;

		IEnumerator Outside(int count, System.Action<Component[]> found)
		{
			for (int i = 1; i <= count; i++)
				yield return PlaceHome(Middle(Here) - 4 + i * 2);
			yield return Until(() => People("Citizen_Civilian").Count(one => !Get<bool>(one, "inBuilding")) >= count, 180);
			var people = People("Citizen_Civilian").Where(one => !Get<bool>(one, "inBuilding")).Take(count).ToArray();
			foreach (var one in people)
				Put(one, Middle(Here));
			found(people);
		}

		static void AssertFaceToFace(Component a, Component b)
		{
			Assert.AreEqual(.15f, Gap(a, b), .02f);
			Assert.IsTrue(LooksAt(a, b) && LooksAt(b, a), "They do not face each other");
		}

		static float Gap(Component a, Component b) => Vector2.Distance(a.transform.position, b.transform.position);
		static bool LooksAt(Component a, Component b) =>
			Vector2.Dot(a.transform.GetChild(0).right, b.transform.position - a.transform.position) > 0;

		static string StateOf(UnityEngine.Component person) => Get<object>(person, "CurrentState").ToString();
	}
}
#endif
