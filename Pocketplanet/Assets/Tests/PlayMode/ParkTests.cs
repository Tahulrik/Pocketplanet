#if UNITY_EDITOR
using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class ParkTests : TownTest
	{
		static object Choice(string name) => Enum.Parse(GameType("Buildings.Exhibit"), name);
		static string At(object plan, int index) => Call(plan, "get_Item", index).ToString();

		[UnityTest]
		public IEnumerator ZooGrowthOpensTwoSlotsAndSavesTheFeaturedHabitat()
		{
			yield return Build("Zoo", Middle(Here) - 3);
			var plan = Get<object>(Made, "Plan");
			var growth = Get<object>(Made, "Growth");
			Set(Game, "gamePoints", 100);
			bool Buy(int slot, string name) => (bool)Call(Made, "Buy", slot, Choice(name), Game);
			Assert.IsFalse(Buy(2, "Lions"));
			Assert.IsFalse(Buy(1, "FerrisWheel"));
			Assert.IsFalse(Buy(1, "Giraffes"));
			Assert.AreEqual(100, Get<int>(Game, "gamePoints"));
			Assert.IsTrue((bool)Call(growth, "TryGrow", Game));
			Assert.IsFalse(Buy(1, "Lions"));
			FinishWork(Made);
			yield return null;
			Assert.AreEqual(4, Get<int>(plan, "Count"));
			Assert.IsTrue(Buy(3, "Lions"));
			Assert.IsTrue(Buy(3, "Lions"));
			Assert.IsTrue(Buy(3, "Lions"));
			Assert.IsFalse(Buy(3, "Lions"));
			Call(Made, "Feature", 3, 0);
			var saved = Make("Saving.SavedValues");
			Call(plan, "Save", saved);
			var restored = Make("Buildings.ParkPlan", true);
			Call(restored, "Read", saved, 2);
			Assert.AreEqual("Lions", At(restored, 0));
			Assert.AreEqual(3, Call(restored, "Rank", 0));
			Assert.AreEqual("Giraffes", At(restored, 3));
			Assert.AreEqual(Get<int>(plan, "ExtraAppeal"), Get<int>(restored, "ExtraAppeal"));
		}

		[UnityTest]
		public IEnumerator ReplacingTheCoasterHidesItsRailsAndCars()
		{
			yield return Build("ThemePark", Middle(Here) - 3);
			var growth = Get<object>(Made, "Growth");
			Set(Game, "gamePoints", 100);
			Assert.IsTrue((bool)Call(growth, "TryGrow", Game));
			FinishWork(Made);
			yield return null;
			var facade = Get<SpriteRenderer>(Made, "Facade").transform;
			var track = facade.Find("Tracks").GetComponent<SpriteRenderer>();
			Assert.IsTrue(track.sprite);
			Assert.IsTrue(facade.Find("Coaster2").gameObject.activeSelf);
			Assert.IsTrue((bool)Call(Made, "Buy", 2, Choice("PirateShip"), Game));
			Assert.IsFalse(track.sprite);
			Assert.IsFalse(facade.Find("Coaster2").gameObject.activeSelf);
			Assert.IsTrue((bool)Call(GameType("CityInterior"), "Open", Made.gameObject));
			Assert.IsTrue(Get<bool>(GameType("HouseInterior"), "InPark"));
		}
	}
}
#endif
