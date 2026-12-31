#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class EmergencyCrewTests
	{
		const BindingFlags Members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
		const string Shop = "Building_Normal_Store_Donut";
		const string Hospital = "Special_Building_Hospital_White";
		const string Police = "Special_Building_Politi";
		const string FireStation = "Special_Building_BrandStation";
		const string Officer = "Citizens.Citizen_PublicServant_PoliceOfficer";
		const string Medic = "Citizens.Citizen_PublicServant_Paramedic";
		const string Firefighter = "Citizens.Citizen_PublicServant_FireFighter";

		const float TownArc = 12f;

		Component home;
		Component made;

		[UnitySetUp]
		public IEnumerator StartTown()
		{
			yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
				new LoadSceneParameters(LoadSceneMode.Single));
			yield return null;
			yield return null;
			var game = Object.FindAnyObjectByType(GameType("GameHandler"));
			yield return Place(Get<GameObject[]>(game, "SmallHouses")[0], "Buildings.Building_Normal_Residence");
			home = made;
			Time.timeScale = 8;
		}

		[TearDown]
		public void NormalSpeed() => Time.timeScale = 1;

		[UnityTest]
		public IEnumerator AShopRobberIsCaught_AndTheOfficerIsFreeAgain()
		{
			yield return Build(Police);
			var station = made;
			yield return Build(Shop);
			var shop = made;
			for (int robbery = 0; robbery < 2; robbery++)
			{
				Set(shop, "moneyAmount", 200f);
				var robber = RobShop(shop);
				yield return Until(() => robber == null || Status(robber) == "Arrested", 60);
				Assert.IsTrue(robber != null, "The robber got away");
				yield return Until(() => Roster(station, "InactiveOfficers").Count == 1, 60);
				Assert.IsTrue(robber != null && Inside(station).Contains(robber.gameObject), "The robber was not jailed");
				yield return Until(() => robber == null, 60);
			}
			Assert.AreEqual(1, People(Officer).Length);
		}

		[UnityTest]
		public IEnumerator OneCrimeSendsOneOfficer_WhateverElseIsBuilt()
		{
			yield return Build(Police);
			Set(made, "MaxWorkers", 3);
			yield return Build(Shop);
			var shop = made;
			yield return Build(Hospital);
			yield return Build(FireStation);
			Set(shop, "moneyAmount", 200f);
			var robber = RobShop(shop);
			yield return Until(() => Get<bool>(robber, "committedCrime"), 60);
			yield return Until(() => People(Officer).Length > 0, 10);
			yield return new WaitForSeconds(3);
			Assert.AreEqual(1, People(Officer).Length);
		}

		[UnityTest]
		public IEnumerator AMuggerTakesTheVictimsMoney()
		{
			Component victim = null;
			yield return SomeoneOutside(person => victim = person);
			var robber = (Component)Call(home, "SpawnRobber");
			yield return null;
			float before = Get<float>(Stats(victim), "MoneyAmount");
			Hold(victim);
			Set(robber, "CurrentAction", Activator.CreateInstance(GameType("Citizens.Actions.RobPersonAction"), robber, victim));
			yield return Until(() => robber == null || Get<float>(Get<object>(robber, "CurrentAction"), "RobbedMoney") > 10, 60);
			Assert.IsTrue(robber != null);
			float stolen = Get<float>(Get<object>(robber, "CurrentAction"), "RobbedMoney");
			Assert.AreEqual(before - stolen, Get<float>(Stats(victim), "MoneyAmount"), .1f);
		}

		[UnityTest]
		public IEnumerator AFaintedCitizenIsCarriedToHospital_AndWalksOutHealthy()
		{
			yield return Build(Hospital);
			var hospital = made;
			Component patient = null;
			yield return SomeoneOutside(person => patient = person);
			Hurt(patient, 1000);
			yield return Until(() => patient == null || Get<bool>(patient, "inBuilding"), 60);
			Assert.IsTrue(patient != null, "The patient was removed from the game");
			Assert.IsTrue(Inside(hospital).Contains(patient.gameObject));
			yield return Until(() => Status(patient) == "Alive", 60);
			Assert.IsFalse(Get<bool>(patient, "inBuilding"));
			Assert.IsFalse(Inside(hospital).Contains(patient.gameObject));
			Assert.AreEqual(100, Get<float>(Stats(patient), "Health"));
			yield return Until(() => Roster(hospital, "InactiveParamedics").Count == 1, 60);
		}

		[UnityTest]
		public IEnumerator WithoutAHospital_AFaintedCitizenWakesUp()
		{
			Component patient = null;
			yield return SomeoneOutside(person => patient = person);
			Hurt(patient, 1000);
			yield return new WaitForSeconds(40);
			Assert.AreEqual("Incapacitated", Status(patient));
			yield return Until(() => patient == null || Status(patient) == "Alive", 100);
			Assert.IsTrue(patient != null);
		}

		[UnityTest]
		public IEnumerator WhenThePatientDisappears_TheMedicReturnsToTheRoster([Values] bool carrying)
		{
			yield return Build(Hospital);
			var hospital = made;
			Component patient = null;
			yield return SomeoneOutside(person => patient = person);
			Hold(patient);
			patient.transform.position = FarFrom(hospital);
			Hurt(patient, 1000);
			var start = patient.transform.position;
			if (carrying)
				yield return Until(() => Vector2.Distance(start, patient.transform.position) > 1, 90);
			else
				yield return new WaitForSeconds(2);
			Object.Destroy(patient.gameObject);
			yield return Until(() => Roster(hospital, "InactiveParamedics").Count == 1, 90);
			Assert.AreEqual(1, Inside(hospital).Count);
		}

		[UnityTest]
		public IEnumerator DemolishingTheHospital_LeavesItsPatientsOutside()
		{
			yield return Build(Hospital);
			Component patient = null;
			yield return SomeoneOutside(person => patient = person);
			Hurt(patient, 1000);
			yield return Until(() => Get<bool>(patient, "inBuilding"), 60);
			Call(made, "Kill");
			yield return null;
			yield return null;
			Assert.IsTrue(patient != null);
			Assert.IsFalse(Get<bool>(patient, "inBuilding"));
			Assert.IsTrue(patient.transform.GetChild(0).gameObject.activeSelf);
		}

		[UnityTest]
		public IEnumerator AnArrestedRobberStaysArrestedWhenHurt()
		{
			var robber = (Component)Call(home, "SpawnRobber");
			yield return null;
			var stats = Stats(robber);
			var status = stats.GetType().GetField("CurrentStatus");
			status.SetValue(stats, Enum.Parse(status.FieldType, "Arrested"));
			Hurt(robber, 10);
			Assert.AreEqual("Arrested", Status(robber));
		}

		[UnityTest]
		public IEnumerator WhenTheBurningBuildingIsGone_TheFirefighterReturnsToTheRoster()
		{
			yield return Build(FireStation);
			var station = made;
			yield return Build(Shop);
			Call(made, "StartFire");
			yield return null;
			Assert.AreEqual(1, People(Firefighter).Length);
			Object.Destroy(made.gameObject);
			Call(made, "StopFire");
			yield return Until(() => Roster(station, "InactiveFireFighters").Count == 1, 90);
		}

		[UnityTest]
		public IEnumerator SomeoneFaintingWhileTheOnlyMedicIsBusy_IsStillTreated()
		{
			yield return Build(Hospital);
			var hospital = made;
			var people = People("Citizens.Citizen_Civilian").Take(2).ToArray();
			foreach (var person in people)
			{
				Call(person, "SetPersonActive", true);
				Set(person, "inBuilding", false);
				Hold(person);
				person.transform.position = FarFrom(hospital);
			}
			Hurt(people[0], 80);
			yield return Until(() => Status(people[0]) == "Alive", 60);
			yield return new WaitForSeconds(15);
			Hurt(people[1], 1000);
			yield return Until(() => Get<bool>(people[1], "inBuilding"), 90);
		}

		[UnityTest]
		public IEnumerator DemolishingTheStationDuringAnArrest_LetsTheRobberGo()
		{
			yield return Build(Police);
			var station = made;
			yield return Build(Shop);
			Set(made, "moneyAmount", 200f);
			var robber = RobShop(made);
			yield return Until(() => Get<bool>(Get<object>(robber, "CurrentAction"), "actionPaused"), 60);
			Call(station, "Kill");
			yield return Until(() => robber == null, 90);
		}

		[UnityTest]
		public IEnumerator ASuspectWhoWalksOffDuringTheArrest_IsChasedAgain()
		{
			yield return Build(Police);
			var robber = (Component)Call(home, "SpawnRobber");
			yield return null;
			Hold(robber);
			Set(robber, "committedCrime", true);
			yield return Until(() => People(Officer).Length == 1, 5);
			var officer = People(Officer)[0];
			yield return Until(() => Get<bool>(Get<object>(robber, "CurrentAction"), "actionPaused"), 90);
			robber.transform.position = FarFrom(robber);
			yield return Until(() => Status(robber) == "Arrested", 90);
			Assert.Less(Vector2.Distance(robber.transform.position, officer.transform.position), .6f);
		}

		[UnityTest]
		public IEnumerator EveryCrewAndRobberGetsTheRightOutfit()
		{
			LogAssert.NoUnexpectedReceived();
			for (int i = 0; i < 30; i++)
				Call(home, "SpawnRobber");
			yield return null;
			var outfit = Resources.Load<GameObject>("CitizenParts/Special/Robber_01").GetComponent<SpriteRenderer>().sprite;
			foreach (var robber in People("Citizens.Citizen_Criminal_Robber"))
				Assert.IsTrue(robber.GetComponentsInChildren<SpriteRenderer>(true).Any(layer => layer.sprite == outfit));
		}

		Component RobShop(Component shop)
		{
			var robber = (Component)Call(home, "SpawnRobber");
			Set(robber, "CurrentAction", Activator.CreateInstance(GameType("Citizens.Actions.RobStoreAction"), robber, shop));
			return robber;
		}

		IEnumerator SomeoneOutside(Action<Component> found)
		{
			Component person = null;
			yield return Until(() => (person = People("Citizens.Citizen_Civilian").FirstOrDefault(one => !Get<bool>(one, "inBuilding"))) != null, 60);
			person.transform.position = OnTheRim(TownArc);
			found(person);
		}

		// An endless wait keeps someone from walking indoors while a test needs them on the street.
		static void Hold(Component person) =>
			Set(person, "CurrentAction", Activator.CreateInstance(GameType("Citizens.Actions.WaitAction"), person, person.gameObject, 9999));

		static IEnumerator Until(Func<bool> done, float gameSeconds)
		{
			float limit = Time.time + gameSeconds;
			while (!done())
			{
				Assert.Less(Time.time, limit, "Took too long");
				yield return null;
			}
		}

		IEnumerator Build(string prefab) => Place(Resources.Load<GameObject>("Buildings/Special/" + prefab), "Buildings.Building");

		IEnumerator Place(GameObject prefab, string type)
		{
			made = Object.Instantiate(prefab, OnTheRim(TownArc), Quaternion.identity).GetComponent(GameType(type));
			yield return null;
			yield return null;
			Assert.IsTrue(Get<bool>(made, "IsOperational"));
		}

		static Vector3 OnTheRim(float arc) => PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(arc, 0));

		// As far as a new station sends its crew, on the same continent.
		static Vector3 FarFrom(Component thing)
		{
			var land = new LandMap(PlanetHost.Active.Planet.Surface.Profile);
			float from = PlanetHost.Active.Planet.Frame.ToCoord(thing.transform.position).Arc;
			return OnTheRim(Enumerable.Range(0, 480).Select(i => i * .1f)
				.Where(arc => !land.IsSea(arc) && land.Walk(from, arc) < 2.6f).OrderBy(arc => land.Walk(from, arc)).Last());
		}

		static void Hurt(Component person, float amount) => Call(Stats(person), "TakeDamage", amount);
		static Component Stats(Component person) => Get<Component>(person, "stats");
		static string Status(Component person) => Get<object>(Stats(person), "CurrentStatus").ToString();
		static IList Roster(Component station, string name) => Get<IList>(station, name);
		static IList Inside(Component building) => Get<IList>(building, "PeopleInside");
		static Component[] People(string type) => Object.FindObjectsByType(GameType(type)).Cast<Component>().ToArray();
		static Type GameType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
		static T Get<T>(object target, string name) => (T)(target.GetType().GetProperty(name, Members)?.GetValue(target)
			?? target.GetType().GetField(name, Members)?.GetValue(target));
		static void Set(object target, string name, object value) => target.GetType().GetField(name, Members).SetValue(target, value);
		static object Call(object target, string name, params object[] arguments) =>
			target.GetType().GetMethod(name, Members).Invoke(target, arguments);
	}
}
#endif
