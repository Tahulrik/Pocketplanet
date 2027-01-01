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
	public class StationVehicleTests : TownTest
	{
		static int InBeds(Component station) => Get<int>(Get<object>(station, "Guests"), "Count");
		static Component[] Vehicles => Object.FindObjectsByType(GameType("Citizens.Vehicle")).Cast<Component>().ToArray();

		static bool Add(Component station, string module, Component payer) => (bool)Call(station, "TryAddModule",
			Enum.Parse(GameType("Buildings.StationModule"), module), payer);

		static void Equip(Component station, string module)
		{
			if (!Get<bool>(station, "IsUpgraded"))
				Call(station, "EnlargeCore");
			Call(station, "EndModule", Enum.Parse(GameType("Buildings.StationModule"), module), true);
		}

		IEnumerator Injured(float arc, Action<Component> found)
		{
			Component patient = null;
			yield return Outside(arc, one => patient = one);
			Call(Stats(patient), "TakeDamage", 80f);
			found(patient);
		}

		[UnityTest]
		public IEnumerator AModule_NeedsTheBiggerBuilding_AndIsPaidOnce()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			Set(Game, "gamePoints", 20);
			Assert.IsFalse(Add(hospital, "Garage", Game));
			Call(hospital, "EnlargeCore");
			Assert.IsFalse(Add(hospital, "Helipad", Game));
			Assert.IsTrue(Add(hospital, "Garage", Game));
			Assert.IsFalse(Add(hospital, "Garage", Game));
			Assert.AreEqual(17, Get<int>(Game, "gamePoints"));
			FinishWork(hospital);
			yield return Until(() => Get<int>(Get<object>(hospital, "Fleet"), "Count") == 1, 40);
			Assert.AreEqual(1, Vehicles.Length);
		}

		[UnityTest]
		public IEnumerator AHelipad_NeedsTheThirdLevel_AndThreeModulesNeverShareAPlace()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			object helipad = Enum.Parse(GameType("Buildings.StationModule"), "Helipad");
			Equip(hospital, "Garage");
			Assert.IsFalse((bool)Call(hospital, "HasPlaceFor", helipad));
			Call(hospital, "EnlargeCore");
			Assert.IsTrue((bool)Call(hospital, "HasPlaceFor", helipad));
			Equip(hospital, "Helipad");
			Equip(hospital, "Helipad");
			Assert.IsFalse((bool)Call(hospital, "HasPlaceFor", helipad));
			Assert.IsFalse(Get<bool>(hospital, "HasUpgrades"));
			var places = hospital.GetComponentsInChildren<Transform>().Where(part => part.name is "Garage" or "Helipad")
				.Select(part => part.localPosition).ToArray();
			Assert.AreEqual(3, places.Length);
			Assert.AreEqual(3, places.Distinct().Count());
		}

		[UnityTest]
		public IEnumerator ACar_ReachesFurtherThanACrewOnFoot()
		{
			var shores = Shores(Here);
			yield return Build(Hospital, shores[0] + 1);
			var hospital = Made;
			Component patient = null;
			yield return Outside(shores[0] + 7.5f, one => patient = one);
			Equip(hospital, "Helipad");
			Call(Get<object>(hospital, "Fleet"), "Retire");
			Assert.IsFalse((bool)Call(hospital, "Serves", patient));
			Equip(hospital, "Garage");
			Assert.IsTrue((bool)Call(hospital, "Serves", patient));
			Call(Stats(patient), "TakeDamage", 80f);
			yield return Until(() => Vehicles.Any(one => Get<bool>(one, "IsMoving")), 20);
			yield return Until(() => InBeds(hospital) == 1, 60);
			yield return Until(() => Vehicles.All(one => Get<bool>(one, "IsFree")), 60);
		}

		[UnityTest]
		public IEnumerator AParkedHelicopter_FollowsItsBuildingToAnotherLayer()
		{
			yield return Build(Hospital, Middle(Here));
			var hospital = Made;
			Equip(hospital, "Helipad");
			var deck = hospital.GetComponentsInChildren<Transform>().First(part => part.name == "Deck");
			hospital.transform.localScale *= .82f;
			yield return null;
			Assert.Less(Vector2.Distance(deck.position, Vehicles[0].transform.position), .01f);
		}

		[UnityTest]
		public IEnumerator APoliceCar_BringsARobberIn([Values("Garage", "Helipad")] string module)
		{
			yield return Build(Police, Middle(Here) + 2);
			var station = Made;
			Equip(station, module);
			var robber = (Component)Call(Home, "SpawnRobber");
			yield return null;
			Put(robber, module == "Garage" ? Middle(Here) - 3 : Middle(There));
			Set(robber, "committedCrime", true);
			yield return Until(() => InBeds(station) == 1, 90);
			Assert.IsFalse(robber.transform.GetChild(0).gameObject.activeSelf);
		}

		[UnityTest]
		public IEnumerator AFireEngine_PutsOutAFire_AndDrivesHome()
		{
			yield return Build(FireStation, Middle(Here) + 3);
			var station = Made;
			Equip(station, "Garage");
			yield return Build(Shop, Middle(Here) - 2);
			var shop = Made;
			Call(shop, "StartFire");
			yield return Until(() => Vehicles.Any(one => Get<bool>(one, "IsMoving")), 20);
			yield return Until(() => !Get<bool>(shop, "IsOnFire"), 90);
			yield return Until(() => Vehicles.All(one => Get<bool>(one, "IsFree")), 60);
		}

		[UnityTest]
		public IEnumerator AHelicopter_BringsAPatientFromAnUnconnectedContinent()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			Component patient = null;
			yield return Injured(Middle(There), one => patient = one);
			yield return new WaitForSeconds(5);
			Assert.IsEmpty(People("Citizen_PublicServant_Paramedic"));
			Equip(hospital, "Helipad");
			yield return Until(() => InBeds(hospital) == 1, 90);
			yield return Until(() => InBeds(hospital) == 0, 30);
			Assert.AreEqual("Alive", StatusOf(patient));
			Assert.IsTrue(OnLand(patient, Here));
			yield return Until(() => Vehicles.All(one => Get<bool>(one, "IsFree")), 30);
		}

		[UnityTest]
		public IEnumerator DemolishingTheStation_StillBringsThePassengerAshore()
		{
			yield return Build(Hospital, Middle(Here) + 2);
			var hospital = Made;
			Equip(hospital, "Helipad");
			Component patient = null;
			yield return Injured(Middle(There), one => patient = one);
			yield return Until(() => Get<bool>(patient, "inBuilding") && Land.IsSea(ArcOf(Vehicles[0])), 90);
			Call(hospital, "Kill");
			yield return Until(() => !Get<bool>(patient, "inBuilding"), 30);
			Assert.IsFalse(Land.IsSea(ArcOf(patient)));
			Assert.AreEqual(0f, HeightOf(patient), .05f);
			Assert.IsTrue(patient.transform.GetChild(0).gameObject.activeSelf);
			yield return null;
			Assert.IsEmpty(Vehicles);
		}
	}
}
#endif
