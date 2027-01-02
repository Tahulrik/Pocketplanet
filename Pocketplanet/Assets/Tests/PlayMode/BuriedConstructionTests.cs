#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class BuriedConstructionTests : TownTest
	{
		int Capacity => Get<int>(Get<object>(Game, "Treasury"), "Capacity");

		Component Dig(string kind, float shift) => (Component)Call(Get<object>(GameType("PlanetDistricts"), "Current"), "Dig",
			Prefab(kind).GetComponent(GameType("BuriedBuilding")), Middle(Here) + shift);

		static void Begin(Component room, float progress) => Call(room, "BeginConstruction", progress);
		static bool Stands(Component room) => Get<bool>(room, "Standing");
		static void SetGodMode(bool on) => GameType("GodMode").GetProperty("Enabled", BindingFlags.Static | BindingFlags.NonPublic).SetValue(null, on);

		[TearDown]
		public void LeaveGodMode() => SetGodMode(false);

		[UnityTest]
		public IEnumerator GodMode_FinishesAnyWorkWithinTenSeconds()
		{
			var vault = Dig("Vault", 0);
			Begin(vault, 0);
			Assert.Greater(Get<float>(vault, "SecondsLeft"), 60f);
			SetGodMode(true);
			Assert.LessOrEqual(Get<float>(vault, "SecondsLeft"), 10f);
			float start = Time.time;
			yield return Until(() => Stands(vault), 20);
			Assert.LessOrEqual(Time.time - start, 11f);
		}

		[UnityTest]
		public IEnumerator GodMode_SkipsTradeRequirementsAndCostButKeepsTheBuildingWork()
		{
			yield return Build("Shop_Small", Middle(Here) + 1.5f);
			var type = Call(GameType("Buildings.ShopType"), "Named", "Supermarket");
			Assert.IsFalse((bool)Call(Made, "Offers", type));
			SetGodMode(true);
			Set(Game, "gamePoints", 0);
			Assert.IsTrue((bool)Call(Made, "TryUpgrade", type, Game));
			Assert.AreEqual(0, Get<int>(Game, "gamePoints"));
			Assert.That(Get<float>(Get<object>(Made, "Work"), "SecondsLeft"), Is.InRange(5f, 10f));
			Assert.IsFalse((bool)Call(Made, "TryUpgrade", type, Game));
			yield return Until(() => Get<object>(Made, "Work") == null, 11);
			Assert.AreEqual("Supermarket", Get<string>(Made, "DisplayName"));
		}

		static object At(float progress, float secondsSince) => System.Activator.CreateInstance(GameType("DigSchedule"), Members, null, new object[] { progress, secondsSince }, null);
		static float Share(object moment, string what, int layer) => (float)Call(moment, what, layer);

		[Test]
		public void EveryLayerHasItsBeams_BeforeTheNextIsDug()
		{
			for (float progress = 0; progress <= 1; progress += .01f)
			{
				var moment = At(progress, 0);
				for (int layer = 1; layer < 4; layer++)
					if (Share(moment, "Dug", layer) > 0)
						Assert.AreEqual(1f, Share(moment, "Beams", layer - 1), .001f);
				if (Get<float>(moment, "Tarps") > 0)
					Assert.AreEqual(1f, Share(moment, "Beams", 3), .001f);
			}
		}

		[Test]
		public void TheTarpsGoBeforeTheBeams()
		{
			Assert.AreEqual(1f, Get<float>(At(1, 0), "Tarps"));
			bool cleared = false;
			for (float seconds = 0; seconds < 5 && !cleared; seconds += .05f)
			{
				var moment = At(1, seconds);
				if (Get<float>(moment, "Tarps") > 0)
					Assert.AreEqual(1f, Share(moment, "Beams", 3), .001f);
				cleared = Get<bool>(moment, "IsCleared");
			}
			Assert.IsTrue(cleared);
		}

		[UnityTest]
		public IEnumerator AVault_StoresNothingUntilItIsFinished()
		{
			int before = Capacity;
			var vault = Dig("Vault", 0);
			Begin(vault, 0);
			Assert.AreEqual(before, Capacity);
			Begin(vault, .99f);
			yield return Until(() => Stands(vault), 20);
			Assert.AreEqual(before + 10, Capacity);
		}

		[UnityTest]
		public IEnumerator ABunker_TakesNobodyInUntilItIsFinished()
		{
			var bunker = Dig("Bunker", 0);
			Assert.IsTrue(Get<bool>(bunker, "HasRoom"));
			Begin(bunker, 0);
			Assert.IsFalse(Get<bool>(bunker, "HasRoom"));
			Begin(bunker, .99f);
			yield return Until(() => Get<bool>(bunker, "HasRoom"), 20);
		}

		[UnityTest]
		public IEnumerator ARebuiltGenerator_IsBuiltAgain()
		{
			var generator = Dig("Generator", 0);
			Call(generator, "TakeDamage", 1000f);
			Assert.IsTrue((bool)Call(generator, "Rebuild"));
			Assert.IsTrue(Get<bool>(generator, "IsUnderConstruction"));
			Assert.IsFalse(Get<bool>(generator, "CanSupply"));
			Assert.IsFalse((bool)Call(generator, "Rebuild"));
			yield return null;
		}
	}
}
#endif
