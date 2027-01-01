#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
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

		static PropertyInfo Required => GameType("Buildings.GoodsSupply")
			.GetProperty("Required", BindingFlags.Static | BindingFlags.NonPublic);

		static bool Supplies(Component shop) => (bool)Call(GameType("Buildings.GoodsSupply"), "Covers", shop);

		[TearDown]
		public void StopRequiringGoods() => Required.SetValue(null, false);

		[UnityTest]
		public IEnumerator Factory_SuppliesOnlyShopsThatSellItsGoods()
		{
			Required.SetValue(null, true);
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
