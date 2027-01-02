#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class StationRoomsTests : TownTest
	{
		static object Guests(Component station) => Get<object>(station, "Guests");
		static int InBeds(Component station) => Get<int>(Guests(station), "Count");
		static void Hurt(Component person, float amount) => Call(Stats(person), "TakeDamage", amount);
		static string Status(Component person) => Get<object>(Stats(person), "CurrentStatus").ToString();

		internal static void Improve(Component station, int index)
		{
			var room = Get<IEnumerable>(station, "InteriorRooms").Cast<object>().ElementAt(index);
			var building = room.GetType().BaseType.GetProperty("IsUnderConstruction");
			building.SetValue(room, true);
			Call(room, "FinishWork");
		}

		[UnityTest]
		public IEnumerator AnInjuredWalker_IsBroughtToHospital_AndLeavesHealthy()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			Component walker = null;
			yield return Outside(Middle(Here), one => walker = one);
			Hurt(walker, 80);
			Assert.AreEqual("Injured", Status(walker));
			yield return Until(() => InBeds(hospital) == 1, 60);
			yield return Until(() => InBeds(hospital) == 0, 30);
			Assert.AreEqual("Alive", Status(walker));
			Assert.IsFalse(Get<bool>(walker, "inBuilding"));
		}

		[UnityTest]
		public IEnumerator AFullHospital_SendsNobody_UntilABedIsFree()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			Set(Guests(hospital), "<ExtraPlaces>k__BackingField", -2);
			Component patient = null;
			yield return Outside(Middle(Here) + 1, one => patient = one);
			Hold(patient);
			Hurt(patient, 1000);
			yield return new WaitForSeconds(10);
			Assert.IsEmpty(People("Citizen_PublicServant_Paramedic"));
			Improve(hospital, 0);
			yield return Until(() => InBeds(hospital) == 1, 60);
		}

		[UnityTest]
		public IEnumerator RoomUpgrades_AddBedsCrewAndWater()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			Improve(Made, 0);
			Improve(Made, 1);
			Improve(Made, 1);
			Assert.AreEqual(3, Get<int>(Guests(Made), "Places"));
			Assert.AreEqual(3, Get<int>(Made, "MaxWorkers"));
			yield return Build(FireStation, Middle(Here) - 2);
			Improve(Made, 0);
			Assert.AreEqual(50, Get<int>(Made, "ExtraWater"));
		}

		static void Stun(Component person) => Set(person, "CurrentAction", Activator.CreateInstance(GameType("Citizens.Actions.StunAction"),
			person, person.gameObject, 6f, Vector2.zero, Get<object>(person, "CurrentAction")));

		[UnityTest]
		public IEnumerator AnOfficerStunnedDuringTheChase_KeepsTheRobberForThemselves()
		{
			yield return Build(Police, Middle(Here) + 2);
			var station = Made;
			Set(station, "MaxWorkers", 2);
			var robber = (Component)Call(Home, "SpawnRobber");
			yield return null;
			Hold(robber);
			Set(robber, "committedCrime", true);
			yield return Until(() => People("Citizen_PublicServant_PoliceOfficer").Length == 1, 10);
			Stun(People("Citizen_PublicServant_PoliceOfficer")[0]);
			yield return Until(() => InBeds(station) == 1, 90);
			Assert.AreEqual(1, People("Citizen_PublicServant_PoliceOfficer").Length);
			Assert.AreEqual(1, Get<IList>(station, "PeopleInside").Cast<GameObject>().Count(person => person == robber.gameObject));
		}

		[UnityTest]
		public IEnumerator TheFainted_GetTheFreeBedBeforeTheInjured()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			Set(Guests(hospital), "<ExtraPlaces>k__BackingField", -2);
			for (int resident = People("Citizen_Civilian").Length; resident < 2; resident++)
				Call(Home, "CreatePerson");
			yield return null;
			var patients = People("Citizen_Civilian").Take(2).ToArray();
			foreach (var patient in patients)
			{
				Call(patient, "SetPersonActive", true);
				Set(patient, "inBuilding", false);
				Put(patient, Middle(Here) + 1);
			}
			Hurt(patients[0], 1000);
			Hurt(patients[1], 80);
			yield return null;
			Assert.AreEqual("Incapacitated", Status(patients[0]));
			Assert.AreEqual("Injured", Status(patients[1]));
			Set(Guests(hospital), "<ExtraPlaces>k__BackingField", -1);
			yield return Until(() => InBeds(hospital) == 1, 60);
			Assert.IsTrue(Get<bool>(patients[0], "inBuilding"));
		}

		[UnityTest]
		public IEnumerator DemolishingTheStation_WhileTheEscortIsStunned_FreesTheRobber()
		{
			yield return Build(Police, Middle(Here) + 2);
			var station = Made;
			var robber = (Component)Call(Home, "SpawnRobber");
			yield return null;
			Hold(robber);
			Set(robber, "committedCrime", true);
			yield return Until(() => Status(robber) == "Arrested", 60);
			Stun(People("Citizen_PublicServant_PoliceOfficer")[0]);
			Call(station, "Kill");
			yield return null;
			yield return null;
			Assert.AreEqual("Alive", Status(robber));
		}

		[UnityTest]
		public IEnumerator DemolishingThePoliceStation_FreesThePrisoner_WhoActsAgain([Values] bool jailed)
		{
			yield return Build(Police, Middle(Here) + 2);
			var station = Made;
			var robber = (Component)Call(Home, "SpawnRobber");
			yield return null;
			Hold(robber);
			Set(robber, "committedCrime", true);
			yield return Until(() => jailed ? InBeds(station) == 1 : Status(robber) == "Arrested", 60);
			Call(station, "Kill");
			yield return null;
			yield return null;
			Assert.IsTrue(robber != null);
			Assert.AreEqual("Alive", Status(robber));
			Assert.IsFalse(Get<bool>(robber, "inBuilding"));
			Assert.IsNotNull(Get<object>(robber, "CurrentAction"));
		}
	}
}
#endif
