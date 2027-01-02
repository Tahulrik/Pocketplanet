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
	public class AirportTests : TownTest
	{
		Component here;
		Component there;

		static object Transit => District("Transit");
		static object RouteOf(Component airport) => Call(Transit, "RouteOf", airport);
		static object RideOf(Component person) => Get<object>(Get<object>(person, "Travel"), "Ride");
		static bool Aboard(Component person) => RideOf(person) is { } ride && Get<TransitTrip>(ride, "Trip").Stage == TripStage.Riding;

		IEnumerator TwoAirports()
		{
			yield return Build("Airport", Middle(Here) - 2);
			here = Made;
			yield return Build("Airport", Middle(There) - 1);
			there = Made;
			yield return Until(() => RouteOf(here) != null, 2, "No plane flies between the airports");
			Assert.AreSame(RouteOf(here), RouteOf(there));
		}

		IEnumerator Shopper(System.Action<Component> found)
		{
			yield return TwoAirports();
			yield return Build(Shop, Middle(There) + 1.5f);
			Component person = null;
			yield return Outside(ArcOf(here), one => person = one);
			SetAction(person, "BuyFromStore", person, Made);
			found(person);
		}

		[UnityTest]
		public IEnumerator Errand_CrossesTheSeaByPlane()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			var shop = Made;
			bool flew = false;
			yield return Until(() =>
			{
				flew |= Aboard(person);
				Assert.IsTrue(!Land.IsSea(ArcOf(person)) || RideOf(person) != null, "They walked on the sea");
				return Get<List<GameObject>>(shop, "PeopleInside").Contains(person.gameObject);
			}, 200);
			Assert.IsTrue(flew);
		}

		[UnityTest]
		public IEnumerator PlaneHitByAMeteor_FlingsPeopleToTheGroundFainted()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			var route = RouteOf(here);
			yield return Until(() => Aboard(person) && Get<Vector2?>(route, "Underway") != null, 60);
			var place = Get<Vector2?>(route, "Underway").Value;
			Assert.IsTrue((bool)Call(GameType("AirTraffic"), "Intercept", place + Vector2.up, place + Vector2.down, .1f));
			yield return Until(() => RideOf(person) == null, 5, "It never hit the ground");
			Assert.AreEqual("Incapacitated", StatusOf(person));
			Assert.IsFalse(Land.IsSea(ArcOf(person)));
			Assert.IsFalse(Get<bool>(person, "inBuilding"));
			yield return Until(() => RouteOf(here) is { } next && next != route, 30, "No new plane came");
			Assert.AreSame(RouteOf(here), RouteOf(there));
		}

		[UnityTest]
		public IEnumerator Plane_IsTheSameOneAtBothAirports()
		{
			yield return TwoAirports();
			Assert.IsNotNull(HullAt(here));
			Assert.AreSame(HullAt(here), HullAt(there));
		}

		static Sprite HullAt(Component airport) =>
			Get<Sprite>(Call(Get<object>(airport, "BoardingArea"), "LookOf", RouteOf(airport)), "Hull");

		[UnityTest]
		public IEnumerator AirbornePlane_ShrinksWithItsPassengersAndKeepsItsPaint()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			var hull = HullAt(here);
			yield return Until(() => Aboard(person), 60);
			Time.timeScale = 1;
			var route = RouteOf(here);
			yield return Until(() => Get<Vector2?>(route, "Underway") != null
				&& (float)Call(route, "DistanceTo", here) > .5f, 15);
			yield return null;
			var airborne = GameObject.Find("Plane miniature/Vessel");
			Assert.IsNotNull(airborne);
			var plane = airborne.transform;
			Assert.IsTrue((bool)Call(GameType("Followable"), "Is", plane.parent.gameObject));
			Assert.AreSame(hull, plane.Find("Hull").GetComponent<SpriteRenderer>().sprite);
			Assert.AreSame(Get<Sprite>(Call(Get<object>(here, "BoardingArea"), "LookOf", route), "Cabin"),
				plane.Find("Cabin").GetComponent<SpriteRenderer>().sprite);
			Assert.That(plane.localScale.y, Is.InRange(.72f, 1f));
			Assert.Less(plane.localScale.y, 1f);
			Assert.AreEqual(plane.localScale.y, Mathf.Abs(plane.localScale.x));
			var passenger = plane.Find("Passenger");
			Assert.IsNotNull(passenger);
			Assert.IsNotEmpty(passenger.GetComponentsInChildren<SpriteRenderer>());
		}

		[UnityTest]
		public IEnumerator PlaneEngineFadesAtTheStand()
		{
			yield return TwoAirports();
			var engine = GameObject.Find("AudioManager").GetComponents<AudioSource>()
				.Single(source => source.clip && source.clip.name == "Airliner");
			Assert.AreEqual(0, engine.volume);
			var route = RouteOf(here);
			yield return Until(() => Get<Vector2?>(route, "Underway") != null, 15);
			Time.timeScale = 1;
			yield return Until(() => engine.volume > 0, 5);
			Assert.IsTrue(engine.loop);
			yield return Until(() => Get<Vector2?>(route, "Underway") == null, 10);
			yield return new WaitForSecondsRealtime(.4f);
			Assert.AreEqual(0, engine.volume);
		}

		[UnityTest]
		public IEnumerator PlaneOnTheGround_IsNotHitInTheAir()
		{
			yield return TwoAirports();
			Assert.IsNull(Get<Vector2?>(RouteOf(here), "Underway"));
			var place = (Vector2)here.transform.position;
			Assert.IsFalse((bool)Call(GameType("AirTraffic"), "Intercept", place, place, 5f));
		}
	}
}
#endif
