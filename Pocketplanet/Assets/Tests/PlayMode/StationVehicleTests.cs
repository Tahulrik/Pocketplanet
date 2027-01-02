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

		static readonly string[] VehicleSirens = { "PoliceSiren", "AmbulanceSiren", "FireTruckSiren" };

		static AudioSource Siren => GameObject.Find("AudioManager").GetComponents<AudioSource>()
			.Single(source => source.clip && VehicleSirens.Contains(source.clip.name));

		[UnityTest]
		public IEnumerator APoliceCarSoundsItsSirenOnlyDuringPursuit()
		{
			Time.timeScale = 1;
			yield return Build(Police, Middle(Here) + 2);
			Equip(Made, "Garage");
			var robber = (Component)Call(Home, "SpawnRobber");
			yield return null;
			Put(robber, Middle(Here) - 3);
			var siren = Siren;
			Set(robber, "committedCrime", true);
			yield return Until(() => siren.volume > 0, 10);
			Assert.AreEqual("PoliceSiren", siren.clip.name);
			Assert.IsFalse(siren.loop);
			yield return Until(() => StatusOf(robber) == "Arrested" && Vehicles.Any(v => Get<bool>(v, "IsMoving")), 30);
			yield return new WaitForSecondsRealtime(.2f);
			Assert.Zero(siren.volume);
		}

		[UnityTest]
		public IEnumerator AFireEngineAndAmbulanceShareOneSiren()
		{
			yield return Build(FireStation, Middle(Here) + 2);
			Equip(Made, "Garage");
			yield return Build(Hospital, Middle(Here) + 3);
			Equip(Made, "Garage");
			Component patient = null;
			yield return Outside(Middle(Here) - 2, one => patient = one);
			Time.timeScale = 1;
			var siren = Siren;
			Call(Stats(patient), "TakeDamage", 80f);
			yield return Until(() => siren.volume > 0, 10);
			Assert.AreEqual("AmbulanceSiren", siren.clip.name);
			Call(Home, "StartFire");
			yield return Until(() => Vehicles.Count(v => Get<bool>(v, "IsMoving")) == 2, 5);
			Assert.AreSame(siren, Siren);
			Assert.AreEqual("AmbulanceSiren", siren.clip.name);
			yield return Until(() => siren.volume == 0, 5);
			yield return new WaitForSecondsRealtime(.4f);
			Assert.Zero(siren.volume);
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
		public IEnumerator SavedPadsStayOnTheirWingsAfterGrowth([Values(FireStation, Police, Hospital)] string prefab)
		{
			yield return Build(prefab, Middle(Here) + 2);
			var record = Make("Saving.SavedValues");
			Call(record, "Set", "small", "1");
			Call(record, "Set", "core", "1");
			Call(record, "Set", "modules", "1 1");
			Call(Made, "Prepare", record);
			Call(Made, "LoadUpgrades", record);
			CheckLandingSites(prefab, .44f, prefab == Hospital ? .74f : .44f);
			Call(Made, "EnlargeCore");
			CheckLandingSites(prefab, .59f, prefab == Hospital ? 1.04f : .59f);
		}

		void CheckLandingSites(string prefab, float low, float high)
		{
			var wall = Get<SpriteRenderer>(Made, "Facade");
			var pads = wall.transform.Cast<Transform>().Where(child => child.name == "Helipad")
				.Select(child => child.localPosition).OrderBy(p => p.x).ToArray();
			Assert.AreEqual(2, pads.Length);
			Assert.AreEqual(low, pads[0].y - wall.sprite.bounds.min.y, .001f);
			Assert.AreEqual(high, pads[1].y - wall.sprite.bounds.min.y, .001f);
			Assert.GreaterOrEqual(pads[1].x - pads[0].x, .48f);
			if (prefab == FireStation)
			{
				Assert.GreaterOrEqual(pads[0].x - wall.sprite.bounds.min.x - .24f, .264f);
				Assert.LessOrEqual(pads[1].x - wall.sprite.bounds.min.x + .18f, 1.174f);
			}
			if (prefab == Police)
				Assert.IsTrue(pads.All(p => Mathf.Abs(p.x) - .24f > .16f));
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
			var siren = Siren;
			Call(shop, "StartFire");
			yield return Until(() => siren.volume > 0, 20);
			Assert.IsTrue(Vehicles.Any(one => Get<bool>(one, "IsMoving")));
			Assert.AreEqual("FireTruckSiren", siren.clip.name);
			yield return Until(() => !Get<bool>(shop, "IsOnFire"), 90);
			yield return Until(() => Vehicles.Any(one => Get<bool>(one, "IsMoving")), 20);
			yield return null;
			Assert.Zero(siren.volume);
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
			var sources = GameObject.Find("AudioManager").GetComponents<AudioSource>();
			bool RotorAudible() => sources.Any(s => s.loop && s.clip && s.clip.name == "Rotor" && s.volume > 0);
			yield return Until(RotorAudible, 30);
			Assert.IsTrue(Vehicles.Any(one => Get<bool>(one, "IsMoving")));
			Assert.Zero(Siren.volume);
			yield return Until(() => InBeds(hospital) == 1, 90);
			yield return Until(() => InBeds(hospital) == 0, 30);
			Assert.AreEqual("Alive", StatusOf(patient));
			Assert.IsTrue(OnLand(patient, Here));
			yield return Until(() => Vehicles.All(one => Get<bool>(one, "IsFree")), 30);
			yield return new WaitForSecondsRealtime(.3f);
			Assert.IsFalse(RotorAudible());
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
