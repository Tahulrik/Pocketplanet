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
		public IEnumerator LeavingFront_StopsFollowingTheCarButLetsItFinishDriving()
		{
			yield return ShopAcross();
			var shop = Made;
			yield return Resident(shore - 1f, owner: true);
			SetAction(person, "BuyFromStore", person, shop);
			yield return Until(() => Whereabouts == "driving", 10);
			var car = Get<Component>(Car, "vehicle");
			var rig = Get<Component>(Game, "CameraController");
			var rows = BuildRowSelection.Active;
			var original = rows.Current;
			try
			{
				rows.Select(SurfaceRow.Front);
				Call(rig, "Follow", car.transform);
				Assert.AreEqual(car.transform, Get<Transform>(rig, "followTarget"));
				rows.Select(SurfaceRow.Middle);
				yield return null;
				Assert.IsNull(Get<Transform>(rig, "followTarget"));
				Assert.IsTrue(car.GetComponent<SpriteRenderer>().forceRenderingOff);
				yield return Until(() => Whereabouts == "parked", 30);
				rows.Select(SurfaceRow.Front);
				Assert.IsFalse(car.GetComponent<SpriteRenderer>().forceRenderingOff);
			}
			finally
			{
				rows.Select(original);
			}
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

		void Strike(Vector2 place) => Call(GameType("AreaHit"), "Around", place, .5f, 0f, false);

		[UnityTest]
		public IEnumerator ABlowDestroysAParkedCar_ButNoneInTheGarage()
		{
			yield return Resident(shore = Shores(Here)[1] - 1f, owner: true);
			Assert.AreEqual("in the garage", Whereabouts);
			Strike(Get<Component>(Car, "vehicle").transform.position);
			Assert.IsNotNull(Car);
			yield return Build(Shop, ArcRange.Wrap(shore - 5f, Frame.Circumference));
			SetAction(person, "BuyFromStore", person, Made);
			yield return Until(() => Whereabouts == "driving", 10);
			yield return Until(() => Whereabouts == "parked", 30);
			var vehicle = Get<Component>(Car, "vehicle");
			Strike(vehicle.transform.position);
			yield return null;
			Assert.IsTrue(vehicle == null);
			Assert.IsNull(Car);
			Assert.IsFalse(Get<bool>(Get<object>(person, "Needs"), "OwnsCar"));
		}

		[UnityTest]
		public IEnumerator ABlowDestroysADrivingCar_AndItsDriverWalksOn()
		{
			yield return Resident(shore = Shores(Here)[1] - 1f, owner: true);
			yield return Build(Shop, ArcRange.Wrap(shore - 6f, Frame.Circumference));
			SetAction(person, "BuyFromStore", person, Made);
			yield return Until(() => Whereabouts == "driving", 10);
			Strike(Get<Component>(Car, "vehicle").transform.position);
			Assert.IsNull(Car);
			Assert.IsFalse(Get<bool>(Get<object>(person, "Travel"), "Riding"));
			yield return Until(() => IsInside(person, Made), 60, "They never got there on foot");
		}

		[UnityTest]
		public IEnumerator ACarThatIsTheOnlyWayHomeIsSpared()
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
			Strike(Get<Component>(Car, "vehicle").transform.position);
			Assert.IsNotNull(Car);
			Assert.IsTrue(CanReach(home));
		}

		[UnityTest]
		public IEnumerator ANewCarComesFromADealershipAroundTheHome_AndIsDrivenAway()
		{
			yield return Resident(ArcOf(Home) + 2f, owner: false);
			Set(person, "HomeBuilding", Home);
			yield return Build("Shop_Medium", Middle(There));
			var far = Made;
			BecomeShop(far, "Dealership");
			person.GetType().GetProperty("LastWorkplace", Members).SetValue(person, far);
			Assert.IsNull(Call(Get<object>(person, "Needs"), "CarPurchase", person), "It has to cover their home");
			yield return Build("Shop_Medium", ArcOf(Home) + 2f);
			var near = Made;
			BecomeShop(near, "Dealership");
			var errand = Call(Get<object>(person, "Needs"), "CarPurchase", person);
			Assert.IsNotNull(errand);
			Set(person, "CurrentAction", errand);
			yield return Until(() => IsInside(person, near), 30);
			yield return Until(() => Car != null && Whereabouts == "driving", 60, "They left it there");
			Assert.AreEqual(9, Get<int>(Get<object>(near, "Stock"), "Count"), 1);
			yield return Until(() => Whereabouts == "in the garage", 30);
		}

		[UnityTest]
		public IEnumerator WhoeverGotHomeWithoutTheirNewCar_DoesNotStayHomeForIt()
		{
			yield return Resident(ArcOf(Home) + 6f, owner: true);
			Set(person, "HomeBuilding", Home);
			Call(Car, "AwaitFirstDrive");
			Call(Car, "PutAway", Home);
			Assert.IsFalse(Get<bool>(Car, "IsNew"));
			Assert.AreEqual("parked", Whereabouts);
			Assert.IsNull(Call(person, "BringCarHome"));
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
