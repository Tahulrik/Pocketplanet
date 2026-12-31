#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class SubwayTests : TownTest
	{
		const string Station = "SubwayStation";

		Component here;
		Component there;

		static object Subway => District("Subway");
		static TransitNetwork Network => Get<TransitNetwork>(Subway, "Network");
		static object RideOf(Component person) => Get<object>(Get<object>(person, "Travel"), "Ride");
		static bool Riding(Component person) => RideOf(person) != null;
		static TransitTrip TripOf(Component person) => Get<TransitTrip>(RideOf(person), "Trip");
		static bool OnTrain(Component person) => Riding(person) && TripOf(person).Stage == TripStage.Riding;

		IEnumerator TwoStations()
		{
			yield return Build(Station, Middle(Here) - 2);
			here = Made;
			yield return Build(Station, Middle(There));
			there = Made;
			yield return Until(() => Network.Stops.Count == 2, 2);
		}

		IEnumerator Shopper(System.Action<Component> found)
		{
			yield return TwoStations();
			yield return Build(Shop, Middle(There) + 2);
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			Set(Stats(person), "MoneyAmount", 500f);
			SetAction(person, "BuyFromStore", person, Made);
			found(person);
		}

		void AssertBackOnTheStreet(Component person)
		{
			Assert.IsFalse(Riding(person));
			Assert.IsFalse(Land.IsSea(ArcOf(person)), "They stand in the sea");
			Assert.Greater(HeightOf(person), -.3f);
			Assert.IsFalse(Get<bool>(person, "inBuilding"));
			Assert.IsTrue(person.transform.GetChild(0).gameObject.activeSelf);
			Assert.IsTrue(person.GetComponentsInChildren<Collider2D>().All(one => one.enabled));
		}

		[UnityTest]
		public IEnumerator Errand_CrossesTheSeaByTrain()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			var shop = Made;
			bool rode = false;
			yield return Until(() =>
			{
				rode |= OnTrain(person);
				Assert.IsTrue(!Land.IsSea(ArcOf(person)) || HeightOf(person) < -1f, "They walked on the sea");
				return Get<List<GameObject>>(shop, "PeopleInside").Contains(person.gameObject);
			}, 120);
			Assert.IsTrue(rode);
		}

		[UnityTest]
		public IEnumerator FireOverseas_IsReachedByTrain()
		{
			yield return TwoStations();
			yield return Build(FireStation, Middle(Here) + 2);
			var station = Made;
			yield return Build(Shop, Middle(There) + 2);
			Set(Made, "MaxHealth", 1000f);
			Set(Made, "Health", 1000f);
			Call(Made, "StartFire");
			yield return Until(() => !Get<bool>(Made, "IsOnFire"), 150, "The fire was not put out");
			yield return Until(() => Get<List<GameObject>>(station, "PeopleInside").Count > 0 ||
				People("Citizen_PublicServant_FireFighter").All(one => OnLand(one, Here)), 120, "The crew did not come home");
		}

		[UnityTest]
		public IEnumerator PatientOverseas_RidesWithTheMedic()
		{
			yield return TwoStations();
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			Component patient = null;
			yield return Outside(Middle(There) + 2, one => patient = one);
			Call(Stats(patient), "TakeDamage", 9999f);
			yield return Until(() => OnTrain(patient), 150, "The patient never rode");
			var medic = People("Citizen_PublicServant_Paramedic")[0];
			Assert.AreSame(RideOf(medic), RideOf(patient));
			Assert.AreEqual(2, Network.Trains.SelectMany(train => train.Seats).Count(trip => trip == TripOf(patient)));
			yield return Until(() => !Riding(patient), 60);
			Assert.AreEqual("Incapacitated", StatusOf(patient));
			yield return Until(() => StatusOf(patient) == "Alive" && !Get<bool>(patient, "inBuilding"), 150, "The patient did not recover");
			Assert.IsTrue(OnLand(patient, Here));
			Assert.IsNotNull(hospital);
		}

		[UnityTest]
		public IEnumerator ArrestOverseas_BringsBothBack()
		{
			yield return TwoStations();
			yield return Build(Police, Middle(Here) + 2);
			var station = Made;
			var robber = Robber(Middle(There) + 2);
			yield return Until(() => OnTrain(robber), 150, "The suspect never rode");
			var officer = People("Citizen_PublicServant_PoliceOfficer")[0];
			Assert.AreSame(RideOf(officer), RideOf(robber));
			Assert.AreEqual(2, TripOf(robber).Size);
			yield return Until(() => robber == null, 120, "The suspect was not brought in");
			yield return Until(() => Get<List<GameObject>>(station, "InactiveOfficers").Contains(officer.gameObject), 60);
			Assert.IsEmpty((IEnumerable)Get<object>(Subway, "Rides"));
		}

		[UnityTest]
		public IEnumerator SuspectOnATrain_IsChasedToTheirExit()
		{
			yield return TwoStations();
			yield return Build(Police, Middle(Here) + 2);
			yield return Build(Shop, Middle(There) + 3);
			var robber = Robber(ArcOf(here) + .5f);
			SetAction(robber, "WaitAction", robber, robber.gameObject, 1f);
			Set(robber, "CurrentAction", Make("Citizens.Actions.BuyFromStore", robber, Made));
			yield return Until(() => Riding(robber), 30);
			float health = Get<float>(Stats(robber), "Health");
			yield return Until(() =>
			{
				if (Riding(robber))
				{
					Assert.AreEqual(health, Get<float>(Stats(robber), "Health"));
					Assert.AreNotEqual("Arrested", StatusOf(robber));
				}
				return !Riding(robber);
			}, 90);
			Hold(robber);
			yield return Until(() => robber == null || StatusOf(robber) == "Arrested", 150, "Nobody followed the suspect");
		}

		[UnityTest]
		public IEnumerator MeteorAlarm_CiviliansGetOff_CrewsRideOn()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			yield return Build(FireStation, Middle(Here) + 2);
			yield return Until(() => Riding(person), 60);
			Assert.AreNotEqual(TripStage.Riding, TripOf(person).Stage);
			Call(District("Emergency"), "Alert", 300f);
			yield return Until(() => !Riding(person), 1, "The civilian stayed underground");
			AssertBackOnTheStreet(person);
			Assert.IsTrue(OnLand(person, Here));
			Set(there, "MaxHealth", 5000f);
			Set(there, "Health", 5000f);
			Call(there, "StartFire");
			yield return Until(() => People("Citizen_PublicServant_FireFighter").Any(crew => OnLand(crew, There) && !Riding(crew)), 90, "The crew stayed at home");
			Assert.IsTrue(People("Citizen_Civilian").All(one => !Riding(one)));
		}

		[UnityTest]
		public IEnumerator FireElsewhere_DoesNotStopTheTrains()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			var shop = Made;
			yield return Build("Building_Small_Bank", Middle(Here) + 3);
			Set(Made, "MaxHealth", 5000f);
			Set(Made, "Health", 5000f);
			Call(Made, "StartFire");
			yield return Until(() => Get<List<GameObject>>(shop, "PeopleInside").Contains(person.gameObject), 120);
			Assert.IsTrue(Get<bool>(Made, "IsOnFire"));
		}

		[UnityTest]
		public IEnumerator NewStation_SendsTheCrewToAFireAlreadyBurning()
		{
			yield return Build(FireStation, Middle(Here) + 2);
			yield return Build(Shop, Middle(There) + 2);
			var shop = Made;
			Set(shop, "MaxHealth", 1000f);
			Set(shop, "Health", 1000f);
			Call(shop, "StartFire");
			yield return new WaitForSeconds(5);
			Assert.IsEmpty(People("Citizen_PublicServant_FireFighter"));
			yield return TwoStations();
			yield return Until(() => !Get<bool>(shop, "IsOnFire"), 150);
		}

		[UnityTest]
		public IEnumerator HomeUpgradedMidRide_RiderSurvives()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			yield return PlaceHome(Middle(Here) + 4);
			var other = Made;
			Set(other, "MaxInhabitants", 50);
			yield return Until(() => OnTrain(person), 60);
			Set(Home, "MaxInhabitants", 0);
			Call(Home, "RemoveCitizens");
			yield return null;
			yield return null;
			Assert.IsTrue(person != null, "The rider vanished with their home");
			yield return Until(() => !Riding(person), 60);
			AssertBackOnTheStreet(person);
			yield return Until(() => Get<Component>(person, "HomeBuilding") == other, 150, "The rider never found a new home");
		}

		[UnityTest]
		public IEnumerator HomeDestroyedInAnAlarm_FindsOneAcrossTheSea()
		{
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			yield return Build("SubwayStation", Middle(Here) - 2);
			yield return Build("SubwayStation", Middle(There));
			yield return PlaceHome(Middle(There) + 3);
			var other = Made;
			Set(other, "MaxInhabitants", 50);
			Call(District("Emergency"), "Alert", 20f);
			Object.Destroy(Home.gameObject);
			Call(Home, "RemoveCitizens");
			LetGo(person);
			yield return Until(() => ReferenceEquals(Get<Component>(person, "HomeBuilding"), other), 60, "Never got a home");
			yield return Until(() => Riding(person), 120, "Never took the train");
			yield return Until(() => !Riding(person) && OnLand(person, There), 90, "Never moved");
		}

		[UnityTest]
		public IEnumerator NearerStationAcrossTheSea_LeavesTheFireToTheLocalOne()
		{
			yield return Build("SubwayStation", Middle(Here) - 2);
			yield return Build("SubwayStation", Middle(There));
			var fire = Home;
			yield return Build(FireStation, Middle(Here) + 3);
			var local = Made;
			yield return Build(FireStation, Middle(There) + 3);
			var overseas = Made;
			overseas.transform.position = fire.transform.position;
			Assert.AreSame(overseas, Call(local, "NearestFreeStation", fire.gameObject), "Same land: the nearest one goes");
			overseas.transform.position = Frame.ToWorld(new PlanetCoord(Middle(There), 40));
			local.transform.position = Frame.ToWorld(new PlanetCoord(Middle(Here), 400));
			Assert.AreSame(local, Call(local, "NearestFreeStation", fire.gameObject));
		}

		[UnityTest]
		public IEnumerator RobberDestroyedMidRide_FreesTheirWindow()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			yield return Until(() => OnTrain(person), 60);
			Object.Destroy(person.gameObject);
			yield return null;
			yield return null;
			Assert.IsTrue(Network.Trains.SelectMany(train => train.Seats).All(trip => trip == null));
			Assert.IsEmpty((IEnumerable)Get<object>(Subway, "Rides"));
		}

		[UnityTest]
		public IEnumerator StationDestroyedMidRide_EveryoneSurfaces()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			yield return Until(() => OnTrain(person) && TripOf(person).Arc != Network.Stops[0].Arc && TripOf(person).Arc != Network.Stops[1].Arc, 60);
			Call(here, "Kill");
			Call(there, "Kill");
			yield return Until(() => !Riding(person), 5);
			AssertBackOnTheStreet(person);
			Assert.IsEmpty(Network.Stops);
		}

		[UnityTest]
		public IEnumerator RiderWhoFaints_StillArrives()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			yield return Until(() => OnTrain(person), 60);
			Call(Stats(person), "TakeDamage", 9999f);
			yield return Until(() => !Riding(person), 60);
			AssertBackOnTheStreet(person);
			Assert.IsTrue(OnLand(person, There));
			Assert.AreEqual("Incapacitated", StatusOf(person));
		}

		[UnityTest]
		public IEnumerator ShopDestroyedMidRide_RiderGetsOffAndCarriesOn()
		{
			Component person = null;
			yield return Shopper(one => person = one);
			yield return Until(() => OnTrain(person), 60);
			Call(Made, "Kill");
			yield return Until(() => !Riding(person), 60);
			AssertBackOnTheStreet(person);
			yield return Until(() => ActionOf(person) != null && ActionOf(person).GetType().Name != "WaitAction", 60, "They stopped living");
		}

		[UnityTest]
		public IEnumerator Station_CostsThreePoints_AndIsNeverBuiltAutomatically()
		{
			Assert.AreEqual(3, Get<int>(Prefab(Station).GetComponent("EventCost"), "Cost"));
			var automatic = Get<GameObject[]>(Get<object>(Game, "ConstructionHandler"), "Buildings");
			Assert.IsFalse(automatic.Any(prefab => prefab.name == Station));
			yield break;
		}

		Component Robber(float arc)
		{
			var robber = (Component)Call(Home, "SpawnRobber");
			Put(robber, arc);
			Set(robber, "committedCrime", true);
			return robber;
		}
	}
}
#endif
