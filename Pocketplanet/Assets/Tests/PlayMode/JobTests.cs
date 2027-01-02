#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class JobTests : TownTest
	{
		[SetUp]
		public void BeginWithStaff()
		{
			MovePlantsOutOfReach();
			NeedStaff();
		}

		static void NeedStaff() => StaffingOffDuringTests.Switch(true);
		static void NeedNoStaff() => StaffingOffDuringTests.Switch(false);

		[TearDown]
		public void NeedNothing()
		{
			NeedNoStaff();
			StaffingOffDuringTests.SwitchGoods(false);
		}

		static bool Trading(Component shop) => Get<bool>(shop, "Trading");
		static object JobOf(Component person) => Get<object>(person, "Job");
		static object PostOf(Component place) => Get<object>(place, "Staff") is { } staff
			? Get<IEnumerable>(staff, "Posts").Cast<object>().FirstOrDefault() : null;
		static Component WorkerAt(Component place) => PostOf(place) is { } post && Get<object>(post, "Worker") is { } job ? Get<Component>(job, "Person") : null;
		static bool SignHangs(Component place) => place.GetComponentsInChildren<Transform>(true)
			.Any(part => part.name == "Vacancy sign" && part.gameObject.activeSelf);
		static int Overwork(Component person) => Get<int>(JobOf(person), "Penalty");

		static IEnumerator Staffed(Component place) => Until(() => WorkerAt(place) != null && Get<bool>(PostOf(place), "IsStaffed"), 90, "Nobody came to work");

		[UnityTest]
		public IEnumerator AShopOpensWhenItsWorkerArrives_AndHangsASignUntilThen()
		{
			yield return Build(Shop, Middle(Here) + 2);
			yield return new WaitForSeconds(1.5f);
			Assert.IsFalse(Trading(Made));
			Assert.IsTrue(SignHangs(Made));
			yield return Staffed(Made);
			yield return new WaitForSeconds(1);
			Assert.IsTrue(Trading(Made));
			Assert.IsFalse(SignHangs(Made));
		}

		[UnityTest]
		public IEnumerator WhoeverHasAJob_IsAsWealthyAsTheirWorkplace_HoweverFarAway()
		{
			yield return PlaceHome(Middle(Here) - 1);
			yield return Until(() => People("Citizen_Civilian").Length > 1, 30, "Nobody moved in");
			Assert.IsTrue(People("Citizen_Civilian").All(person => WealthLevel(person) == 0), "Nobody has a job");
			yield return Build(Shop, Middle(Here) + 3);
			yield return Staffed(Made);
			var worker = WorkerAt(Made);
			foreach (var person in People("Citizen_Civilian"))
				Assert.AreEqual(person == worker ? 1 : 0, WealthLevel(person));
			UnityEngine.Object.Destroy(Made.gameObject);
			yield return null;
			Assert.AreEqual(0, WealthLevel(worker), "The shop is gone");
		}

		static int WealthLevel(Component person) => Get<int>(Get<object>(person, "Wealth"), "Level");

		[UnityTest]
		public IEnumerator SomeoneTakesOverAfterADay()
		{
			yield return PlaceHome(Middle(Here) - 1);
			yield return Build(Shop, Middle(Here) + 2);
			var shop = Made;
			yield return Staffed(shop);
			var first = WorkerAt(shop);
			yield return Until(() => WorkerAt(shop) != first, 300, "Nobody took over");
			Assert.IsTrue(Trading(shop));
			Assert.IsNull(JobOf(first));
		}

		[UnityTest]
		public IEnumerator WithoutARelief_TheWorkerStaysAndGetsUnhappier()
		{
			yield return Build("Building_Normal_Store_Hardware", Middle(Here) + 2);
			var shop = Made;
			yield return Staffed(shop);
			var worker = WorkerAt(shop);
			Assert.AreEqual(0, Overwork(worker));
			yield return Until(() => Overwork(worker) == 10, 200);
			yield return Until(() => Overwork(worker) == 20, 200);
			Assert.AreSame(worker, WorkerAt(shop));
		}

		[UnityTest]
		public IEnumerator NobodyIsHiredAcrossTheSea()
		{
			yield return Build(Shop, Middle(There));
			yield return new WaitForSeconds(20);
			Assert.IsNull(WorkerAt(Made));
			Assert.IsFalse(Trading(Made));
		}

		[UnityTest]
		public IEnumerator WhoeverCantReachTheirWorkAnyMore_LosesTheJob()
		{
			yield return Build(Shop, Middle(Here) + 2);
			var shop = Made;
			yield return Until(() => PostOf(shop) != null && WorkerAt(shop) != null, 10);
			var person = WorkerAt(shop);
			Put(person, Middle(There));
			yield return Until(() => JobOf(person) is not { } job || Get<Component>(job, "Place") != shop, 60, "Still employed there");
		}

		[UnityTest]
		public IEnumerator WorkOnAHigherLevelComesFirst()
		{
			NeedNoStaff();
			yield return Build(Shop, Middle(Here) + 1);
			var shop = Made;
			yield return Build("Office", Middle(Here) - 1.5f);
			Call(Made, "Grow");
			Call(Made, "Grow");
			NeedStaff();
			yield return Until(() => WorkerAt(Made) != null || WorkerAt(shop) != null, 10);
			Assert.IsNotNull(WorkerAt(Made));
			Assert.IsNull(WorkerAt(shop));
		}

		[UnityTest]
		public IEnumerator AFreeCitizenGoesToAnEmergencyStation_BeforeWorkOnAHigherLevel()
		{
			NeedNoStaff();
			yield return Build("Office", Middle(Here) + 2);
			var office = Made;
			Call(office, "Grow");
			Call(office, "Grow");
			yield return Build(FireStation, Middle(Here) - 2);
			var station = Made;
			NeedStaff();
			yield return Until(() => WorkerAt(station) != null || WorkerAt(office) != null, 30);
			Assert.IsNotNull(WorkerAt(station));
			Assert.IsNull(WorkerAt(office));
		}

		[UnityTest]
		public IEnumerator AnEmergencyStationTakesNobodyFromAnotherJob()
		{
			yield return Build(Shop, Middle(Here) + 2);
			var shop = Made;
			yield return Staffed(shop);
			var worker = WorkerAt(shop);
			yield return Build(FireStation, Middle(Here) - 2);
			var station = Made;
			Call(station, "EnlargeCore");
			yield return Until(() => Overwork(worker) == 20, 500);
			Assert.AreSame(worker, WorkerAt(shop));
			Assert.IsNull(WorkerAt(station));
		}

		[UnityTest]
		public IEnumerator SomebodyRestingBetweenShifts_DoesNotGoToAnEmergencyStation_UntilTheirShopIsGone()
		{
			NeedNoStaff();
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30, "Nobody moved in");
			var person = People("Citizen_Civilian")[0];
			yield return Build(FireStation, Middle(Here) - 2);
			var station = Made;
			yield return Build(Shop, Middle(There));
			var shop = Made;
			Set(person, "<LastWorkplace>k__BackingField", shop);
			NeedStaff();
			yield return new WaitForSeconds(20);
			Assert.IsNull(WorkerAt(station));
			UnityEngine.Object.Destroy(shop.gameObject);
			yield return Until(() => WorkerAt(station) == person, 20, "Nobody came once the shop was gone");
		}

		[UnityTest]
		public IEnumerator TheFirefighterHasTheWorkersFace_AndHandsOverAfterTheCall()
		{
			yield return Build(FireStation, Middle(Here) - 2);
			var station = Made;
			yield return Build(Shop, Middle(Here) + 1);
			var shop = Made;
			Call(shop, "StartFire");
			yield return new WaitForSeconds(2);
			Assert.IsEmpty(People("Citizen_PublicServant_FireFighter"), "An empty station sent someone");
			yield return Until(() => People("Citizen_PublicServant_FireFighter").Length == 1, 90, "Nobody answered");
			var worker = WorkerAt(station);
			var crew = People("Citizen_PublicServant_FireFighter")[0];
			foreach (string part in new[] { "Bodypart/BodyType", "Bodypart/Eyes", "Uniform" })
				Assert.AreSame(Look(worker, part), Look(crew, part), part);
			Assert.IsFalse(Get<IList>(station, "PeopleInside").Contains(worker.gameObject));
			yield return Until(() => Get<IList>(station, "PeopleInside").Contains(worker.gameObject), 120, "The worker never came back");
		}

		[UnityTest]
		public IEnumerator AShopWithoutAFactoryInRange_StaysClosed()
		{
			yield return Build(Shop, Middle(Here) + 2);
			var shop = Made;
			yield return Staffed(shop);
			Assert.IsTrue(Trading(shop));
			StaffingOffDuringTests.SwitchGoods(true);
			Assert.IsFalse(Trading(shop));
			yield return Build("Factory", Middle(There));
			yield return new WaitForSeconds(1);
			Assert.IsFalse(Trading(shop));
		}

		[UnityTest]
		public IEnumerator AWorkerWhoComesBackInDuringACall_IsInsideOnlyOnce()
		{
			yield return Build(FireStation, Middle(Here) - 2);
			var station = Made;
			yield return Staffed(station);
			var worker = WorkerAt(station);
			yield return Build(Shop, Middle(Here) + 1);
			Call(Made, "StartFire");
			yield return Until(() => People("Citizen_PublicServant_FireFighter").Length == 1, 10, "Nobody answered");
			var visit = ActionOf(worker);
			Call(visit, "StopAction");
			Set(worker, "CurrentAction", visit);
			yield return Until(() => Get<IList>(station, "InactiveFireFighters").Count == 1, 120, "The crew stayed out");
			yield return new WaitForSeconds(3);
			Assert.AreEqual(1, Get<IList>(station, "PeopleInside").Cast<GameObject>().Count(one => one == worker.gameObject));
		}

		[UnityTest]
		public IEnumerator TheSignComesDown_WhenAShopIsAbandoned()
		{
			yield return Build(Shop, Middle(There));
			yield return new WaitForSeconds(1.5f);
			Assert.IsTrue(SignHangs(Made));
			Assert.IsTrue((bool)Call(Made, "TryAbandon"));
			yield return new WaitForSeconds(1.5f);
			Assert.IsFalse(SignHangs(Made));
		}

		[UnityTest]
		public IEnumerator AWorkerWhoseShopIsGone_IsFreeAgain()
		{
			yield return Build(Shop, Middle(Here) + 2);
			var shop = Made;
			yield return Staffed(shop);
			var worker = WorkerAt(shop);
			Call(shop, "Kill");
			yield return Until(() => JobOf(worker) == null && !Get<bool>(worker, "inBuilding"), 20);
			Assert.IsTrue(worker.transform.GetChild(0).gameObject.activeSelf);
		}

		static Sprite Look(Component person, string part) =>
			person.transform.Find("GraphicsParent/Graphics/Close/" + part).GetComponent<SpriteRenderer>().sprite;
	}
}
#endif
