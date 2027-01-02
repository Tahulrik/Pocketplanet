#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class FactoryTests : TownTest
	{
		static int Extra(Component shop) => Get<int>(shop, "VisitorHappiness");
		static int Smoke(Component home) => (int)Call(GameType("Buildings.NeighbourNuisance"), "At", home);

		void Upgrade(Component factory, int room)
		{
			Call(Game, "AddGamePoints", 5);
			var place = Get<IEnumerable>(factory, "InteriorRooms").Cast<object>().ElementAt(room);
			Assert.IsTrue((bool)Call(place, "TryUpgrade", Game));
			Call(place, "FinishWork");
		}

		[UnityTest]
		public IEnumerator TheVan_StocksShopsOnItsOwnLandOnly()
		{
			yield return Build("Factory", Middle(Here) + 2);
			yield return Build(Shop, Middle(Here) - 2);
			var near = Made;
			yield return Build(Shop, Middle(There));
			var overseas = Made;
			Assert.AreEqual(0, Extra(near));
			yield return Until(() => Extra(near) == 1, 30, "The van never came");
			Assert.AreEqual(0, Extra(overseas));
		}

		[UnityTest]
		public IEnumerator WithoutTheFactory_TheStockRunsOut()
		{
			yield return Build("Factory", Middle(Here) + 2);
			var factory = Made;
			Upgrade(factory, 0);
			yield return Build(Shop, Middle(Here) - 2);
			var shop = Made;
			yield return Until(() => Extra(shop) == 2, 30, "The van never came");
			UnityEngine.Object.Destroy(factory.gameObject);
			yield return Until(() => Extra(shop) == 0, 95);
		}

		static bool Supplies(Component shop) => (bool)Call(GameType("Buildings.GoodsSupply"), "Covers", shop);

		[TearDown]
		public void NeedNothing()
		{
			StaffingOffDuringTests.Switch(false);
			StaffingOffDuringTests.SwitchGoods(false);
		}

		[UnityTest]
		public IEnumerator Factory_SuppliesOnlyShopsThatSellItsGoods()
		{
			StaffingOffDuringTests.SwitchGoods(true);
			yield return Build(Shop, Middle(Here) - 2);
			var doughnuts = Made;
			Assert.IsFalse(Supplies(doughnuts));
			yield return Build("Factory", Middle(Here) + 2);
			var factory = Made;
			Assert.IsTrue(Supplies(doughnuts));
			Call(factory, "Make", Enum.Parse(GameType("Buildings.Goods"), "Electronics"));
			Assert.IsFalse(Supplies(doughnuts));
			Assert.IsEmpty((IEnumerable)Call(factory, "FindCustomers"));
		}

		[UnityTest]
		public IEnumerator AGeneralStore_TakesWhateverAFactoryNearbyMakes_AndTheBankNeedsNone()
		{
			StaffingOffDuringTests.SwitchGoods(true);
			yield return Build(Shop, Middle(Here) - 2);
			var store = Made;
			BecomeShop(store, "General store");
			yield return Build("Building_Small_Bank", Middle(Here) - 4);
			Assert.IsTrue(Supplies(Made));
			yield return Build("Factory", Middle(There));
			Assert.IsFalse(Supplies(store), "That one is overseas");
			yield return Build("Factory", Middle(Here) + 2);
			Assert.IsTrue(Supplies(store));
			Call(Made, "Make", Enum.Parse(GameType("Buildings.Goods"), "Cars"));
			Assert.IsTrue(Supplies(store));
			CollectionAssert.Contains((IEnumerable)Call(Made, "FindCustomers"), store);
		}

		[UnityTest]
		public IEnumerator AFactory_StandsStillWithoutItsWorker()
		{
			MovePlantsOutOfReach();
			StaffingOffDuringTests.SwitchGoods(true);
			StaffingOffDuringTests.Switch(true);
			yield return Build(Shop, Middle(Here) - 2);
			var shop = Made;
			yield return Build("Factory", Middle(Here) + 2);
			var factory = Made;
			Assert.AreEqual(1, Get<int>(factory, "Posts"));
			Assert.IsFalse(Get<bool>(factory, "Running"));
			Assert.IsFalse(Supplies(shop));
			Assert.AreEqual(0, Smoke(Home));
			yield return PlaceHome(Middle(Here) + 1);
			yield return Until(() => Get<bool>(factory, "Running"), 120, "Nobody came to work");
			Assert.IsTrue(Supplies(shop));
			// The factory only notices its worker in its next update.
			yield return new WaitForSeconds(1);
			UnityEngine.Object.Destroy(Home.gameObject);
			foreach (var person in People("Citizen_Civilian"))
				UnityEngine.Object.Destroy(person.gameObject);
			UnityEngine.Object.Destroy(Made.gameObject);
			yield return new WaitForSeconds(30);
			Assert.IsTrue(Get<bool>(factory, "Running"), "It goes on for a while");
			yield return Until(() => !Get<bool>(factory, "Running"), 90);
			Assert.IsFalse(Supplies(shop));
		}

		[UnityTest]
		public IEnumerator TheOnlyFreeCitizen_TakesTheFactory_AndStaysThereInsteadOfABetterShop()
		{
			MovePlantsOutOfReach();
			yield return Build("Shop_Wide", Middle(Here) - 2);
			var shop = Made;
			BecomeShop(shop, "Market");
			yield return Build("Factory", Middle(Here) + 2);
			var factory = Made;
			StaffingOffDuringTests.Switch(true);
			yield return Until(() => Get<object>(factory, "Staff") is { } staff && Get<bool>(staff, "AnyoneAtWork"), 120, "Nobody came to work");
			Assert.IsFalse(Get<bool>(Get<object>(shop, "Staff"), "AnyoneHired"));
			yield return new WaitForSeconds(200);
			Assert.IsTrue(Get<bool>(Get<object>(factory, "Staff"), "AnyoneHired"), "They left after their shift");
		}

		[UnityTest]
		public IEnumerator Smoke_BothersHomesNearby_UntilItIsFiltered()
		{
			yield return PlaceHome(Middle(There));
			var far = Made;
			yield return Build("Factory", Middle(Here) + 2);
			var factory = Made;
			Assert.AreEqual(10, Smoke(Home));
			Assert.AreEqual(0, Smoke(far));
			Upgrade(factory, 1);
			Assert.AreEqual(6, Smoke(Home));
			Upgrade(factory, 1);
			Assert.AreEqual(2, Smoke(Home));
			Call(factory, "StartFire");
			Assert.AreEqual(0, Smoke(Home));
		}
	}
}
#endif
