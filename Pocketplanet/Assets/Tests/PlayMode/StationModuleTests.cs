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
	/// <summary>What the laboratory, the laser and the medical bay do while somebody is in the core.</summary>
	public class StationModuleTests : SpaceportFixture
	{
		const float Recharge = 120.1f;
		const float SecondsPerPoint = 10f;

		static object Stations => Get<object>(Orbit, "Stations");
		static object Modules => Get<object>(Station, "Modules");
		static float Charge => (float)Call(Modules, "ChargeAt", LaserDock);
		static int Patients => ((IEnumerable)Get<object>(Call(Modules, "BayAt", BayDock), "Patients")).Cast<object>().Count();
		static int Setbacks(Component person) => Get<int>(Get<object>(person, "mood"), "Setbacks");
		static void Suffer(Component person, int amount) => Call(Get<object>(person, "mood"), "Suffer", amount);

		const int LaserDock = 3;
		const int BayDock = 2;

		void Build(params StationPart[] parts)
		{
			AddPart(StationPart.Core);
			foreach (var part in parts)
				AddPart(part);
		}

		[UnityTest]
		public IEnumerator EachLaboratoryAddsAPointToTheDailyAward()
		{
			Build(StationPart.Laboratory, StationPart.Laboratory);
			Assert.AreEqual(2, Get<int>(Stations, "Laboratories"));
			var award = GameType("DailyAward").GetMethod("OfScience", Members).Invoke(null, new object[] { 2 });
			Assert.AreEqual(2, Get<int>(award, "Total"));
			yield return null;
		}

		[UnityTest]
		public IEnumerator AChargedLaserTakesTheMeteor_AndRecharges()
		{
			Build(StationPart.Laser);
			Assert.AreEqual(0f, Charge, "It arrives empty");
			Move(Recharge);
			Assert.AreEqual(1f, Charge);
			var meteor = SpawnMeteor(true);
			Assert.IsEmpty(Missiles(), "The silo saves its missile");
			for (int frame = 0; frame < 600 && !Get<bool>(meteor, "isDestroyed"); frame++)
				yield return null;
			Assert.Less(Charge, .5f);
			Assert.IsTrue(Get<bool>(Station, "Exists"));
		}

		[UnityTest]
		public IEnumerator AnEmptyLaserLeavesTheMeteorToTheSilo()
		{
			Build(StationPart.Laser);
			var meteor = SpawnMeteor(true);
			Assert.IsFalse((bool)Call(Get<object>(Orbit, "Lasers"), "Answers", meteor));
			yield return null;
		}

		[UnityTest]
		public IEnumerator TheStationCannotPowerTheCityDuringABlackout()
		{
			Build(StationPart.Habitation, StationPart.MedicalBay, StationPart.Laboratory, StationPart.Laser);
			var grid = (Component)Object.FindAnyObjectByType(GameType("Buildings.PlanetUtilities"));
			foreach (var plant in Get<IEnumerable>(grid, "Plants").Cast<Component>().Where(plant => Get<object>(plant, "Service").ToString() == "Power").ToList())
				Call(grid, "Unregister", new object[] { plant }, GameType("Buildings.UtilityPlant"));
			bool Powered() => (bool)Call(grid, "HasPower", (Vector2)silo.transform.position);
			Assert.IsFalse(Powered());
			Assert.IsFalse(Get<bool>(grid, "OnBackup"));
			yield return null;
		}

		[UnityTest]
		public IEnumerator AMedicalBayKeepsTwoPatients_AndHealsThemSlowly()
		{
			yield return Board(3);
			AddPart(StationPart.MedicalBay);
			foreach (var person in people)
				Suffer(person, 3);
			ReachStation();
			Assert.AreEqual(2, Patients);
			ReturnHome();
			Assert.AreEqual(1, people.Count(person => !Hidden(person)), "Only the one without a bed flies home");
			var patient = people.First(Hidden);
			Move(SecondsPerPoint);
			Assert.AreEqual(2, Setbacks(patient));
			Move(SecondsPerPoint * 2f);
			Assert.AreEqual(0, Setbacks(patient));
			Tick(.01f);
			Tick(Timer);
			ReachStation();
			ReturnHome();
			AssertEveryoneIsBack();
		}

		[UnityTest]
		public IEnumerator ALostMedicalBaySendsItsPatientsDown()
		{
			yield return Board(1);
			AddPart(StationPart.MedicalBay);
			Suffer(people[0], 3);
			ReachStation();
			HitStation();
			Assert.IsTrue(Hidden(people[0]));
			Move(3.1f);
			AssertEveryoneIsBack();
		}

		static object Call(object target, string name, object[] arguments, System.Type type) =>
			target.GetType().GetMethod(name, Members, null, new[] { type }, null).Invoke(target, arguments);
	}
}
#endif
