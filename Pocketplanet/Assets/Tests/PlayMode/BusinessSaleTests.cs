#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class BusinessSaleTests : TownTest
	{
		const string Buyer = "Tronald Dump";

		static object Profile => Call(GameType("GuestProfile"), "Of", Buyer);

		static void Grow(Component building) => GameType("Buildings.IGrows").GetMethod("Grow").Invoke(building, null);
		static int LevelOf(Component building) => Get<int>(Get<object>(building, "Growth"), "Level");
		static bool IsAbandoned(Component building) => Get<bool>(building, "IsAbandoned");
		static Sprite FrontOf(Component building) => Get<SpriteRenderer>(building, "Facade").sprite;
		static bool Sell(Component building) => (bool)Call(Get<object>(building, "Sale"), "TrySell");

		static IEnumerator Ruin(Component building)
		{
			Assert.IsTrue(Sell(building));
			Assert.IsFalse(Sell(building), "It is sold already");
			Set(Get<object>(building, "Sale"), "untilDecline", .01f);
			yield return new WaitForSeconds(.3f);
		}

		[UnityTest]
		public IEnumerator ABusinessLosesOneLevelAtATime_AndIsAbandonedAfterTheLast(
			[Values("Office", "Factory", "CleanFactory", "Casino", "ThemePark", "Zoo")] string kind)
		{
			yield return Build(kind, Middle(There));
			var place = Made;
			var fronts = new[] { FrontOf(place), null, null };
			float[] health = { Get<float>(place, "MaxHealth"), 0f, 0f };
			for (int level = 2; level <= 3; level++)
			{
				Grow(place);
				fronts[level - 1] = FrontOf(place);
				health[level - 1] = Get<float>(place, "MaxHealth");
			}
			for (int level = 2; level >= 1; level--)
			{
				yield return Ruin(place);
				Assert.AreEqual(level, LevelOf(place));
				Assert.AreSame(fronts[level - 1], FrontOf(place));
				Assert.AreEqual(health[level - 1], Get<float>(place, "MaxHealth"), .01f);
				Assert.IsFalse(IsAbandoned(place));
			}
			yield return Ruin(place);
			Assert.IsTrue(IsAbandoned(place));
			Assert.IsFalse(Get<bool>(place, "IsOperational"));
			yield return new WaitForSeconds(1f);
		}

		[UnityTest]
		public IEnumerator ABusinessWithoutLevelsIsAbandonedAtOnce(
			[Values("GardenPyramid", "StarObservatory", "Building_Special_ItalianRestaurant")] string kind)
		{
			yield return Build(kind, Middle(There));
			yield return Ruin(Made);
			Assert.IsTrue(IsAbandoned(Made));
			yield return new WaitForSeconds(1f);
		}

		[UnityTest]
		public IEnumerator NobodyCanBuyHomesPublicBuildingsOrTheCircus(
			[Values("Circus", Hospital, "Building_Small_Bank", "SolarFarm", "Harbor")] string kind)
		{
			Assert.IsNull(Get<object>(Home, "Sale"));
			Assert.IsNull(Get<object>(Prefab(kind).GetComponent(GameType("Buildings.Building")), "Sale"));
			yield return null;
		}

		[UnityTest]
		public IEnumerator AParkLosesWhatStoodOnItsLostSlots()
		{
			yield return Build("Zoo", Middle(There));
			var plan = Get<object>(Made, "Plan");
			Grow(Made);
			Grow(Made);
			var lions = Enum.Parse(GameType("Buildings.Exhibit"), "Lions");
			Call(plan, "Install", 5, lions);
			yield return Ruin(Made);
			Assert.AreEqual(4, Get<int>(plan, "Count"));
			Assert.IsFalse((bool)Call(plan, "Contains", lions));
			Assert.IsTrue((bool)Call(plan, "CanInstall", 3, lions));
		}

		[UnityTest]
		public IEnumerator AHotelLosesItsTopRooms_AndTheGuestWhoLivedThereLeaves()
		{
			yield return Build("Resort", Middle(There));
			var hotel = Made;
			var first = FrontOf(hotel);
			float health = Get<float>(hotel, "MaxHealth");
			Assert.AreEqual(2, Rooms(hotel).Count);
			Call(hotel, "Rise");
			Call(hotel, "Rise");
			Assert.AreEqual(6, Rooms(hotel).Count);
			var suites = Get<object>(hotel, "Suites");
			Call(suites, "Convert", Rooms(hotel)[4], Game, 1f);
			var guest = (Component)Call(GameType("Citizens.Citizen_Guest"), "Create", Buyer, Profile, Get<IList>(suites, "All")[0]);
			yield return null;
			yield return Ruin(hotel);
			Assert.AreEqual(4, Rooms(hotel).Count);
			Assert.AreEqual(0, Get<IList>(suites, "All").Count);
			Assert.IsTrue(guest == null || !Get<bool>(guest, "IsStaying"));
			yield return Ruin(hotel);
			Assert.AreEqual(2, Rooms(hotel).Count);
			Assert.AreSame(first, FrontOf(hotel));
			Assert.AreEqual(health, Get<float>(hotel, "MaxHealth"), .01f);
			yield return Ruin(hotel);
			Assert.IsTrue(IsAbandoned(hotel));
			yield return new WaitForSeconds(1f);
		}

		static IList Rooms(Component hotel) => (IList)Get<object>(hotel, "InteriorRooms");

		[UnityTest]
		public IEnumerator TheBuyerAnnouncesEachKindByItsName()
		{
			yield return Build("TimeMachine", Middle(Here) + 2f);
			var buyer = (Component)Call(GameType("Citizens.Citizen_Guest"), "Create", Buyer, Profile, Made);
			foreach (var (kind, title) in new[] { ("Office", "Office bought"), ("Casino", "Casino bought"), (Shop, "Shop bought: Doughnuts") })
			{
				yield return Build(kind, Middle(There));
				Call(buyer, "Buy", Made);
				yield return null;
				Assert.AreEqual(1, UnityEngine.Object.FindObjectsByType<UnityEngine.UI.Text>().Count(text => text.text == title), title);
				UnityEngine.Object.Destroy(Made.gameObject);
				yield return null;
			}
		}
	}
}
#endif
