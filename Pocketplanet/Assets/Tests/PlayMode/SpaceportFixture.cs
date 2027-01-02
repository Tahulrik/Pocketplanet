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
	/// <summary>A silo with a spaceplane, a station, and people to fly there.</summary>
	public abstract class SpaceportFixture : SiloFixture
	{
		protected const int Boost = 30;
		protected const float LongestFlight = 8.1f;
		protected const float Timer = 40.1f;
		static readonly int[] SidesFirst = { 1, 2, 3, 4 };
		static readonly int[] TopFirst = { 3, 4, 1, 2 };
		protected readonly List<Component> people = new();

		protected static object Station => ((IEnumerable)Get<object>(Get<object>(Orbit, "Stations"), "All")).Cast<object>().First();
		protected object Port => ((IEnumerable)Get<object>(silo, "ports")).Cast<object>().First(port => port != null);
		protected string State => (string)Call(Port, "Describe");
		protected bool Fit() => Finished("TryFitSpaceplane", silo, game);
		protected void Tick(float seconds) => Call(silo, "AdvancePlanes", seconds);
		protected static void Move(float seconds) => Call(Orbit, "Move", seconds);
		protected bool Accepts(Component person) => (bool)Call(Lounge, "Accepts", person);
		protected object Lounge => Get<object>(silo, "Lounge");
		protected int Waiting => Get<int>(Get<object>(Lounge, "Room"), "Taken");
		protected static bool Hidden(Component person) => Get<bool>(person, "inBuilding");
		protected static object Action(Component person) => Get<object>(person, "CurrentAction");
		protected static int Happiness(Component person) => Get<int>(Get<object>(person, "mood"), "Happiness");
		protected static bool Boosted(Component person) => Get<bool>(Get<object>(person, "mood"), "IsBackFromSpace");
		protected static void HitStation() => Call(Orbit, "Intercept", StationPlace, StationPlace, .1f);
		protected static Vector2 StationPlace => Get<Vector2>(Station, "Position");

		protected void AddPart(StationPart part)
		{
			Call(Station, "TrySend", part, PlanetHost.Active.Planet.Frame.ToCoord(silo.transform.position).Arc, 0);
			int dock = part == StationPart.Core ? 0 : (part is StationPart.Garden or StationPart.Laser ? TopFirst : SidesFirst).First(place => !IsDocked(place));
			Assert.IsTrue((bool)Call(Station, "TryDock", dock));
		}

		protected static StationPlan Plan => (StationPlan)Get<object>(Station, "plan");
		protected static bool IsDocked(int dock) => Plan.IsDocked(dock);
		protected static bool FreeWing => Plan.HasFreeBerth;
		protected static int Helmets => Object.FindObjectsByType<SpriteRenderer>().Count(picture => picture.name == "Helmet" && picture.enabled);

		protected void PrepareSpaceport()
		{
			Install(SiloPart.RocketPad);
			AddPart(StationPart.Core);
			AddPart(StationPart.Habitation);
			Assert.IsTrue(Fit());
		}

		// Someone without a home, dressed the way a house dresses its residents.
		protected Component Civilian()
		{
			var home = Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001").GetComponent("Building_Normal_Residence");
			var person = Object.Instantiate(Get<GameObject>(home, "personPrefab"), silo.transform.position, silo.transform.rotation);
			var civilian = person.AddComponent(GameType("Citizens.Citizen_Civilian"));
			Call(person.GetComponent("Citizen"), "CreateCitizen");
			return civilian;
		}

		// Before there is a plane, so that nobody books a trip of their own.
		protected IEnumerator Invite(int count)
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

		protected void Book(Component person)
		{
			Assert.IsTrue(Accepts(person));
			person.GetType().GetField("CurrentAction", Members).SetValue(person, Call(Lounge, "Book", person, null));
		}

		protected IEnumerator Board(int count)
		{
			yield return Invite(count);
			PrepareSpaceport();
			foreach (var person in people)
				Book(person);
			for (int frame = 0; frame < 300 && !people.All(Hidden); frame++)
				yield return null;
			Assert.IsTrue(people.All(Hidden));
			Tick(.01f);
			StringAssert.Contains("leaves in", State, "Even a full plane waits for the timer");
			StringAssert.Contains($"{count} / 4", State);
			Assert.AreEqual(count, Helmets);
			Tick(Timer);
			StringAssert.Contains($"{count} on board", State);
		}

		protected void ReachStation()
		{
			Tick(LongestFlight);
			StringAssert.Contains("at the station", State);
		}

		protected void ReturnHome()
		{
			Tick(40.1f);
			Tick(LongestFlight);
		}

		protected void AssertEveryoneIsBack()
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
	}
}
#endif
