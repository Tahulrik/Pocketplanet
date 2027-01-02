#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class WaitingRoomPlayTests : TownTest
	{
		const string Station = "SubwayStation";

		Component here;
		WaitingRoom hall;

		static TransitNetwork Network => Get<TransitNetwork>(District("Subway"), "Network");
		static object TravelOf(Component person) => Get<object>(person, "Travel");
		static bool Riding(Component person) => Get<bool>(TravelOf(person), "Riding");
		static bool TurnedAway(Component person) => Get<bool>(TravelOf(person), "IsTurnedAway");

		IEnumerator FullStation()
		{
			yield return Build(Station, Middle(Here) - 2);
			here = Made;
			yield return Build(Station, Middle(There));
			yield return Until(() => Network.Stops.Count == 2, 2);
			hall = Get<WaitingRoom>(here, "WaitingRoom");
			hall.Enter(hall.Places);
		}

		[UnityTest]
		public IEnumerator ResidentAtAFullStation_StaysOnTheirOwnSideForAWhile()
		{
			yield return FullStation();
			yield return Build(Shop, Middle(There) + 2);
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			var errand = SetAction(person, "BuyFromStore", person, Made);
			yield return Until(() => ActionOf(person) != errand, 60);
			Assert.IsTrue(Get<bool>(TravelOf(person), "StaysLocal"));
			Assert.IsFalse((bool)Call(GameType("Citizens.Reach"), "CanReach", person, Made));
			Assert.IsTrue((bool)Call(GameType("Citizens.Reach"), "CanCommute", person, Made));
			Assert.IsTrue((bool)Call(GameType("Citizens.Reach"), "Connected", person, Made));
			Assert.IsTrue(OnLand(person, Here));
			Assert.AreEqual(hall.Places, hall.Taken);
		}

		[UnityTest]
		public IEnumerator FireCrewAtAFullStation_WaitsOutsideAndGetsIn()
		{
			yield return Build(FireStation, Middle(Here));
			yield return FullStation();
			yield return Build(Shop, Middle(There) + 2);
			Set(Made, "MaxHealth", 100000f);
			Set(Made, "Health", 100000f);
			Call(Made, "StartFire");
			Component crew = null;
			yield return Until(() => (crew = People("Citizen_PublicServant_FireFighter").FirstOrDefault(TurnedAway)) != null, 90);
			yield return new WaitForSeconds(20);
			Assert.IsTrue(crew != null && TurnedAway(crew) && OnLand(crew, Here), "The crew left the door");
			hall.Leave(1);
			yield return Until(() => Riding(crew), 5);
		}

		[UnityTest]
		public IEnumerator StuckFireCrew_LeavesTheFireToACrewOverThere()
		{
			yield return Build(FireStation, Middle(Here));
			yield return FullStation();
			yield return Build(Shop, Middle(There) + 2);
			var shop = Made;
			Set(shop, "MaxHealth", 100000f);
			Set(shop, "Health", 100000f);
			Call(shop, "StartFire");
			Component crew = null;
			yield return Until(() => (crew = People("Citizen_PublicServant_FireFighter").FirstOrDefault(TurnedAway)) != null, 90);
			yield return Build(FireStation, Middle(There) + 4.2f);
			yield return Until(() => ActionOf(crew) == null || Get<GameObject>(ActionOf(crew), "CurrentActionTarget") != shop.gameObject, 60);
			Assert.IsTrue(OnLand(crew, Here));
		}

		[UnityTest]
		public IEnumerator ClosingTheOtherStation_SendsTheWaitingCrewHome()
		{
			yield return Build(FireStation, Middle(Here));
			yield return FullStation();
			var there = Made;
			yield return Build(Shop, Middle(There) + 2);
			Set(Made, "MaxHealth", 100000f);
			Set(Made, "Health", 100000f);
			Call(Made, "StartFire");
			Component crew = null;
			yield return Until(() => (crew = People("Citizen_PublicServant_FireFighter").FirstOrDefault(TurnedAway)) != null, 90);
			Call(there, "Kill");
			yield return Until(() => Get<bool>(crew, "inBuilding") && !Riding(crew), 60);
		}

		[UnityTest]
		public IEnumerator SomeoneRefusedOnce_RemembersThatDoorAfterARide()
		{
			yield return FullStation();
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			var doorway = Make("Citizens.Doorway");
			var stop = Get<TransitStop>(here, "Stop");
			Assert.IsFalse((bool)Call(doorway, "Admits", person, stop));
			Call(doorway, "Enter", person, Network.Stops.First(one => one != stop));
			Assert.IsTrue(Get<System.Collections.Generic.List<TransitStop>>(doorway, "refused").Contains(stop));
			Call(doorway, "Forget", person);
			Assert.IsEmpty(Get<System.Collections.Generic.List<TransitStop>>(doorway, "refused"));
		}

		[UnityTest]
		public IEnumerator MedicAtAFullStation_KeepsThePatient()
		{
			yield return Build(Hospital, Middle(Here));
			yield return Build(Station, Middle(Here) - 2);
			yield return Build(Station, Middle(There));
			var there = Made;
			yield return Until(() => Network.Stops.Count == 2, 2);
			Component patient = null;
			yield return Outside(Middle(Here), one => patient = one);
			Put(patient, Middle(There) + 2);
			Call(Stats(patient), "TakeDamage", 100000f);
			Component medic = null;
			yield return Until(() => (medic = People("Citizen_PublicServant_Paramedic").FirstOrDefault(one => OnLand(one, There) && !Riding(one))) != null, 120);
			hall = Get<WaitingRoom>(there, "WaitingRoom");
			hall.Enter(hall.Places - 1);
			yield return Until(() => TurnedAway(medic), 60);
			yield return new WaitForSeconds(10);
			Assert.IsTrue(TurnedAway(medic), "One place is not enough for two");
			Assert.Less(Vector2.Distance(medic.transform.position, patient.transform.position), .1f);
			hall.Leave(1);
			yield return Until(() => Riding(medic) && Riding(patient), 5);
		}

		[UnityTest]
		public IEnumerator RobberAtAFullStation_IsNotRemoved()
		{
			yield return FullStation();
			yield return Build(Shop, Middle(There) + 2);
			var robber = (Component)Call(Home, "SpawnRobber");
			SetAction(robber, "RobStoreAction", robber, Made);
			yield return Until(() => TurnedAway(robber), 60);
			yield return new WaitForSeconds(10);
			Assert.IsTrue(robber != null && TurnedAway(robber));
			hall.Leave(1);
			yield return Until(() => Riding(robber), 5);
		}
	}
}
#endif
