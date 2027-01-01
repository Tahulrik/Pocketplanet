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

		[TearDown]
		public void NeedNoStaff() => StaffingOffDuringTests.Switch(false);

		static bool Trading(Component shop) => Get<bool>(shop, "Trading");
		static object JobOf(Component person) => Get<object>(person, "Job");
		static object PostOf(Component place) => Get<object>(place, "Staff") is { } staff
			? Get<IEnumerable>(staff, "Posts").Cast<object>().FirstOrDefault() : null;
		static Component WorkerAt(Component place) => PostOf(place) is { } post && Get<object>(post, "Worker") is { } job ? Get<Component>(job, "Person") : null;
		static bool SignHangs(Component place) => place.GetComponentsInChildren<Transform>(true)
			.Any(part => part.name == "Vacancy sign" && part.gameObject.activeSelf);
		static int Overwork(Component person) => Get<int>(JobOf(person), "Penalty");
		static float Money(Component person) => Get<float>(Stats(person), "MoneyAmount");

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
			float before = Money(WorkerAt(Made));
			yield return new WaitForSeconds(10);
			Assert.Greater(Money(WorkerAt(Made)), before);
		}

		[UnityTest]
		public IEnumerator AHomeGetsWealthier_OnlyWhileSomebodyWhoLivesThereHasAJob_HoweverFarAway()
		{
			yield return PlaceHome(Middle(Here) - 1);
			var homes = new[] { Home, Made };
			((Behaviour)Game.GetComponent(GameType("Buildings.WealthGrowth"))).enabled = false;
			Call(UnityEngine.Object.FindAnyObjectByType(GameType("BankEventHandler")), "SimulateDay", 1);
			yield return Until(() => homes.All(HasResident), 30, "Nobody moved in");
			Assert.AreEqual(0f, Growth(Home) + Growth(Made), "Nobody has a job");
			yield return Build(Shop, Middle(Here) + 3);
			yield return Staffed(Made);
			var worker = WorkerAt(Made);
			foreach (var home in homes)
				Assert.AreEqual(home == Get<Component>(worker, "HomeBuilding") ? 4f : 0f, Growth(home), .01f);
			((Behaviour)Game.GetComponent(GameType("Citizens.Jobs.LabourMarket"))).enabled = false;
			UnityEngine.Object.Destroy(Made.gameObject);
			yield return null;
			Assert.IsNotNull(JobOf(worker), "The job outlives the shop for a moment");
			Assert.AreEqual(0f, Growth(Home) + Growth(homes[1]), "The shop is gone");
		}

		static bool HasResident(Component home) => Get<IList>(home, "Inhabitants").Count > 0;

		float Growth(Component home)
		{
			var wealth = Get<object>(home, "Wealth");
			Call(wealth, "Set", -30f);
			Call(Game.GetComponent(GameType("Buildings.WealthGrowth")), "Advance", 12f);
			return Get<float>(wealth, "Value") + 30f;
		}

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
		public IEnumerator BetterPaidWorkComesFirst()
		{
			NeedNoStaff();
			yield return Build(Shop, Middle(Here) + 1);
			var shop = Made;
			yield return Build(FireStation, Middle(Here) - 1.5f);
			NeedStaff();
			yield return Until(() => WorkerAt(Made) != null || WorkerAt(shop) != null, 10);
			Assert.IsNotNull(WorkerAt(Made));
			Assert.IsNull(WorkerAt(shop));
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
		public IEnumerator OnceAFactoryMakesItsGoods_AShopOutOfRangeCloses_AndItsWorkerEarnsNothing()
		{
			yield return Build(Shop, Middle(Here) + 2);
			var shop = Made;
			yield return Staffed(shop);
			Assert.IsTrue(Trading(shop));
			yield return Build("Factory", Middle(There));
			yield return new WaitForSeconds(1);
			Assert.IsFalse(Trading(shop));
			var worker = WorkerAt(shop);
			float before = Money(worker);
			yield return new WaitForSeconds(10);
			Assert.AreEqual(before, Money(worker), .01f);
			Assert.AreEqual(0f, Growth(Get<Component>(worker, "HomeBuilding")));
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
