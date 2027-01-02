#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	/// <summary>Shops sell from a limited stock, and the player picks what their rooms add.</summary>
	public class ShopStockTests : TownTest
	{
		const string WideShop = "Shop_Wide";

		static object StockOf(Component shop) => Get<object>(shop, "Stock");
		static int Count(Component shop) => Get<int>(StockOf(shop), "Count");
		static void Leave(Component shop, int items) => Set(StockOf(shop), "<Count>k__BackingField", items);
		static object Goods(string name) => Enum.Parse(GameType("Buildings.Goods"), name);
		static bool Sell(Component shop, string product) => (bool)Call(shop, "TrySell", Goods(product));
		static object[] Rooms(Component shop) => Get<IEnumerable>(shop, "InteriorRooms").Cast<object>().ToArray();

		[TearDown]
		public void NeedNoStaff() => StaffingOffDuringTests.Switch(false);

		void Pick(object room, string pick)
		{
			Call(Game, "AddGamePoints", 1);
			var chosen = Enum.Parse(GameType("Buildings.RoomPick"), pick);
			Assert.IsTrue((bool)room.GetType().GetMethod("TryUpgrade", new[] { GameType("GameHandler"), chosen.GetType() }).Invoke(room, new[] { Game, chosen }));
			Call(room, "FinishWork");
		}

		[UnityTest]
		public IEnumerator EveryCustomerTakesOneItem_AndAnEmptyShopServesNobody()
		{
			yield return Build(Shop, Middle(Here) + 1.5f);
			SellFood(Made);
			Leave(Made, 2);
			Assert.IsTrue(Sell(Made, "Food"));
			Assert.AreEqual(1, Count(Made));
			Assert.IsFalse(Sell(Made, "Cars"), "It has none");
			Assert.IsTrue(Sell(Made, "None"));
			Assert.IsFalse(Get<bool>(Made, "Trading"));
			Assert.IsFalse(Get<bool>(Made, "IsInService"));
			Assert.IsTrue(Get<bool>(Made, "DoesBusiness"));
			Assert.IsFalse(Sell(Made, "Food"));
			Assert.AreEqual(0, Count(Made));
		}

		[UnityTest]
		public IEnumerator StockComesInSlowly_UpToTheLimit_AndOnlyWithWorkersAndGoods()
		{
			yield return Build(Shop, Middle(Here) + 1.5f);
			SellFood(Made);
			float each = (float)GameType("Buildings.ShopStock").GetField("SecondsPerItem").GetRawConstantValue();
			Leave(Made, 0);
			Call(Made, "Restock", each * 3f + .1f);
			Assert.AreEqual(3, Count(Made));
			StaffingOffDuringTests.Switch(true);
			Call(Made, "Restock", each * 3f);
			Assert.AreEqual(3, Count(Made), "Nobody works there");
			StaffingOffDuringTests.Switch(false);
			var required = GameType("Buildings.GoodsSupply").GetProperty("Required", Members);
			required.SetValue(null, true);
			Call(Made, "Restock", each * 3f);
			required.SetValue(null, false);
			Assert.AreEqual(3, Count(Made), "It has no goods");
			Call(Made, "Restock", each * 50f);
			Assert.AreEqual(10, Count(Made));
		}

		[UnityTest]
		public IEnumerator PicksAddUp_AndStayWhenTheShopSellsSomethingElse()
		{
			yield return Build(WideShop, Middle(Here) + 1.5f);
			Assert.AreEqual(2, Rooms(Made).Length);
			BecomeShop(Made, "Market");
			Assert.AreEqual(4, Rooms(Made).Length);
			BecomeShop(Made, "General store");
			float health = Get<float>(Made, "MaxHealth");
			var rooms = Rooms(Made);
			Pick(rooms[0], "Stock");
			Pick(rooms[0], "Workers");
			Pick(rooms[1], "Happiness");
			Pick(rooms[1], "Happiness");
			Pick(rooms[3], "Workers");
			for (int i = 0; i < 2; i++)
			{
				Assert.AreEqual(15, Get<int>(Made, "StockLimit"));
				Assert.AreEqual(3, Get<int>(Made, "Posts"));
				Assert.AreEqual(2, Get<int>(Made, "VisitorHappiness"));
				Assert.AreEqual(health, Get<float>(Made, "MaxHealth"));
				BecomeShop(Made, "Barber");
			}
			Leave(Made, 0);
			Call(Made, "Restock", 15.1f);
			Assert.AreEqual(3, Count(Made), "Three workers bring three times as much");
		}

		[UnityTest]
		public IEnumerator TheBankHasNoStock_AndKeepsItsRoomBonus()
		{
			yield return Build("Building_Small_Bank", Middle(Here) + 1.5f);
			var hall = Rooms(Made)[0];
			Call(hall, "RaiseTo", 3);
			Assert.AreEqual(2, Get<int>(Made, "VisitorHappiness"));
			for (int i = 0; i < 12; i++)
				Assert.IsTrue(Sell(Made, "None"));
		}
	}
}
#endif
