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
	public class SpaceportTests : SpaceportFixture
	{
		const int SpaceplaneCost = 6;

		[UnityTest]
		public IEnumerator PassengersMoveIntoTheirWingAndBackAboardForLanding()
		{
			yield return Board(3);
			ReachStation();
			var visitors = GameObject.Find("Space station/Habitation wing/Visitors").transform;
			Assert.AreEqual(3, visitors.childCount);
			Assert.AreEqual(0, Helmets);
			Tick(Timer);
			yield return null;
			Assert.AreEqual(0, visitors.childCount);
			Assert.AreEqual(3, Helmets);
			Tick(LongestFlight);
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
			Assert.IsFalse(Accepts(people[0]));
			AddPart(StationPart.Habitation);
			Assert.IsTrue(Accepts(people[0]));
			Call(silo, "StartFire");
			Assert.IsFalse(Accepts(people[0]));
		}

		[UnityTest]
		public IEnumerator ATripBringsEveryoneHome_HappierThanEver()
		{
			yield return Board(4);
			int before = Happiness(people[0]);
			ReachStation();
			ReturnHome();
			AssertEveryoneIsBack();
			Assert.IsTrue(people.All(Boosted));
			Assert.GreaterOrEqual(Happiness(people[0]), Mathf.Min(100, before) + Boost - 5, "They may have got hungry on the way");
			Assert.AreEqual(4, Object.FindObjectsByType(GameType("Citizens.TravellerStar")).Length);
			Assert.AreEqual(0, Helmets);
			Assert.IsTrue(Accepts(people[0]));
			Tick(.01f);
			StringAssert.Contains("leaves in 40 s · 0 / 4", State);
		}

		[UnityTest]
		public IEnumerator TheBoostGoesPastTheLimit_AndNeverStacks()
		{
			yield return Invite(1);
			var mood = Get<object>(people[0], "mood");
			Moods.Become(mood, 100);
			Call(mood, "ReturnFromSpace", Boost);
			Call(mood, "ReturnFromSpace", Boost);
			Assert.AreEqual(100 + Boost, Happiness(people[0]));
			mood.GetType().GetField("starUntil", Members).SetValue(mood, Time.time);
			Assert.AreEqual(100 + Boost, Happiness(people[0]), "The star goes, the happiness stays");
		}

		IEnumerator SendToTheDoor(IEnumerable<Component> group)
		{
			foreach (var person in group)
				Book(person);
			for (int frame = 0; frame < 300 && group.Any(person => Action(person)?.GetType().Name == "BoardPlane" && !Hidden(person)); frame++)
				yield return null;
			Tick(.01f);
		}

		[UnityTest]
		public IEnumerator AFullPlaneFillsTheWaitingRoom_AndTheNextOneIsTurnedAway()
		{
			const int places = 8;
			yield return Invite(4 + places + 1);
			PrepareSpaceport();
			yield return SendToTheDoor(people.Take(4));
			Assert.AreEqual(0, Waiting, "They board at once");
			yield return SendToTheDoor(people.Skip(4));
			Assert.AreEqual(4, Helmets);
			Assert.AreEqual(places, Waiting);
			Assert.AreEqual(4 + places, people.Count(Hidden));
			Assert.IsFalse(people.Where(person => !Hidden(person)).Any(Accepts));
			Tick(Timer);
			StringAssert.Contains("4 on board", State);
			Assert.AreEqual(places, Waiting, "They wait for the next departure");
			ReachStation();
			ReturnHome();
			Tick(.01f);
			Assert.AreEqual(places, Waiting, "The plane finds its wing first");
			Tick(.01f);
			Assert.AreEqual(places - 4, Waiting);
			Assert.AreEqual(4, Helmets);
		}

		[UnityTest]
		public IEnumerator TroubleEmptiesTheWaitingRoom([Values("fire", "wing")] string trouble)
		{
			yield return Invite(6);
			PrepareSpaceport();
			yield return SendToTheDoor(people.Take(4));
			yield return SendToTheDoor(people.Skip(4));
			Assert.AreEqual(2, Waiting);
			if (trouble == "fire")
				Call(silo, "StartFire");
			else
				HitStation();
			Tick(.01f);
			yield return null;
			yield return null;
			Assert.AreEqual(0, Waiting);
			AssertEveryoneIsBack();
		}

		[UnityTest]
		public IEnumerator TheWaitingRoomIsInTheSilo_OnceThereIsAPlane()
		{
			yield return Invite(0);
			int Rooms() => ((IEnumerable)Get<object>(silo, "InteriorRooms")).Cast<object>().Count();
			Assert.IsNull(Lounge);
			Assert.AreEqual(3, Rooms());
			PrepareSpaceport();
			Install(SiloPart.RocketPad);
			Assert.IsTrue(Fit());
			Assert.AreEqual(4, Rooms());
		}

		[UnityTest]
		public IEnumerator TwoPlanesNeverShareAWing_AndTakeTurns()
		{
			yield return Invite(0);
			PrepareSpaceport();
			Install(SiloPart.RocketPad);
			Assert.IsTrue(Fit());
			var ports = ((IEnumerable)Get<object>(silo, "ports")).Cast<object>().ToArray();
			string Of(int port) => (string)Call(ports[port], "Describe");
			Tick(Timer);
			StringAssert.Contains("flying up", Of(0));
			StringAssert.Contains("waits for a free wing", Of(1));
			Tick(LongestFlight);
			Tick(40.1f);
			Tick(LongestFlight);
			Tick(.01f);
			StringAssert.Contains("flying up", Of(1), "It was ready, so it leaves as soon as the wing is free");
			Tick(.01f);
			StringAssert.Contains("waits for a free wing", Of(0));
			AddPart(StationPart.Habitation);
			Tick(.01f);
			StringAssert.Contains("leaves in", Of(0));
		}

		[UnityTest]
		public IEnumerator AnEmptyPlaneLeavesOnTime()
		{
			yield return Invite(0);
			PrepareSpaceport();
			Tick(30f);
			StringAssert.Contains("0 / 4", State);
			Tick(10.1f);
			StringAssert.Contains("flying up · 0 on board", State);
			ReachStation();
			ReturnHome();
			Tick(.01f);
			StringAssert.Contains("leaves in", State);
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
			Tick(.01f);
			StringAssert.Contains("1 / 4", State);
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
			Assert.AreEqual(trouble == "fire", FreeWing);
		}

		[UnityTest]
		public IEnumerator ALatecomerWaits_ForTheNextTrip()
		{
			yield return WaitForALatecomer();
			Tick(Timer);
			StringAssert.Contains("1 on board", State);
			yield return null;
			Assert.IsTrue(Hidden(people[0]));
			Assert.AreEqual("BoardPlane", Action(people[1])?.GetType().Name);
		}

		[UnityTest]
		public IEnumerator ARepairMakesThePlaneWait()
		{
			yield return WaitForALatecomer();
			Call(silo, "TakeDamage", 5f);
			Assert.IsTrue((bool)Call(silo, "TryRepair", game));
			Tick(60f);
			StringAssert.Contains("grounded", State);
			yield return null;
			yield return null;
			Assert.IsTrue(Hidden(people[0]));
		}

		[UnityTest]
		public IEnumerator EveryGardenMakesTheTripBetter()
		{
			yield return Board(1);
			AddPart(StationPart.Garden);
			AddPart(StationPart.Garden);
			ReachStation();
			int before = Happiness(people[0]);
			ReturnHome();
			AssertEveryoneIsBack();
			Assert.AreEqual(before + Boost + 30, Happiness(people[0]));
		}

		[UnityTest]
		public IEnumerator AGardenLostDuringTheVisit_NoLongerHelps()
		{
			yield return Board(1);
			AddPart(StationPart.Garden);
			ReachStation();
			int before = Happiness(people[0]);
			HitStation();
			ReturnHome();
			Assert.AreEqual(before + Boost, Happiness(people[0]));
		}

		[UnityTest]
		public IEnumerator ALostWing_SendsACapsuleHome_WithoutTheBoost()
		{
			yield return Board(2);
			ReachStation();
			HitStation();
			Tick(.01f);
			Assert.IsTrue(people.All(Hidden));
			Move(3.1f);
			AssertEveryoneIsBack();
			Assert.IsFalse(people.Any(Boosted));
			Tick(LongestFlight);
			StringAssert.Contains("needs a habitation wing", State);
		}

		static bool Fainted(Component person) => Get<object>(Get<object>(person, "stats"), "CurrentStatus").ToString() == "Incapacitated";
		static Vector2 PlanePlace => GameObject.Find("Spaceplane 1").transform.TransformPoint(Vector3.up * .27f);

		[UnityTest]
		public IEnumerator AStruckPlaneFallsBeforeEveryoneIsFlungOutFainted([Values("up", "down")] string way)
		{
			yield return Board(3);
			if (way == "down")
			{
				ReachStation();
				Tick(40.1f);
			}
			Tick(1.5f);
			Assert.IsTrue((bool)Call(Orbit, "Intercept", PlanePlace, PlanePlace, .1f));
			Assert.IsFalse((bool)Call(Orbit, "Intercept", PlanePlace, PlanePlace, .1f));
			Assert.IsTrue(people.All(Hidden));
			StringAssert.Contains("falling", State);
			Assert.IsTrue(FreeWing);
			Move(3);
			AssertEveryoneIsBack();
			Assert.IsTrue(people.All(Fainted));
			Assert.IsFalse(people.Any(Boosted));
			var frame = PlanetHost.Active.Planet.Frame;
			foreach (var person in people)
				Assert.AreEqual(0f, frame.ToCoord(person.transform.position).Height, .01f);
			Assert.AreEqual("Spaceplane", Get<string>(Orbit, "LastLoss"));
			Assert.IsTrue(Get<bool>(Station, "Exists"));
			Assert.IsTrue(FreeWing);
			StringAssert.Contains("New spaceplane in 20 s", State);
			Tick(20.1f);
			Call(silo, "StopFire");
			Tick(.01f);
			Assert.IsNotNull(GameObject.Find("Spaceplane 1"));
			StringAssert.Contains("leaves in", State);
		}

		[UnityTest]
		public IEnumerator TheCrashBurnsBuildingsOnlyWhenItReachesTheGround()
		{
			yield return Board(1);
			Tick(.2f);
			var frame = PlanetHost.Active.Planet.Frame;
			var plane = GameObject.Find("Spaceplane 1").transform;
			var arc = frame.ToCoord(silo.transform.position).Arc;
			plane.position += (Vector3)(frame.ToWorld(new PlanetCoord(arc, 4f)) - PlanePlace);
			Physics2D.SyncTransforms();
			float health = Get<float>(silo, "Health");
			Assert.IsTrue((bool)Call(Orbit, "Intercept", PlanePlace, PlanePlace, .1f));
			Move(.3f);
			Assert.AreEqual(health, Get<float>(silo, "Health"));
			Assert.IsTrue(people.All(Hidden));
			Move(2f);
			Assert.Less(Get<float>(silo, "Health"), health);
			Assert.IsTrue(Get<bool>(silo, "IsOnFire"));
			AssertEveryoneIsBack();
			float after = Get<float>(silo, "Health");
			Move(2f);
			Assert.AreEqual(after, Get<float>(silo, "Health"));
		}

		[UnityTest]
		public IEnumerator LosingTheSiloDoesNotCancelTheCrash()
		{
			yield return Board(2);
			Tick(2f);
			Assert.IsTrue((bool)Call(Orbit, "Intercept", PlanePlace, PlanePlace, .1f));
			Object.Destroy(silo.gameObject);
			yield return null;
			Move(3);
			AssertEveryoneIsBack();
			Assert.IsTrue(people.All(Fainted));
			Assert.IsNull(GameObject.Find("Spaceplane 1"));
		}

		[UnityTest]
		public IEnumerator InAnAlarm_ResidentsStayOff_AndThePlaneStillLeaves()
		{
			yield return WaitForALatecomer();
			var emergency = Get<object>(GameType("PlanetDistricts").GetProperty("Current", Members).GetValue(null), "Emergency");
			Call(emergency, "Alert", 18f);
			Tick(Timer);
			StringAssert.Contains("0 on board", State);
			Assert.IsFalse(Accepts(people[0]));
			yield return null;
			yield return null;
			Assert.AreNotEqual("BoardPlane", Action(people[0])?.GetType().Name);
			Assert.AreNotEqual("BoardPlane", Action(people[1])?.GetType().Name);
		}

		[UnityTest]
		public IEnumerator OnItsPad_ThePlaneIsNoTarget()
		{
			yield return Invite(0);
			PrepareSpaceport();
			Tick(.01f);
			Assert.IsFalse((bool)Call(Orbit, "Intercept", PlanePlace, PlanePlace, .1f));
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
			Assert.IsTrue(FreeWing);
			Assert.IsNull(GameObject.Find("Spaceplane 1"));
		}

		[UnityTest]
		public IEnumerator SomeoneHeldUpOnTheWay_IsNoLongerExpected()
		{
			yield return WaitForALatecomer();
			Call(Action(people[1]), "PauseAction", true);
			Tick(.01f);
			yield return null;
			Assert.AreNotEqual("BoardPlane", Action(people[1])?.GetType().Name);
			StringAssert.Contains("1 / 4", State);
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
