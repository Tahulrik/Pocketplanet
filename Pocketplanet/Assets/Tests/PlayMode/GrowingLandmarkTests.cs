using System.Collections;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public sealed class GrowingLandmarkTests : TownTest
	{
		const string Factory = "Factory";
		const string Station = "SubwayStation";
		const string Airport = "Airport";

		bool TryGrow() => (bool)Call(Get<object>(Made, "Growth"), "TryGrow", Game);
		void GivePoints(int points) => Set(Game, "gamePoints", points);

		[UnityTest]
		public IEnumerator ANewLandmark_IsSmallOnThePlotOfItsFullSize([Values(Factory, Station, Airport)] string prefab)
		{
			yield return Build(prefab, Middle(Here) + 1);
			StringAssert.EndsWith("Small", Picture(Made));
			float width = Get<Sprite>(Made, "fullFront").bounds.size.x;
			Assert.GreaterOrEqual(PlanetFootprint.For(Made.gameObject).Width, width);
			Assert.Less(Get<SpriteRenderer>(Made, "Facade").sprite.bounds.size.x, width * .55f);
		}

		[UnityTest]
		public IEnumerator TheUpgrade_CostsPointsAndGivesTheFullFront()
		{
			yield return Build(Factory, Middle(Here) + 1);
			float health = Get<float>(Made, "Health");
			GivePoints(24);
			Assert.IsFalse(TryGrow());
			GivePoints(25);
			Assert.IsTrue(TryGrow());
			Assert.IsTrue(Get<bool>(Made, "IsSmall"));
			FinishGrowth();
			Assert.AreEqual(Factory, Picture(Made));
			Assert.AreEqual(health + 100, Get<float>(Made, "Health"));
			GivePoints(34);
			Assert.IsFalse(TryGrow());
			GivePoints(35);
			Assert.IsTrue(TryGrow());
			FinishGrowth();
			Assert.AreEqual(Factory + "Large", Picture(Made));
			Assert.AreEqual(health + 200, Get<float>(Made, "Health"));
			Assert.IsFalse(Get<bool>(Get<object>(Made, "Growth"), "CanGrow"));
		}

		[UnityTest]
		public IEnumerator ABiggerFactory_HasMoreVansAndReachesMoreShops()
		{
			yield return Build(Factory, Middle(Here) + 1);
			yield return null;
			for (int level = 1; level <= 3; level++)
			{
				Assert.AreEqual(level, Object.FindObjectsByType(GameType("Buildings.DeliveryVan")).Length);
				Assert.AreEqual(3 + level, Get<int>(Made, "MostCustomers"));
				if (level < 3)
					Call(Made, "Grow");
			}
		}

		[UnityTest]
		public IEnumerator BothAirports_AddSeatsToTheirPlane()
		{
			yield return Build(Airport, Middle(Here) - 2);
			var airport = Made;
			yield return Build(Airport, Middle(There) - 1);
			object route = null;
			yield return Until(() => (route = Call(District("Transit"), "RouteOf", airport)) != null, 2);
			int seats = Get<TransitTrain>(route, "Vehicle").Seats.Count;
			Call(airport, "Grow");
			Call(Made, "Grow");
			yield return null;
			yield return null;
			Assert.AreEqual(seats + 4, Get<TransitTrain>(route, "Vehicle").Seats.Count);
		}

		[UnityTest]
		public IEnumerator ALandmarkSavedBeforeTheyStartedSmall_KeepsItsSize()
		{
			yield return Build(Station, Middle(Here) + 1);
			var record = Make("Saving.SavedValues");
			Call(record, "Set", "extraHealth", "0");
			Call(record, "Set", "health", "80");
			Call(Made, "Prepare", record);
			Assert.AreEqual(Station, Picture(Made));
			Assert.AreEqual(100f, (float)Call(record, "Number", "extraHealth", 0f));
			Assert.AreEqual(180f, (float)Call(record, "Number", "health", 0f));
		}

		[UnityTest]
		public IEnumerator ASavedLandmark_ComesBackAsBigAsItWas([Values(1, 2, 3)] int level)
		{
			yield return Build(Factory, Middle(Here) + 2);
			var saved = Made;
			for (int i = 1; i < level; i++)
				Call(saved, "Grow");
			var record = Make("Saving.SavedValues");
			Call(saved, "SaveUpgrades", record);
			yield return Build(Factory, Middle(Here) - 2);
			Call(Made, "Prepare", record);
			Assert.AreEqual(Factory + new[] { "Small", "", "Large" }[level - 1], Picture(saved));
			Assert.AreEqual(Picture(saved), Picture(Made));
			Assert.IsFalse((bool)Call(record, "Has", "extraHealth"));
		}

		[UnityTest]
		public IEnumerator ALandmarkSavedWithTwoLevels_StaysAtTheSecond()
		{
			yield return Build(Station, Middle(Here) + 1);
			var record = Make("Saving.SavedValues");
			Call(record, "Set", "grown", "1");
			Call(Made, "Prepare", record);
			Assert.AreEqual(2, Get<int>(Made, "Level"));
			Assert.IsFalse((bool)Call(record, "Has", "extraHealth"));
		}

		[UnityTest]
		public IEnumerator AnUpgradeUnderWay_GoesOnAfterLoading()
		{
			yield return Build(Factory, Middle(Here) + 1);
			var record = Make("Saving.SavedValues");
			Call(record, "Set", "small", "1");
			Call(record, "Set", "growth", "0.5");
			Call(Made, "Prepare", record);
			Call(Made, "ResumeWork", record);
			Assert.IsTrue(Get<bool>(Made, "IsSmall"));
			Assert.AreEqual(.5f, Get<float>(Get<object>(Made, "Work"), "Progress"), .01f);
			FinishGrowth();
			Assert.AreEqual(Factory, Picture(Made));
		}

		void FinishGrowth() => Call(Get<object>(Made, "Growth"), "End", true);

		static string Picture(Component landmark) => Get<SpriteRenderer>(landmark, "Facade").sprite.name;
	}
}
