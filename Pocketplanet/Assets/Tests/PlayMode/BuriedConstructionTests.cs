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
