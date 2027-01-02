#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	/// <summary>What the player decides about work wins over the labour market.</summary>
	public class WorkerChoiceTests : TownTest
	{
		float town;

		[SetUp]
		public void BeginWithStaff()
		{
			town = Middle(Here);
			StaffingOffDuringTests.Switch(true);
		}

		[TearDown]
		public void NeedNoStaff() => StaffingOffDuringTests.Switch(false);

		static object PostOf(Component place) => Get<object>(place, "Staff") is { } staff
			? Get<IEnumerable>(staff, "Posts").Cast<object>().FirstOrDefault() : null;
		static Component WorkerAt(Component place) => PostOf(place) is { } post && Get<object>(post, "Worker") is { } job ? Get<Component>(job, "Person") : null;
		static bool IsStaffed(Component place) => PostOf(place) is { } post && Get<bool>(post, "IsStaffed");
		static object PostKept(Component person) => Get<object>(person, "KeptAt");
		static void Keep(Component person, Component place) => Assert.IsTrue((bool)Call(PostOf(place), "TryKeep", person));
		static void SetRule(Component place, string rule) => Call(PostOf(place), "SetRule", Enum.Parse(GameType("Citizens.Jobs.SlotRule"), rule));
		static object Risk(string of, params object[] choice) => Call(GameType("Citizens.Jobs.SupplyRisk"), of, choice);
		static Component PowerPlant => Plant("PowerPlant");
		static Component WaterPlant => Plant("WaterPlant");
		static Component Plant(string name) => GameObject.Find(name).GetComponent(GameType("Buildings.UtilityPlant"));

		// The city has them on a continent that nobody from this town can walk to.
		void MovePlantsHere()
		{
			PowerPlant.transform.position = Frame.ToWorld(new PlanetCoord(town - 3, 0));
			WaterPlant.transform.position = Frame.ToWorld(new PlanetCoord(town - 5, 0));
		}

		IEnumerator ShopAt(float arc, Action<Component> made)
		{
			yield return Build(Shop, arc);
			var shop = Made;
			yield return Until(() => PostOf(shop) != null, 5, "The shop has no post");
			made(shop);
		}

		[UnityTest]
		public IEnumerator SomebodyKeptReplacesWhoeverIsThere_AndComesBackAfterFainting()
		{
			MovePlantsOutOfReach();
			yield return PlaceHome(town - 1);
			Component shop = null;
			yield return ShopAt(town + 2, made => shop = made);
			yield return Until(() => IsStaffed(shop), 90);
			var chosen = People("Citizen_Civilian").First(person => person != WorkerAt(shop));
			Keep(chosen, shop);
			yield return Until(() => WorkerAt(shop) == chosen && IsStaffed(shop), 90, "The chosen worker did not take over");
			Call(Stats(chosen), "TakeDamage", 10000f);
			yield return Until(() => WorkerAt(shop) != null && WorkerAt(shop) != chosen, 200, "Nobody filled in");
			Assert.AreSame(PostOf(shop), PostKept(chosen));
			yield return Until(() => WorkerAt(shop) == chosen, 400, "The kept worker did not come back");
		}

		static object ShiftOf(string name) => Enum.Parse(GameType("Citizens.Jobs.Shift"), name);
		static bool Assign(Component person, Component place, string shift) => (bool)Call(PostOf(place), "TryAssign", person, ShiftOf(shift));

		[UnityTest]
		public IEnumerator WhoeverIsReplacedNow_IsFreeForAnyOtherJob()
		{
			MovePlantsOutOfReach();
			yield return PlaceHome(town - 1);
			Component shop = null;
			yield return ShopAt(town + 2, made => shop = made);
			yield return Until(() => IsStaffed(shop), 90);
			var replaced = WorkerAt(shop);
			Keep(replaced, shop);
			var chosen = People("Citizen_Civilian").First(person => person != replaced);
			Assert.IsFalse(Assign(replaced, shop, "Now"), "They are there already");
			Assert.IsTrue(Assign(chosen, shop, "Now"));
			Assert.IsNull(PostKept(replaced));
			Assert.IsNull(Get<object>(replaced, "Job"));
			yield return Until(() => WorkerAt(shop) == chosen, 5, "The chosen worker did not get the slot");
		}

		[UnityTest]
		public IEnumerator SomebodyPutInTheNextShift_WaitsUntilItBegins()
		{
			MovePlantsOutOfReach();
			yield return PlaceHome(town - 1);
			Component shop = null;
			yield return ShopAt(town + 2, made => shop = made);
			yield return Until(() => IsStaffed(shop), 90);
			var first = WorkerAt(shop);
			var chosen = People("Citizen_Civilian").First(person => person != first);
			Assert.IsTrue(Assign(chosen, shop, "Next"));
			yield return new WaitForSeconds(5);
			Assert.AreSame(first, WorkerAt(shop));
			Assert.IsNull(Get<object>(PostOf(shop), "Relief"), "The shift is not over yet");
			yield return Until(() => WorkerAt(shop) == chosen, 300, "The chosen worker never took over");
		}

		[UnityTest]
		public IEnumerator SomebodyPutInTheNextShift_GoesOnWithTheirOwnWork_UntilMovedToNow()
		{
			MovePlantsOutOfReach();
			yield return PlaceHome(town - 1);
			Component shop = null, other = null;
			yield return ShopAt(town + 2, made => shop = made);
			yield return ShopAt(town - 2, made => other = made);
			yield return Until(() => IsStaffed(shop) && IsStaffed(other), 90);
			var chosen = WorkerAt(other);
			Assert.IsTrue(Assign(chosen, shop, "Next"));
			yield return new WaitForSeconds(2);
			Assert.AreSame(chosen, WorkerAt(other));
			Assert.IsFalse(Get<bool>(PostOf(other), "IsWorkerLeaving"));
			Assert.IsTrue(Assign(chosen, shop, "Now"));
			yield return Until(() => WorkerAt(shop) == chosen, 5, "Now did not count after Next");
		}

		[UnityTest]
		public IEnumerator WhoeverIsNextStaysNext_WhenSomebodyElseIsPutInNow()
		{
			MovePlantsOutOfReach();
			yield return PlaceHome(town - 1);
			yield return PlaceHome(town - 3);
			Component shop = null;
			yield return ShopAt(town + 2, made => shop = made);
			yield return Until(() => IsStaffed(shop), 90);
			var others = People("Citizen_Civilian").Where(person => person != WorkerAt(shop)).Take(2).ToArray();
			Assert.IsTrue(Assign(others[0], shop, "Next"));
			Assert.IsTrue(Assign(others[1], shop, "Now"));
			yield return Until(() => WorkerAt(shop) == others[1], 5, "Now did not count");
			Assert.IsTrue((bool)Call(PostOf(shop), "MustWait", others[0]));
		}

		[UnityTest]
		public IEnumerator AClosedSlotStaysEmpty_UntilItOpensAgain()
		{
			MovePlantsOutOfReach();
			Component shop = null;
			yield return ShopAt(town + 2, made => shop = made);
			yield return Until(() => WorkerAt(shop) != null, 90);
			Keep(WorkerAt(shop), shop);
			SetRule(shop, "Closed");
			Assert.IsNull(WorkerAt(shop));
			Assert.IsTrue(People("Citizen_Civilian").All(person => PostKept(person) == null));
			yield return new WaitForSeconds(20);
			Assert.IsNull(WorkerAt(shop));
			SetRule(shop, "Automatic");
			yield return Until(() => WorkerAt(shop) != null, 90);
		}

		[UnityTest]
		public IEnumerator AFirstSlotTakesAWorkerFromAnOrdinaryJob_ButNotSomebodyKept()
		{
			MovePlantsOutOfReach();
			Component old = null, first = null;
			yield return ShopAt(town + 2, made => old = made);
			yield return Until(() => IsStaffed(old), 90);
			var worker = WorkerAt(old);
			Keep(worker, old);
			yield return ShopAt(town - 2, made => first = made);
			SetRule(first, "First");
			yield return new WaitForSeconds(5);
			Assert.AreSame(worker, WorkerAt(old));
			Call(PostOf(old), "Release", worker);
			yield return Until(() => WorkerAt(first) == worker, 20, "The first slot stayed empty");
		}

		static void SetEveryRule(Component place, string rule)
		{
			foreach (var post in Get<IEnumerable>(Get<object>(place, "Staff"), "Posts"))
				Call(post, "SetRule", Enum.Parse(GameType("Citizens.Jobs.SlotRule"), rule));
		}

		[UnityTest]
		public IEnumerator AFirstSlotInAShop_ComesBeforeAnEmergencyStation()
		{
			MovePlantsOutOfReach();
			Component shop = null;
			yield return ShopAt(town + 2, made => shop = made);
			SetRule(shop, "Closed");
			yield return Build(FireStation, town - 2);
			var station = Made;
			yield return Until(() => PostOf(station) != null, 5, "The station has no post");
			SetEveryRule(station, "Closed");
			yield return new WaitForSeconds(2);
			SetRule(shop, "First");
			SetEveryRule(station, "Automatic");
			foreach (var person in People("Citizen_Civilian"))
				Set(person, "<LastWorkplace>k__BackingField", null);
			yield return Until(() => WorkerAt(shop) != null || WorkerAt(station) != null, 90);
			Assert.IsNotNull(WorkerAt(shop));
			Assert.IsNull(WorkerAt(station));
		}

		[UnityTest]
		public IEnumerator ThePlayerIsWarned_WhenNobodyWouldBeLeftForAPlant()
		{
			MovePlantsHere();
			yield return PlaceHome(town + .8f);
			Component shop = null;
			yield return ShopAt(town + 2, made => shop = made);
			yield return Until(() => People("Citizen_Civilian").Length == 2 && PostOf(PowerPlant) != null, 30);
			var people = People("Citizen_Civilian");
			Assert.IsNotNull(Risk("OfKeeping", people[0], PostOf(shop), null));
			Assert.IsNull(Risk("OfKeeping", people[0], PostOf(PowerPlant), null));
			Assert.AreEqual("Power", Risk("OfClosing", PostOf(PowerPlant)).ToString());
			Assert.IsNull(Risk("OfClosing", PostOf(shop)));
			yield return Until(() => PostOf(WaterPlant) != null, 5);
			Keep(people[0], WaterPlant);
			Keep(people[1], shop);
			Assert.AreEqual("Water", Risk("OfKeeping", people[0], PostOf(shop), null).ToString(), "Power was at risk already");
			Assert.AreEqual("Water", Risk("OfClosing", PostOf(WaterPlant)).ToString());
		}

		static Component PersonIn(Component shop, string shift) => Get<Component>(Activator.CreateInstance(GameType("Citizens.Jobs.SlotPlace"),
			PostOf(shop), Enum.Parse(GameType("Citizens.Jobs.Shift"), shift)), "Person");

		[UnityTest]
		public IEnumerator ALastSlotIsFilledAfterTheOthers_AndGivesItsWorkerToThem()
		{
			MovePlantsOutOfReach();
			Component last = null, usual = null;
			yield return ShopAt(town + 2, made => last = made);
			SetRule(last, "Last");
			yield return Until(() => IsStaffed(last), 90);
			var worker = WorkerAt(last);
			yield return ShopAt(town - 2, made => usual = made);
			yield return Until(() => WorkerAt(usual) == worker, 20, "The last slot held on to its worker");
			yield return new WaitForSeconds(5);
			Assert.AreSame(worker, WorkerAt(usual));
			Assert.IsNull(WorkerAt(last));
		}

		[UnityTest]
		public IEnumerator ASlotShowsWhoWorksNow_AndWhoIsKeptForTheNextShift()
		{
			MovePlantsOutOfReach();
			yield return PlaceHome(town - 1);
			Component shop = null;
			yield return ShopAt(town + 2, made => shop = made);
			yield return Until(() => WorkerAt(shop) != null && People("Citizen_Civilian").Length > 1, 90);
			var worker = WorkerAt(shop);
			Keep(worker, shop);
			var other = People("Citizen_Civilian").First(person => person != worker);
			Assert.AreSame(worker, PersonIn(shop, "Now"));
			Assert.IsNull(PersonIn(shop, "Next"));
			Keep(other, shop);
			Assert.AreSame(other, PersonIn(shop, "Next"));
		}

		[UnityTest]
		public IEnumerator ADestroyedWorkplaceForgetsWhomItKept()
		{
			MovePlantsOutOfReach();
			Component shop = null;
			yield return ShopAt(town + 2, made => shop = made);
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30);
			var person = People("Citizen_Civilian")[0];
			Keep(person, shop);
			UnityEngine.Object.Destroy(shop.gameObject);
			yield return Until(() => PostKept(person) == null, 10);
		}
	}
}
#endif
