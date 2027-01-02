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
	/// <summary>The two people in the core, without whom no module works.</summary>
	public class StationCrewTests : SpaceportFixture
	{
		static object[] Stations => ((IEnumerable)Get<object>(Get<object>(Orbit, "Stations"), "All")).Cast<object>().ToArray();
		static bool Staffed(object station) => Get<bool>(station, "IsStaffed");
		object[] Posts => ((IEnumerable)Get<object>(Get<object>(silo, "Staff"), "Posts")).Cast<object>().ToArray();
		static object Worker(object post) => Get<object>(post, "Worker");

		Component Market => game.GetComponent(GameType("Citizens.Jobs.LabourMarket"));

		[UnitySetUp]
		public IEnumerator NeedCrew()
		{
			((Behaviour)Market).enabled = false;
			StaffingOffDuringTests.Switch(true);
			yield return null;
		}

		[TearDown]
		public void NeedNobody() => StaffingOffDuringTests.Switch(false);

		void PrepareStation(params StationPart[] parts)
		{
			Install(SiloPart.RocketPad);
			AddPart(StationPart.Core);
			foreach (var part in parts)
				AddPart(part);
			Assert.IsTrue(Fit());
			TakeOn(Station);
		}

		void TakeOn(object station)
		{
			Call(silo, "TakeOn", station);
			Call(Market, "FindPosts");
		}

		object Hire(int post, Component person)
		{
			Call(Posts[post], "Hire", person);
			return Worker(Posts[post]);
		}

		IEnumerator FlyUp(object job, Component person)
		{
			person.GetType().GetField("CurrentAction", Members).SetValue(person, Call(job, "Commute"));
			for (int frame = 0; frame < 300 && !Hidden(person); frame++)
				yield return null;
			Tick(.01f);
			Tick(Timer);
			ReachStation();
		}

		[UnityTest]
		public IEnumerator NothingWorksUntilSomebodyIsInTheCore()
		{
			yield return Invite(1);
			PrepareStation(StationPart.Garden, StationPart.SolarPanels);
			Assert.AreEqual(2, Get<int>(silo, "Posts"));
			Assert.IsFalse(Staffed(Station));
			Assert.IsFalse(Get<bool>(Station, "GivesPower"));
			Assert.AreEqual(0, Get<int>(Station, "VisitBoost"));
			yield return FlyUp(Hire(0, people[0]), people[0]);
			Assert.IsTrue(Staffed(Station), "One of the two is enough");
			Assert.IsTrue(Get<bool>(Station, "GivesPower"));
			Assert.AreEqual(15, Get<int>(Station, "VisitBoost"));
			ReturnHome();
			Assert.IsTrue(Hidden(people[0]), "The plane leaves without them");
			Assert.IsTrue(Staffed(Station));
		}

		[UnityTest]
		public IEnumerator WhoeverLosesTheirJobUpThere_ComesHomeWithTheNextPlane()
		{
			yield return Invite(1);
			PrepareStation();
			var job = Hire(0, people[0]);
			yield return FlyUp(job, people[0]);
			ReturnHome();
			Call(Posts[0], "Dismiss", job, 0f);
			Assert.IsFalse(Staffed(Station));
			Assert.IsTrue(Hidden(people[0]));
			Tick(.01f);
			Tick(Timer);
			ReachStation();
			ReturnHome();
			AssertEveryoneIsBack();
			Assert.IsFalse(Boosted(people[0]), "It was work, not a holiday");
		}

		[UnityTest]
		public IEnumerator ALostStationTakesOnlyItsOwnPostsAway()
		{
			yield return Invite(2);
			PrepareStation();
			Call(Stations[1], "TrySend", StationPart.Core, 0f, 0);
			Assert.IsTrue((bool)Call(Stations[1], "TryDock", 0));
			TakeOn(Stations[1]);
			Assert.AreEqual(4, Posts.Length);
			Hire(0, people[0]);
			var stays = Hire(2, people[1]);
			Call(silo, "GiveUp", Station);
			Assert.AreEqual(2, Posts.Length);
			Assert.AreSame(stays, Worker(Posts[0]));
			Assert.AreSame(Stations[1], Call(silo, "StationOf", stays));
		}

		[UnityTest]
		public IEnumerator ALostCoreBringsItsCrewDown()
		{
			yield return Invite(1);
			PrepareStation();
			yield return FlyUp(Hire(0, people[0]), people[0]);
			HitStation();
			Move(3.1f);
			AssertEveryoneIsBack();
		}
	}
}
#endif
