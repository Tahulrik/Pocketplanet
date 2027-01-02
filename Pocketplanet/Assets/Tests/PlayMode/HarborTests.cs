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
	public class HarborTests : TownTest
	{
		Component here;
		Component there;

		static object Transit => District("Transit");
		static object RouteOf(Component harbor) => Call(Transit, "RouteOf", harbor);
		static object RideOf(Component person) => Get<object>(Get<object>(person, "Travel"), "Ride");
		static bool Aboard(Component person) => RideOf(person) is { } ride && Get<TransitTrip>(ride, "Trip").Stage == TripStage.Riding;

		IEnumerator BuildHarbor(int land)
		{
			yield return Build("Harbor", Shores(land)[1] - .5f);
		}

		IEnumerator TwoHarbors()
		{
			yield return BuildHarbor(Here);
			here = Made;
			yield return BuildHarbor(There);
			there = Made;
			yield return Until(() => RouteOf(here) != null, 2, "No ship sails between the harbors");
		}

		IEnumerator Shopper(System.Action<Component> found)
		{
			yield return TwoHarbors();
			yield return Build(Shop, Middle(There));
			Component person = null;
			yield return Outside(ArcOf(here), one => person = one);
			SetAction(person, "BuyFromStore", person, Made);
			found(person);
		}

		GameObject DockedShip()
		{
			var ship = here.transform.Find("Boarding area/Ship");
			if (ship == null || !ship.gameObject.activeInHierarchy)
				ship = there.transform.Find("Boarding area/Ship");
			Assert.IsTrue(ship != null && ship.gameObject.activeInHierarchy);
			return ship.gameObject;
		}

		[UnityTest]
		public IEnumerator FollowFromTheDock_KeepsTheShipAboveTheMapUntilArrival()
		{
			yield return TwoHarbors();
			var route = RouteOf(here);
			yield return Until(() => Get<TransitTrain>(route, "Vehicle")?.At != null, 30);
			yield return null;
			var dock = DockedShip();
			Assert.IsTrue((bool)Call(GameType("Followable"), "Is", dock));
			var hull = dock.transform.Find("Hull").GetComponent<SpriteRenderer>().sprite;
			var rig = Get<Component>(Game, "CameraController");
			Call(rig, "Follow", dock.transform);
			var target = Get<Transform>(rig, "followTarget");
			var ship = target.Find("Vessel");
			yield return Until(() => ship.gameObject.activeInHierarchy && Frame.ToCoord(target.position).Height < -.7f, 50);
			Assert.AreSame(hull, ship.Find("Hull").GetComponent<SpriteRenderer>().sprite);
			Assert.Less(ship.localScale.y, 1f);
			Assert.AreEqual(ship.localScale.y, Mathf.Abs(ship.localScale.x));
			Assert.AreSame(target.gameObject, Call(GameType("WorldPicker"), "Pick", (Vector2)target.position, .01f));
			Assert.AreEqual(0f, Get<float>(rig, "PannedHeight"), .001f);
			Assert.IsFalse(Get<bool>(GameType("PlanetDistricts"), "IsUnderground"));
			Assert.Less(Vector2.Distance(Camera.main.transform.position, target.position), .1f);
			yield return Until(() => Get<TransitTrain>(route, "Vehicle").At != null, 50);
			yield return null;
			var arrival = DockedShip();
			Assert.AreNotSame(dock, arrival);
			Assert.Less(Vector2.Distance(arrival.transform.position, target.position), .01f);
			Call(rig, "StopFollowing");
		}

		[UnityTest]
		public IEnumerator Errand_CrossesTheSeaByShip()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			var shop = Made;
			bool sailed = false;
			yield return Until(() =>
			{
				sailed |= Aboard(person);
				Assert.IsTrue(!Land.IsSea(ArcOf(person)) || RideOf(person) != null, "They walked on the sea");
				return Get<List<GameObject>>(shop, "PeopleInside").Contains(person.gameObject);
			}, 200);
			Assert.IsTrue(sailed);
		}

		[UnityTest]
		public IEnumerator HarborGoneDuringTheVoyage_BringsPeopleBackBeforeANewPartner()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			yield return Until(() => Aboard(person), 60);
			var voyage = RouteOf(here);
			Object.Destroy(there.gameObject);
			yield return null;
			yield return BuildHarbor(There);
			there = Made;
			Assert.AreSame(voyage, RouteOf(here));
			yield return Until(() => RideOf(person) == null, 90, "They were left at sea");
			Assert.IsFalse(Land.IsSea(ArcOf(person)));
			yield return Until(() => RouteOf(here) is { } route && route != voyage && route == RouteOf(there), 10, "The harbor found no new partner");
		}

		[UnityTest]
		public IEnumerator BothHarborsGone_PeopleWashAshore()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			yield return Until(() => Aboard(person), 60);
			Object.Destroy(here.gameObject);
			Object.Destroy(there.gameObject);
			yield return Until(() => RideOf(person) == null, 2);
			Assert.IsFalse(Land.IsSea(ArcOf(person)));
			Assert.IsFalse(Get<bool>(person, "inBuilding"));
		}

		[UnityTest]
		public IEnumerator MeteorAlarm_KeepsResidentsOffTheShip()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			yield return Until(() => Aboard(person), 60);
			Call(District("Emergency"), "Alert", 300f);
			yield return Until(() => RideOf(person) == null, 60);
			Assert.IsFalse(Land.IsSea(ArcOf(person)));
			yield return new WaitForSeconds(10);
			Assert.IsTrue(People("Citizen_Civilian").All(one => !Aboard(one)));
		}

		[UnityTest]
		public IEnumerator AThirdHarbor_WaitsForAFourth()
		{
			yield return TwoHarbors();
			yield return Build("Harbor", Shores(Here)[0] + .5f);
			var third = Made;
			yield return new WaitForSeconds(2);
			Assert.IsNull(RouteOf(third));
			Assert.AreSame(RouteOf(here), RouteOf(there));
		}
	}
}
#endif
