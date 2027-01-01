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

		[UnityTest]
		public IEnumerator ThePlayerIsWarned_WhenNobodyWouldBeLeftForAPlant()
		{
			MovePlantsHere();
			yield return PlaceHome(town + .8f);
			Component shop = null;
			yield return ShopAt(town + 2, made => shop = made);
			yield return Until(() => People("Citizen_Civilian").Length == 2 && PostOf(PowerPlant) != null, 30);
			var people = People("Citizen_Civilian");
			Assert.IsNotNull(Risk("OfKeeping", people[0], PostOf(shop)));
			Assert.IsNull(Risk("OfKeeping", people[0], PostOf(PowerPlant)));
			Assert.AreEqual("Power", Risk("OfClosing", PostOf(PowerPlant)).ToString());
			Assert.IsNull(Risk("OfClosing", PostOf(shop)));
			yield return Until(() => PostOf(WaterPlant) != null, 5);
			Keep(people[0], WaterPlant);
			Keep(people[1], shop);
			Assert.AreEqual("Water", Risk("OfKeeping", people[0], PostOf(shop)).ToString(), "Power was at risk already");
			Assert.AreEqual("Water", Risk("OfClosing", PostOf(WaterPlant)).ToString());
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
