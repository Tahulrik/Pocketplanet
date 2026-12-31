#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class SpaceportTests : SiloFixture
	{
		const int SpaceplaneCost = 6;
		const int Boost = 30;
		const float LongestFlight = 8.1f;
		readonly List<Component> people = new();

		static object Station => Get<object>(Orbit, "Station");
		static int Bonus => Get<int>(Orbit, "Bonus");
		object Port => ((IEnumerable)Get<object>(silo, "ports")).Cast<object>().First(port => port != null);
		string State => (string)Call(Port, "Describe");
		bool Fit() => (bool)Call(silo, "TryFitSpaceplane", game);
		void Tick(float seconds) => Call(Port, "Tick", seconds);
		static void Move(float seconds) => Call(Orbit, "Move", seconds);
		static bool Accepts(object port, Component person) => (bool)Call(port, "Accepts", person);
		static bool Hidden(Component person) => Get<bool>(person, "inBuilding");
		static object Action(Component person) => Get<object>(person, "CurrentAction");
		static int Happiness(Component person) => Get<int>(Get<object>(person, "mood"), "Happiness");
		static bool Boosted(Component person) => Get<bool>(Get<object>(person, "mood"), "IsBackFromSpace");
		static void HitStation() => Call(Orbit, "Intercept", StationPlace, StationPlace, .1f);
		static Vector2 StationPlace => Get<Vector2>(Station, "Position");

		void AddPart(StationPart part)
		{
			Call(Station, "TrySend", part, PlanetHost.Active.Planet.Frame.ToCoord(silo.transform.position).Arc, 0);
			int dock = part == StationPart.Core ? 0 : Enumerable.Range(1, 4).First(place => !IsDocked(place));
			Assert.IsTrue((bool)Call(Station, "TryDock", dock));
		}

		static bool IsDocked(int dock) => ((StationPlan)Get<object>(Station, "plan")).IsDocked(dock);

		void PrepareSpaceport()
		{
			Install(SiloPart.RocketPad);
			AddPart(StationPart.Core);
			AddPart(StationPart.Habitation);
			Assert.IsTrue(Fit());
		}

		// Someone without a home, dressed the way a house dresses its residents.
		Component Civilian()
		{
			var home = Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001").GetComponent("Building_Normal_Residence");
			var person = Object.Instantiate(Get<GameObject>(home, "personPrefab"), silo.transform.position, silo.transform.rotation);
			var civilian = person.AddComponent(GameType("Citizens.Citizen_Civilian"));
			Call(person.GetComponent("Citizen"), "CreateCitizen");
			return civilian;
		}

		// Before there is a plane, so that nobody books a trip of their own.
		IEnumerator Invite(int count)
		{
			foreach (var resident in Object.FindObjectsByType(GameType("Citizens.Citizen_Civilian")).Cast<MonoBehaviour>())
				resident.enabled = false;
			for (int i = 0; i < count; i++)
				people.Add(Civilian());
			yield return null;
			yield return null;
			foreach (var person in people)
			{
				((MonoBehaviour)person).StopAllCoroutines();
				if (Action(person) is { } action)
					Call(action, "StopAction");
			}
		}

		void Book(Component person)
		{
			Assert.IsTrue(Accepts(Port, person));
			person.GetType().GetField("CurrentAction", Members).SetValue(person, Call(Port, "Book", person));
		}

		IEnumerator Board(int count)
		{
			yield return Invite(count);
			PrepareSpaceport();
			foreach (var person in people)
				Book(person);
			for (int frame = 0; frame < 300 && !people.All(Hidden); frame++)
				yield return null;
			Assert.IsTrue(people.All(Hidden));
			Tick(.01f);
			StringAssert.Contains($"{count} on board", State);
		}

		void ReachStation()
		{
			Tick(LongestFlight);
			StringAssert.Contains("at the station", State);
		}

		void ReturnHome()
		{
			Tick(40.1f);
			Tick(LongestFlight);
		}

		void AssertEveryoneIsBack()
		{
			foreach (var person in people)
			{
				Assert.IsFalse(Hidden(person));
				Assert.IsTrue(person.transform.GetChild(0).gameObject.activeSelf);
				Assert.AreNotEqual("SpaceTrip", Action(person)?.GetType().Name);
			}
		}

		[UnityTearDown]
		public IEnumerator SendEveryoneAway()
		{
			people.Clear();
			yield return null;
		}

		[UnityTest]
		public IEnumerator ASpaceplaneReplacesAnEmptyRocketPad_ForSixPoints()
		{
			Assert.IsFalse(Fit(), "No pad");
			Install(SiloPart.RocketPad);
			Assert.IsTrue((bool)Call(silo, "TryBuildRocket", game));
			Assert.IsFalse(Fit(), "A rocket is in the way");
			Install(SiloPart.RocketPad);
			int points = Points;
			Assert.IsTrue(Fit());
			Assert.AreEqual(points - SpaceplaneCost, Points);
			Assert.IsTrue(Get<bool>(silo, "HasPad"), "The other pad keeps its rocket");
			Assert.IsFalse(Fit());
			yield return null;
		}

		[UnityTest]
		public IEnumerator NobodyBoards_WithoutAWingOrPower()
		{
			yield return Invite(1);
			Install(SiloPart.RocketPad);
			AddPart(StationPart.Core);
			Fit();
			Assert.IsFalse(Accepts(Port, people[0]));
			AddPart(StationPart.Habitation);
			Assert.IsTrue(Accepts(Port, people[0]));
			Call(silo, "StartFire");
			Assert.IsFalse(Accepts(Port, people[0]));
		}

		[UnityTest]
		public IEnumerator ATripBringsEveryoneHome_HappierThanEver()
		{
			yield return Board(4);
			int before = Happiness(people[0]);
			ReachStation();
			Assert.AreEqual(15, Bonus);
			ReturnHome();
			Assert.AreEqual(3, Bonus);
			AssertEveryoneIsBack();
			Assert.IsTrue(people.All(Boosted));
			Assert.GreaterOrEqual(Happiness(people[0]), Mathf.Min(100, before) + Boost);
			Assert.AreEqual(4, Object.FindObjectsByType(GameType("Citizens.TravellerStar")).Length);
			Assert.IsFalse(Accepts(Port, people[0]), "The plane rests first");
			Tick(20.1f);
			Assert.IsTrue(Accepts(Port, people[0]));
		}

		[UnityTest]
		public IEnumerator TheBoostGoesPastTheLimit_AndNeverStacks()
		{
			yield return Invite(1);
			var mood = Get<object>(people[0], "mood");
			mood.GetType().GetField("happiness", Members).SetValue(mood, 200);
			Assert.AreEqual(100, Happiness(people[0]));
			Call(mood, "ReturnFromSpace", Boost);
			Call(mood, "ReturnFromSpace", Boost);
			Assert.AreEqual(100 + Boost, Happiness(people[0]));
			mood.GetType().GetField("spaceUntil", Members).SetValue(mood, Time.time);
			Assert.AreEqual(100, Happiness(people[0]));
		}

		[UnityTest]
		public IEnumerator TheFifthPersonFindsNoSeat()
		{
			yield return Invite(5);
			PrepareSpaceport();
			for (int i = 0; i < 4; i++)
				Book(people[i]);
			Assert.IsFalse(Accepts(Port, people[4]));
		}

		[UnityTest]
		public IEnumerator TwoPlanesNeverShareAWing()
		{
			yield return Invite(2);
			PrepareSpaceport();
			Install(SiloPart.RocketPad);
			Assert.IsTrue(Fit());
			var ports = ((IEnumerable)Get<object>(silo, "ports")).Cast<object>().ToArray();
			people[0].GetType().GetField("CurrentAction", Members).SetValue(people[0], Call(ports[0], "Book", people[0]));
			Assert.IsFalse(Accepts(ports[1], people[1]));
			AddPart(StationPart.Habitation);
			Assert.IsTrue(Accepts(ports[1], people[1]));
		}

		// The first person waits inside while the second never gets there.
		IEnumerator WaitForALatecomer()
		{
			yield return Invite(2);
			PrepareSpaceport();
			people[1].transform.position += people[1].transform.right * .4f;
			people[1].GetType().GetField("CurrentMoveSpeed", Members).SetValue(people[1], 0f);
			Book(people[0]);
			Book(people[1]);
			for (int frame = 0; frame < 300 && !Hidden(people[0]); frame++)
				yield return null;
			Assert.IsTrue(Hidden(people[0]));
			Assert.IsFalse(Hidden(people[1]));
			StringAssert.Contains("boarding 1", State);
		}

		[UnityTest]
		public IEnumerator TroubleBeforeDeparture_SendsEveryoneOut([Values("fire", "wing")] string trouble)
		{
			yield return WaitForALatecomer();
			if (trouble == "fire")
				Call(silo, "StartFire");
			else
				HitStation();
			Tick(.01f);
			yield return null;
			yield return null;
			AssertEveryoneIsBack();
			Assert.AreEqual(trouble == "fire", Get<bool>(Station, "HasFreeBerth"));
		}

		[UnityTest]
		public IEnumerator ALatecomerIsLeftBehind_AfterFortySeconds()
		{
			yield return WaitForALatecomer();
			Tick(30f);
			StringAssert.Contains("boarding", State);
			Tick(11f);
			StringAssert.Contains("1 on board", State);
			yield return null;
			Assert.IsTrue(Hidden(people[0]));
			Assert.AreNotEqual("BoardPlane", Action(people[1])?.GetType().Name);
		}

		[UnityTest]
		public IEnumerator ARepairMakesThePlaneWait()
		{
			yield return WaitForALatecomer();
			Call(silo, "TakeDamage", 5f);
			Assert.IsTrue((bool)Call(silo, "TryRepair", game));
			Tick(60f);
			StringAssert.Contains("boarding 1", State);
			Assert.IsTrue(Hidden(people[0]));
		}

		[UnityTest]
		public IEnumerator VisitorsAddAtMostTwelve()
		{
			yield return Invite(0);
			Install(SiloPart.RocketPad);
			AddPart(StationPart.Core);
			AddPart(StationPart.Habitation);
			AddPart(StationPart.Habitation);
			for (int i = 0; i < 2; i++)
				((Berth)Call(Station, "Reserve")).Visitors = 4;
			Assert.AreEqual(15, Bonus);
		}

		[UnityTest]
		public IEnumerator ALostWing_SendsACapsuleHome_WithoutTheBoost()
		{
			yield return Board(2);
			ReachStation();
			HitStation();
			Tick(.01f);
			Assert.AreEqual(3, Bonus);
			Assert.IsTrue(people.All(Hidden));
			Move(3.1f);
			AssertEveryoneIsBack();
			Assert.IsFalse(people.Any(Boosted));
			Tick(LongestFlight);
			Tick(20.1f);
			StringAssert.Contains("needs a free habitation wing", State);
		}

		[UnityTest]
		public IEnumerator ADestroyedSilo_LeavesNobodyInSpace()
		{
			yield return Board(2);
			Tick(1f);
			Call(silo, "Kill");
			yield return null;
			Move(3.1f);
			AssertEveryoneIsBack();
			Assert.IsTrue(Get<bool>(Station, "HasFreeBerth"));
			Assert.IsNull(GameObject.Find("Spaceplane 1"));
		}

		[UnityTest]
		public IEnumerator SomeoneHeldUpOnTheWay_DoesNotKeepTheWing()
		{
			yield return Invite(1);
			PrepareSpaceport();
			Book(people[0]);
			Tick(.01f);
			Assert.IsFalse(Get<bool>(Station, "HasFreeBerth"));
			Call(Action(people[0]), "PauseAction", true);
			Tick(.01f);
			Assert.IsTrue(Get<bool>(Station, "HasFreeBerth"));
			yield return null;
			Assert.AreNotEqual("BoardPlane", Action(people[0])?.GetType().Name);
		}

		[UnityTest]
		public IEnumerator AFaintedPassengerComesHomeToo()
		{
			yield return Board(1);
			ReachStation();
			var stats = Get<object>(people[0], "stats");
			Call(stats, "TakeDamage", 1000f);
			ReturnHome();
			AssertEveryoneIsBack();
		}

		[UnityTest]
		public IEnumerator SomeoneWhoWasStunned_IsNotLetIntoTheNextTrip()
		{
			yield return Board(1);
			var late = Action(people[0]);
			ReachStation();
			ReturnHome();
			AssertEveryoneIsBack();
			people[0].GetType().GetField("CurrentAction", Members).SetValue(people[0], late);
			yield return null;
			Assert.AreNotSame(late, Action(people[0]));
			AssertEveryoneIsBack();
		}
	}
}
#endif
