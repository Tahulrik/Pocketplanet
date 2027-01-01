#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	/// <summary>Shops make the people near them happy, and only they shop there.</summary>
	public class ShopRangeTests : TownTest
	{
		const string SmallShop = "Shop_Small";
		const string WideShop = "Shop_Wide";

		static int Happiness(Component person) => Get<int>(Get<object>(person, "mood"), "Happiness");
		static int ShopBonus(Component person) => Get<int>(Places(person), "ShopBonus");
		static object Places(Component person) => Call(GameType("Citizens.DailyPlaces"), "Of", person);
		static Component ShopFor(Component person, string goods) =>
			(Component)Call(GameType("Citizens.ShoppingNeeds"), "Destination", person, Enum.Parse(GameType("Buildings.Goods"), goods));

		[TearDown]
		public void NeedNoStaff() => StaffingOffDuringTests.Switch(false);

		IEnumerator Resident(Action<Component> found)
		{
			Component person = null;
			yield return Until(() => (person = People("Citizen_Civilian").FirstOrDefault(one => Get<Component>(one, "HomeBuilding") == Home)) != null, 90);
			found(person);
		}

		[UnityTest]
		public IEnumerator EachKindInRange_AddsFive_UpToTwenty()
		{
			Component person = null;
			yield return Resident(found => person = found);
			int alone = Happiness(person);
			yield return Build(SmallShop, ArcOf(Home) + 1f);
			var first = Made;
			Assert.AreEqual(5, ShopBonus(person));
			yield return new WaitForSeconds(1.1f);
			Assert.AreEqual(alone + 5, Happiness(person), 3f, "A chat may have come between");
			UnityEngine.Object.Destroy(first.gameObject);
			yield return Build(SmallShop, ArcOf(Home) + 1f);
			first = Made;
			yield return new WaitForSeconds(1.1f);
			Assert.AreEqual(alone + 5, Happiness(person), 3f, "Neither losing it nor another of its kind changes anything");
			yield return Build(SmallShop, ArcOf(Home) - 1f);
			Assert.AreEqual(5, ShopBonus(person), "The same kind counts once");
			int expected = 5;
			foreach (string type in new[] { "Doughnuts", "Barber", "Electronics" })
			{
				yield return Build(SmallShop, ArcOf(Home) + 2f);
				BecomeShop(Made, type);
				Assert.AreEqual(expected += 5, ShopBonus(person), type);
			}
			yield return Build(SmallShop, ArcOf(Home) - 2f);
			BecomeShop(Made, "Tool shop");
			Assert.AreEqual(20, ShopBonus(person));
			Assert.IsTrue(first != null);
		}

		[UnityTest]
		public IEnumerator AWideShop_ReachesFurther_ThanASmallOne()
		{
			Component person = null;
			yield return Resident(found => person = found);
			Home.transform.position = Frame.ToWorld(new PocketPlanet.Planet.PlanetCoord(Middle(Here) - 3.5f, 0));
			yield return Build(SmallShop, ArcOf(Home) + 5f);
			SellFood(Made);
			Assert.AreEqual(0, ShopBonus(person));
			Assert.IsNull(ShopFor(person, "Food"), "It is out of range");
			yield return Build(WideShop, ArcOf(Home) + 5f);
			SellFood(Made);
			Assert.AreEqual(5, ShopBonus(person));
			Assert.AreSame(Made, ShopFor(person, "Food"));
		}

		[UnityTest]
		public IEnumerator TheLastWorkplace_CountsToo()
		{
			Component person = null;
			yield return Resident(found => person = found);
			yield return Build(SmallShop, Middle(There));
			var shop = Made;
			SellFood(shop);
			Assert.AreEqual(0, ShopBonus(person));
			person.GetType().GetProperty("LastWorkplace", Members).SetValue(person, shop);
			Assert.AreEqual(5, ShopBonus(person));
			Assert.IsTrue(Get<bool>(Places(person), "HaveFood"));
		}

		[UnityTest]
		public IEnumerator WithoutAWorker_ItGoesOnForAWhile_ButAFireEndsItAtOnce()
		{
			yield return Build(SmallShop, ArcOf(Home) + 1f);
			var shop = Made;
			yield return null;
			StaffingOffDuringTests.Switch(true);
			Set(shop, "attendedUntil", Time.time + 5f);
			Assert.IsTrue(Get<bool>(shop, "IsInService"));
			Set(shop, "attendedUntil", Time.time - 1f);
			Assert.IsFalse(Get<bool>(shop, "IsInService"));
			StaffingOffDuringTests.Switch(false);
			yield return null;
			Assert.IsTrue(Get<bool>(shop, "IsInService"));
			Call(shop, "StartFire");
			Assert.IsFalse(Get<bool>(shop, "IsInService"));
		}

		[UnityTest]
		public IEnumerator TheBank_IsNoShop()
		{
			yield return Build("Building_Small_Bank", ArcOf(Home) + 1f);
			Assert.AreEqual(0, Get<int>(Made, "Kinds"));
			Assert.IsFalse((bool)Call(Made, "Serves", ArcOf(Home)));
		}
	}
}
#endif
