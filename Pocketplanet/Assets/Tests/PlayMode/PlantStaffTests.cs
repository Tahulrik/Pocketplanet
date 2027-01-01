#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class PlantStaffTests : TownTest
	{
		float town;

		[SetUp]
		public void EmptyTheTownWithThePlants()
		{
			town = ArcOf(Plant("PowerPlant"));
			Object.Destroy(Home.gameObject);
			foreach (var person in People("CitizenBehaviour"))
				Object.Destroy(person.gameObject);
			StaffingOffDuringTests.Switch(true);
		}

		[TearDown]
		public void NeedNoStaff() => StaffingOffDuringTests.Switch(false);

		static Component Plant(string name) => GameObject.Find(name).GetComponent(GameType("Buildings.UtilityPlant"));
		static bool Works(Component plant) => Get<bool>(plant, "IsOperational");
		static void RunDry(Component plant) => Set(plant, "reserve", 0f);
		static object PostOf(Component place) => Get<object>(place, "Staff") is { } staff
			? Get<IEnumerable>(staff, "Posts").Cast<object>().FirstOrDefault() : null;
		static Component WorkerAt(Component place) => PostOf(place) is { } post && Get<object>(post, "Worker") is { } job ? Get<Component>(job, "Person") : null;
		static bool IsStaffed(Component place) => PostOf(place) is { } post && Get<bool>(post, "IsStaffed");
		static IEnumerator Staffed(Component plant) => Until(() => IsStaffed(plant), 120, "Nobody came to work at the " + plant.name);

		IEnumerator TwoResidents()
		{
			yield return PlaceHome(town + .6f);
			yield return PlaceHome(town + 1.2f);
		}

		[UnityTest]
		public IEnumerator APlantRunsOnForAWhile_ThenStopsUntilSomebodyWorksThere()
		{
			yield return TwoResidents();
			var plant = Plant("PowerPlant");
			Assert.IsTrue(Works(plant));
			RunDry(plant);
			Assert.IsFalse(Works(plant));
			yield return Staffed(plant);
			Assert.IsTrue(Works(plant));
		}

		[UnityTest]
		public IEnumerator BothPlantsGetAWorkerBeforeAnyShop_AlsoInADarkCity()
		{
			yield return TwoResidents();
			yield return Build(Shop, town + 2);
			var shop = Made;
			RunDry(Plant("PowerPlant"));
			RunDry(Plant("WaterPlant"));
			yield return Staffed(Plant("PowerPlant"));
			yield return Staffed(Plant("WaterPlant"));
			Assert.IsTrue(Works(Plant("PowerPlant")) && Works(Plant("WaterPlant")));
			Assert.IsNull(WorkerAt(shop));
		}

		[UnityTest]
		public IEnumerator AShopWorkerMovesToAPlantThatHasNobody()
		{
			yield return TwoResidents();
			var plant = Plant("PowerPlant");
			yield return Until(() => WorkerAt(plant) != null, 20);
			var worker = WorkerAt(plant);
			yield return Build(Shop, town + 2);
			Call(Get<object>(worker, "Job"), "Quit");
			Call(PostOf(Made) ?? NewPostAt(Made), "Hire", worker);
			yield return Until(() => WorkerAt(plant) == worker, 20, "The plant stayed without a worker");
			Assert.IsNull(WorkerAt(Made));
		}

		static object NewPostAt(Component place)
		{
			var staff = Make("Citizens.Jobs.Staff", place);
			Call(staff, "Resize", 1);
			Set(place, "Staff", staff);
			return PostOf(place);
		}

		[UnityTest]
		public IEnumerator InjuredPeopleCanKeepTheLightsOn()
		{
			yield return TwoResidents();
			foreach (var person in People("Citizen_Civilian"))
			{
				Call(Stats(person), "TakeDamage", Get<float>(Stats(person), "Health") - 5f);
				Assert.AreEqual("Injured", StatusOf(person));
			}
			RunDry(Plant("PowerPlant"));
			yield return Staffed(Plant("PowerPlant"));
		}

		[UnityTest]
		public IEnumerator ANewHomeGetsResidents_WhenThePlantsOnlyLackWorkers()
		{
			yield return null;
			RunDry(Plant("PowerPlant"));
			RunDry(Plant("WaterPlant"));
			Object.Instantiate(Get<GameObject[]>(Game, "SmallHouses")[0],
				Frame.ToWorld(new Planet.PlanetCoord(town + .6f, 0)), Quaternion.identity);
			yield return Until(() => People("Citizen_Civilian").Length > 0, 10, "Nobody moved in");
		}
	}
}
#endif
