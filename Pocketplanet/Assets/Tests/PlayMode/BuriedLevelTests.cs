#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class BuriedLevelTests : TownTest
	{
		int Capacity => Get<int>(Get<object>(Game, "Treasury"), "Capacity");

		Component Dig(string kind, float shift = 0) => (Component)Call(Get<object>(GameType("PlanetDistricts"), "Current"), "Dig",
			Prefab(kind).GetComponent(GameType("BuriedBuilding")), Middle(Here) + shift);

		static int Level(Component room) => Get<int>(room, "Level");

		static void Finish(Component room)
		{
			Assert.IsTrue((bool)Call(room, "Grow"));
			Call(Get<object>(room, "Growth"), "Advance", 1000f);
			Call(room, "WorkOnGrowth");
		}

		[UnityTest]
		public IEnumerator AVault_HoldsMoreWithEveryLevel_AndStaysOpenDuringTheWork()
		{
			int before = Capacity;
			var vault = Dig("Vault");
			Call(vault, "Grow");
			yield return null;
			Assert.AreEqual(before + 50, Capacity);
			Assert.IsFalse((bool)Call(vault, "Grow"), "One level at a time");
			Call(Get<object>(vault, "Growth"), "Advance", 1000f);
			yield return null;
			Assert.AreEqual(before + 100, Capacity);
			Finish(vault);
			Assert.AreEqual(before + 150, Capacity);
			Assert.IsFalse((bool)Call(vault, "Grow"), "Three levels are all there are");
		}

		[UnityTest]
		public IEnumerator ALevel_BringsHealthAndDepth_AndACollapseTakesItAll()
		{
			var bunker = Dig("Bunker");
			float height = Get<Vector2>(bunker, "Size").y;
			Finish(bunker);
			Assert.AreEqual(8, Get<int>(bunker, "Capacity"));
			Assert.AreEqual(200f, Get<float>(bunker, "Health"));
			Assert.Greater(Get<Vector2>(bunker, "Size").y, height);
			Call(bunker, "Grow");
			Call(bunker, "TakeDamage", 1000f);
			yield return null;
			Assert.AreEqual(1, Level(bunker));
			Assert.AreEqual(100f, Get<float>(bunker, "MaxHealth"));
			Assert.IsNull(Get<object>(bunker, "Growth"));
			Assert.IsFalse((bool)Call(bunker, "Grow"));
		}

		[UnityTest]
		public IEnumerator AGenerator_GetsBiggerTanksAndReachesFurther()
		{
			var generator = Dig("Generator");
			var yard = District("Generators");
			float far = Get<float>(generator, "Arc") + 7f;
			Assert.IsFalse((bool)Call(yard, "Reaches", generator, far));
			Finish(generator);
			Assert.IsTrue((bool)Call(yard, "Reaches", generator, far));
			Assert.AreEqual(180f, Get<float>(generator, "Tank"));
			yield return null;
		}

		[UnityTest]
		public IEnumerator AnEntrance_LeadsFurtherWithItsSecondLevel()
		{
			yield return Build("BunkerEntrance", Middle(Here) - 2f);
			var entrance = Made;
			Dig("Bunker", 1.9f);
			yield return null;
			Assert.AreEqual(0, Reached(entrance));
			Call(Get<object>(entrance, "Growth"), "Raise");
			yield return null;
			Assert.AreEqual(1, Reached(entrance));
			Assert.AreEqual(5f, Get<float>(entrance, "AlarmRange"));
		}

		static int Reached(Component entrance) => ((ICollection)Call(District("Entrances"), "ReachedFrom", entrance)).Count;

		[UnityTest]
		public IEnumerator ASavedRoom_KeepsItsLevelAndGoesOnWithTheNext()
		{
			var generator = Dig("Generator");
			Finish(generator);
			Call(generator, "AddFuel", 1000f);
			Call(generator, "Grow");
			Call(Get<object>(generator, "Growth"), "Advance", 75f);
			var record = Make("Saving.SavedValues");
			Call(generator, "Save", record);
			Call(District("Generators"), "Remove", generator);
			yield return null;
			var copy = Dig("Generator");
			Call(copy, "Load", record);
			Assert.AreEqual(2, Level(copy));
			Assert.AreEqual(200f, Get<float>(copy, "Health"));
			Assert.AreEqual(180f, Get<float>(copy, "Fuel"), .5f);
			Assert.AreEqual(.5f, Get<float>(Get<object>(copy, "Growth"), "Progress"), .02f);
		}
	}
}
#endif
