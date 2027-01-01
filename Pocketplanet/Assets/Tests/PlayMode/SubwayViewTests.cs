#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class SubwayViewTests : TownTest
	{
		static TransitNetwork Network => Get<TransitNetwork>(District("Subway"), "Network");
		float Height => Frame.ToCoord(Camera.main.transform.position).Height;

		object map;
		object parent;

		[TearDown]
		public void RemoveMap()
		{
			if (parent is GameObject made)
				Object.Destroy(made);
			if (fingers != null)
				((IList)Touch.GetField("Instances").GetValue(null)).Remove(fingers);
			fingers = null;
		}

		IEnumerator TwoStations()
		{
			yield return Build("SubwayStation", Middle(Here) - 2);
			yield return Build("SubwayStation", Middle(There));
			yield return Until(() => Network.Stops.Count == 2, 2);
			var canvas = new GameObject("Map", typeof(Canvas));
			parent = canvas;
			map = Make("SubwayMap", new GameObject("Root", typeof(RectTransform)).transform, Get<object>(GameType("PlanetDistricts"), "Current"));
		}

		List<object> Carriages(TransitTrain train)
		{
			var drawn = (IDictionary)Get<object>(map, "trains");
			return ((IEnumerable)Get<object>(drawn[train], "Carriages")).Cast<object>().ToList();
		}

		List<Component> Seen(TransitTrain train) => Carriages(train)
			.SelectMany(one => Enumerable.Range(0, Get<int>(one, "Windows")).Select(i => (Component)Call(one, "RiderAt", i))).ToList();

		static List<Component> Riders(TransitTrain train) => train.Seats.Where(trip => trip != null).Distinct()
			.SelectMany(trip => ((IEnumerable)Get<object>(trip.Party, "Riders")).Cast<object>())
			.Select(rider => Get<Component>(rider, "Person")).ToList();

		[UnityTest]
		public IEnumerator EveryRider_IsInExactlyOneWindow_AndTheRestAreEmpty()
		{
			yield return TwoStations();
			yield return Build("Special_Building_Hospital_White", Middle(Here) + 2);
			yield return Build(Shop, Middle(There) + 2);
			var shop = Made;
			Component first = null;
			yield return Outside(Middle(There) + 1, one => first = one);
			Call(Stats(first), "TakeDamage", 9999f);
			foreach (var person in People("Citizen_Civilian").Where(one => one != first))
			{
				Set(person, "inBuilding", false);
				Put(person, Middle(Here));
				Set(Stats(person), "MoneyAmount", 500f);
				SetAction(person, "BuyFromStore", person, shop);
			}
			int most = 0;
			bool pair = false;
			for (float end = Time.time + 100; Time.time < end && !(pair && most > 0);)
			{
				yield return null;
				Call(map, "Draw");
				foreach (var train in Network.Trains)
				{
					var seen = Seen(train);
					Assert.AreEqual(train.Seats.Count, seen.Count, "One window for every seat");
					CollectionAssert.AreEquivalent(Riders(train), seen.Where(one => one != null));
					most = Mathf.Max(most, seen.Count(one => one != null));
					pair |= train.Seats.Where(trip => trip != null).GroupBy(trip => trip).Any(trip => trip.Count() == 2);
				}
			}
			Assert.Greater(most, 0);
			Assert.IsTrue(pair, "The medic never brought the patient");
		}

		[UnityTest]
		public IEnumerator PeopleWaiting_KeepTheirPlace_WhenOthersLeave()
		{
			yield return TwoStations();
			for (int i = 1; i < 4; i++)
				yield return PlaceHome(Middle(Here) - 4 + i * 2);
			yield return Until(() => People("Citizen_Civilian").Length >= 3, 120);
			var people = People("Citizen_Civilian").Take(3).ToArray();
			var platform = Make("SubwayPlatform", ((GameObject)parent).transform, Network.Stops[0]);
			void Draw(IEnumerable<Component> waiting)
			{
				Call(platform, "Begin");
				foreach (var one in waiting)
					Call(platform, "Add", one, 0f);
				Call(platform, "Finish", "");
			}
			RectTransform Body(Component one) => ((IEnumerable)Get<object>(platform, "figures")).Cast<object>()
				.Where(figure => ReferenceEquals(Get<Component>(figure, "Person"), one)).Select(figure => Get<RectTransform>(figure, "Body")).Single();
			Draw(people);
			var before = people.Select(Body).ToArray();
			var places = before.Select(body => body.anchoredPosition).ToArray();
			Assert.AreEqual(3, places.Distinct().Count());
			Draw(people.Skip(1));
			for (int i = 1; i < 3; i++)
			{
				Assert.AreSame(before[i], Body(people[i]));
				Assert.AreEqual(places[i], Body(people[i]).anchoredPosition);
			}
			var spots = Enumerable.Range(0, 24).Select(i => (float)Call(GameType("SubwayPlatform"), "PlaceOf", i)).ToArray();
			Assert.AreEqual(24, spots.Distinct().Count());
			Assert.IsTrue(spots.All(x => Mathf.Abs(x) < 600));
		}

		[UnityTest]
		public IEnumerator LongerTrain_GetsMoreWindows()
		{
			yield return TwoStations();
			Call(map, "Draw");
			var train = Network.Trains[0];
			int before = Seen(train).Count;
			Network.FitSeats(before + 3);
			Call(map, "Draw");
			Assert.AreEqual(before + 3, Seen(train).Count);
			Network.FitSeats(before);
			Call(map, "Draw");
			Assert.AreEqual(before, Seen(train).Count);
		}

		[UnityTest]
		public IEnumerator Train_IsFoundWhereItIsDrawn_AndMovesAlong()
		{
			yield return TwoStations();
			var train = Network.Trains[0];
			float depth = train.Direction > 0 ? 1.45f : 1.95f;
			object At(float arc, float height) => Call(GameType("Train"), "At", new PlanetCoord(arc, height), District("Subway"), Frame);
			Assert.IsNull(At(train.Arc + 4, -depth));
			var found = (Component)At(train.Arc, -depth);
			Assert.IsNotNull(found);
			Assert.AreSame(found, At(train.Arc, -depth));
			Assert.IsTrue((bool)Call(GameType("Followable"), "Is", found.gameObject));
			float start = train.Arc;
			yield return Until(() => Mathf.Abs(train.Arc - start) > 1, 60);
			yield return null;
			Assert.AreEqual(0, Mathf.DeltaAngle(Frame.UprightRotation(train.Arc).eulerAngles.z,
				Frame.UprightRotation(ArcOf(found)).eulerAngles.z), .5f);
		}

		[UnityTest]
		public IEnumerator Dragging_TakesAFirmPullThroughTheStreet_AndStopsAtAnyDepth()
		{
			yield return TwoStations();
			Time.timeScale = 1;
			var rig = (Component)Get<object>(GameType("CameraRig"), "Controller");
			rig.GetType().GetMethod("FocusOn", new[] { typeof(Vector2) }).Invoke(rig, new object[] { Frame.ToWorld(new PlanetCoord(Middle(Here), 0)) });
			yield return new WaitForSeconds(2.2f);
			TakeOverTouch();
			yield return Drag(.1f);
			Assert.AreEqual(0, Height, .03f, "A short pull went through the street");
			yield return Drag(.15f);
			float shallow = Height;
			Assert.Less(shallow, -.5f);
			yield return new WaitForSeconds(.5f);
			Assert.AreEqual(shallow, Height, .03f, "It drifted after letting go");
			yield return Drag(.05f);
			Assert.Less(Height, shallow - .1f);
			yield return Drag(-.5f);
			Assert.AreEqual(0, Height, .05f, "One drag crossed the street");
			yield return Drag(-.3f);
			Assert.Greater(Height, .5f);
		}

		[UnityTest]
		public IEnumerator Station_IsNotDrawnAsALaunchBay()
		{
			yield return TwoStations();
			yield return Build("Special_Building_Missile_Silo", Middle(Here) + 3);
			var underground = Make("UndergroundMap", ((GameObject)parent).transform, Get<object>(GameType("PlanetDistricts"), "Current"));
			Call(underground, "Fade", 1f);
			Call(underground, "Build");
			yield return null;
			Assert.AreEqual(1, ((GameObject)parent).GetComponentsInChildren<Transform>().Count(one => one.name == "Launch bay"));
			Call(underground, "Dispose");
		}

		static Type Touch => AppDomain.CurrentDomain.GetAssemblies().Select(one => one.GetType("Lean.Touch.LeanTouch")).First(type => type != null);
		static object fingers;

		// The touch system stops reading the mouse, but still counts as the one in charge.
		static void TakeOverTouch()
		{
			var instances = (IList)Touch.GetField("Instances").GetValue(null);
			for (int i = instances.Count - 1; i >= 0; i--)
				if ((Object)instances[i] == null)
					instances.RemoveAt(i);
			fingers = instances[0];
			((Behaviour)fingers).enabled = false;
			instances.Add(fingers);
		}

		// Every step counts for two frames, so the view moves by twice this share of the screen.
		static IEnumerator Drag(float share)
		{
			var touch = Touch;
			var instance = fingers;
			void Step(bool set, float amount)
			{
				void Tell(string method, params object[] arguments) =>
					touch.GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(instance, arguments);
				Tell("BeginFingers");
				Tell("AddFinger", 31, new Vector2(Screen.width * .5f, Screen.height * (.55f + amount)), 1f, set);
				Tell("EndFingers");
				Tell("UpdateEvents");
			}
			foreach (var (set, amount) in new[] { (true, 0f), (true, share * .5f), (true, share), (false, share), (false, share) })
			{
				Step(set, amount);
				yield return null;
				yield return null;
			}
			yield return new WaitForSeconds(.7f);
		}
	}
}
#endif
