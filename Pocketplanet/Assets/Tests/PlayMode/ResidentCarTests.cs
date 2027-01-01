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
	public class ResidentCarTests : TownTest
	{
		Component bridge;
		Component person;
		float shore;
		float across;

		object Car => Get<object>(person, "Car");
		string Whereabouts => Get<string>(Car, "Whereabouts");
		float CarArc => Get<float>(Car, "Arc");
		static bool IsInside(Component person, Component place) => Get<List<GameObject>>(place, "PeopleInside").Contains(person.gameObject);
		bool CanReach(Component target) => (bool)GameType("Citizens.Reach").GetMethod("CanReach", Members).Invoke(null, new object[] { person, target });

		IEnumerator BuildBridge()
		{
			shore = Shores(Here)[1];
			across = shore + .2f;
			while (Land.IsSea(across))
				across += .1f;
			across = ArcRange.Wrap(across + .3f, Frame.Circumference);
			var place = Frame.ToWorld(new PlanetCoord(ArcRange.Wrap(shore + 2f, Frame.Circumference), 0f));
			bridge = Object.Instantiate(Prefab("Bridge"), place, Quaternion.identity).GetComponent(GameType("Buildings.Building"));
			yield return null;
			yield return null;
		}

		IEnumerator Resident(float arc, bool owner)
		{
			yield return Outside(arc, one => person = one);
			Set(Stats(person), "MoneyAmount", 500f);
			if (owner)
				Call(Get<object>(person, "Needs"), "set_OwnsCar", true);
		}

		IEnumerator ShopAcross()
		{
			yield return BuildBridge();
			yield return Build(Shop, ArcRange.Wrap(across + 2f, Frame.Circumference));
		}

		[UnityTest]
		public IEnumerator OnlyACarCrossesABridgeWithoutAWalkway()
		{
			yield return ShopAcross();
			var shop = Made;
			yield return Resident(shore - 1f, owner: false);
			Assert.IsFalse(CanReach(shop));
			Call(Get<object>(person, "Needs"), "set_OwnsCar", true);
			Assert.IsTrue(CanReach(shop));
			SetAction(person, "BuyFromStore", person, shop);
			yield return Until(() => Whereabouts == "driving", 5);
			yield return Until(() => IsInside(person, shop), 30);
			Assert.AreEqual("parked", Whereabouts);
			Assert.AreEqual(Land.ContinentAt(ArcOf(shop)), Land.ContinentAt(CarArc));
		}

		[UnityTest]
		public IEnumerator TheCarIsFetchedFromFarAwayWhenNothingElseLeadsHome()
		{
			yield return BuildBridge();
			yield return PlaceHome(ArcRange.Wrap(shore - 2f, Frame.Circumference));
			var home = Made;
			yield return Resident(across, owner: true);
			Set(person, "HomeBuilding", home);
			float left = CarArc;
			Put(person, ArcRange.Wrap(across + 5.5f, Frame.Circumference));
			Assert.IsTrue(CanReach(home));
			SetAction(person, "HomeVisit", person, home);
			yield return Until(() => Whereabouts == "driving", 30);
			Assert.AreNotEqual(left, CarArc);
			yield return Until(() => IsInside(person, home), 30);
			Assert.AreEqual("in the garage", Whereabouts);
		}

		[UnityTest]
		public IEnumerator ACarNobodyCanReachAnyMore_IsBackInTheGarageAtHome()
		{
			yield return ShopAcross();
			var shop = Made;
			yield return PlaceHome(ArcRange.Wrap(shore - 3f, Frame.Circumference));
			var home = Made;
			yield return Resident(shore - 1f, owner: true);
			Set(person, "HomeBuilding", home);
			SetAction(person, "BuyFromStore", person, shop);
			yield return Until(() => Whereabouts == "driving", 10);
			yield return Until(() => Whereabouts == "parked", 30);
			Put(person, shore - 2f);
			Assert.IsFalse(CanReach(shop));
			SetAction(person, "HomeVisit", person, home);
			yield return Until(() => IsInside(person, home), 30);
			Assert.AreEqual("in the garage", Whereabouts);
			Assert.IsTrue(CanReach(shop));
		}

		[UnityTest]
		public IEnumerator CarsStayOnTheRoad_AndPeopleGetOutOnThePavement()
		{
			yield return ShopAcross();
			var shop = Made;
			yield return Resident(shore - 1f, owner: true);
			SetAction(person, "BuyFromStore", person, shop);
			yield return Until(() => Whereabouts == "driving", 10);
			var car = Get<Component>(Car, "vehicle");
			yield return Until(() =>
			{
				Assert.Less(HeightOf(car), -.09f);
				Assert.Greater(HeightOf(car), -.264f);
				return Whereabouts == "parked";
			}, 30);
			Assert.AreEqual(0f, HeightOf(person), .05f);
		}

		[UnityTest]
		public IEnumerator AShortWayIsWalked()
		{
			yield return Build(Shop, Middle(Here));
			var shop = Made;
			yield return Resident(Middle(Here) - 2f, owner: true);
			SetAction(person, "BuyFromStore", person, shop);
			bool drove = false;
			yield return Until(() =>
			{
				drove |= Whereabouts == "driving";
				return IsInside(person, shop);
			}, 30);
			Assert.IsFalse(drove);
		}

		[UnityTest]
		public IEnumerator ABridgeFallingUnderACar_BringsBothAshore()
		{
			yield return ShopAcross();
			yield return Resident(shore - 1f, owner: true);
			SetAction(person, "BuyFromStore", person, Made);
			yield return Until(() => Land.IsSea(ArcOf(person)), 20);
			Call(bridge, "TakeDamage", 1000f);
			yield return Until(() => Whereabouts == "parked", 5);
			Assert.IsFalse(Land.IsSea(ArcOf(person)));
			Assert.IsFalse(Land.IsSea(CarArc));
			Assert.IsFalse(Get<bool>(person, "inBuilding"));
		}

		[UnityTest]
		public IEnumerator ABridgeFallingOnTheWayToTheCar_EndsTheTrip()
		{
			yield return ShopAcross();
			var shop = Made;
			yield return Resident(shore - 1f, owner: true);
			Assert.AreEqual("in the garage", Whereabouts);
			Put(person, shore - 3f);
			SetAction(person, "BuyFromStore", person, shop);
			yield return null;
			yield return null;
			Assert.AreEqual("in the garage", Whereabouts);
			Call(bridge, "TakeDamage", 1000f);
			yield return Until(() => !CanReach(shop), 3);
			for (float until = Time.time + 4f; Time.time < until;)
			{
				Assert.AreNotEqual("driving", Whereabouts);
				yield return null;
			}
			Assert.AreEqual("in the garage", Whereabouts);
			Assert.IsFalse(Land.IsSea(ArcOf(person)));
		}

		[UnityTest]
		public IEnumerator AnErrandEndingOnAWalkway_ParksTheCarOnNaturalGround()
		{
			yield return ShopAcross();
			Call(bridge, "Apply", Get<object>(GameType("Buildings.BridgeUpgrade"), "Walkway"));
			yield return null;
			yield return Resident(shore - 1f, owner: true);
			SetAction(person, "BuyFromStore", person, Made);
			yield return Until(() => Whereabouts == "driving" && Land.IsSea(ArcOf(person)), 20);
			Hold(person);
			yield return Until(() => Whereabouts == "parked", 10);
			Assert.IsFalse(Land.IsSea(CarArc));
		}
	}
}
#endif
