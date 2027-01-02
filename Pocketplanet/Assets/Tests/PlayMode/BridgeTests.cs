#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class BridgeTests : TownTest
	{
		Component bridge;
		float acrossArc;

		static object Walkway => Get<object>(GameType("Buildings.BridgeUpgrade"), "Walkway");
		static LandMap Walkers => Get<LandMap>(GameType("Citizens.Reach"), "Land");
		static LandMap Vehicles => Get<LandMap>(GameType("Citizens.Reach"), "Roads");
		bool PeopleCross => Walkers.SameLand(Shores(Here)[1], acrossArc);
		bool VehiclesCross => Vehicles.SameLand(Shores(Here)[1], acrossArc);

		IEnumerator BuildBridge()
		{
			float shore = Shores(Here)[1];
			acrossArc = shore + .2f;
			while (Land.IsSea(acrossArc))
				acrossArc += .1f;
			acrossArc = ArcRange.Wrap(acrossArc + .3f, Frame.Circumference);
			var place = Frame.ToWorld(new PlanetCoord(ArcRange.Wrap(shore + 2f, Frame.Circumference), 0f));
			bridge = Object.Instantiate(Prefab("Bridge"), place, Quaternion.identity).GetComponent(GameType("Buildings.Building"));
			yield return null;
			yield return null;
			Assert.IsTrue(Get<bool>(bridge, "IsOperational"));
		}

		IEnumerator AddWalkway()
		{
			Call(Game, "AddGamePoints", 5);
			Assert.IsTrue((bool)Call(bridge, "TryUpgrade", Walkway, Game));
			FinishWork(bridge);
			yield return Until(() => Get<bool>(bridge, "HasWalkway"), 20, "The walkway was never finished");
			yield return null;
		}

		[UnityTest]
		public IEnumerator SwitchingRows_HidesTheBridgeWithoutClosingTheCrossing()
		{
			var rows = BuildRowSelection.Active;
			var original = rows.Current;
			try
			{
				rows.Select(SurfaceRow.Middle);
				yield return BuildBridge();
				var facade = Get<SpriteRenderer>(bridge, "Facade");
				var sign = facade.transform.Find("Building type").GetComponent<SpriteRenderer>();
				Assert.IsTrue(sign.forceRenderingOff);
				foreach (var row in SurfaceRows.FrontToBack)
				{
					rows.Select(row);
					yield return null;
					Assert.AreEqual(row != SurfaceRow.Front, facade.forceRenderingOff);
					Assert.AreEqual(facade.forceRenderingOff, sign.forceRenderingOff);
					Assert.AreEqual(row == SurfaceRow.Front, Call(GameType("WorldPicker"), "IsPickable", bridge.gameObject));
					Assert.IsTrue(VehiclesCross);
				}
				rows.Select(SurfaceRow.Front);
				Assert.IsFalse(facade.forceRenderingOff);
			}
			finally
			{
				rows.Select(original);
			}
		}

		[UnityTest]
		public IEnumerator PeopleCross_OnlyOnceTheWalkwayIsDone()
		{
			yield return BuildBridge();
			Assert.IsTrue(VehiclesCross);
			Assert.IsFalse(PeopleCross);
			yield return AddWalkway();
			Assert.IsTrue(PeopleCross);
			Assert.IsTrue(VehiclesCross);
		}

		[UnityTest]
		public IEnumerator Errand_CrossesTheBridgeOnFoot()
		{
			yield return BuildBridge();
			yield return AddWalkway();
			yield return Build(Shop, ArcRange.Wrap(acrossArc + 2f, Frame.Circumference));
			var shop = Made;
			Component person = null;
			yield return Outside(Shores(Here)[1] - .5f, one => person = one);
			SetAction(person, "BuyFromStore", person, shop);
			bool crossed = false;
			yield return Until(() =>
			{
				crossed |= Land.IsSea(ArcOf(person));
				return Get<List<GameObject>>(shop, "PeopleInside").Contains(person.gameObject);
			}, 120);
			Assert.IsTrue(crossed);
		}

		[UnityTest]
		public IEnumerator AnyLook_CanBeBuiltAndKeepsTheWalkway()
		{
			yield return BuildBridge();
			yield return AddWalkway();
			Call(Game, "AddGamePoints", 5);
			foreach (var look in System.Enum.GetValues(GameType("Buildings.BridgeKind")))
			{
				bool isOther = !look.Equals(Get<object>(bridge, "Kind"));
				Assert.AreEqual(isOther, (bool)Call(bridge, "TryUpgrade", Call(GameType("Buildings.BridgeUpgrade"), "To", look), Game));
				if (isOther)
					FinishWork(bridge);
				yield return Until(() => look.Equals(Get<object>(bridge, "Kind")) && !Get<bool>(bridge, "IsUpgrading"), 20);
				Assert.IsTrue(Get<bool>(bridge, "HasWalkway"));
				Assert.IsTrue(PeopleCross);
			}
		}

		[UnityTest]
		public IEnumerator FallingBridge_BringsPeopleAshore()
		{
			yield return BuildBridge();
			yield return AddWalkway();
			Component person = null;
			yield return Outside(ArcOf(bridge), one => person = one);
			Call(bridge, "TakeDamage", 1000f);
			yield return null;
			Assert.IsFalse(Land.IsSea(ArcOf(person)), "They were left at sea");
			Assert.AreEqual("StunAction", ActionOf(person).GetType().Name);
			Assert.IsFalse(PeopleCross);
			Assert.IsFalse(VehiclesCross);
		}

		[UnityTest]
		public IEnumerator BrokenBridge_StaysAndOpensAgainOnceRepaired()
		{
			yield return BuildBridge();
			yield return AddWalkway();
			Call(bridge, "TakeDamage", 1000f);
			yield return null;
			yield return null;
			Assert.IsTrue(Get<bool>(bridge, "IsBroken"));
			Assert.IsFalse(Get<bool>(bridge, "IsOperational"));
			Assert.IsFalse(Get<bool>(bridge, "CanMove"));
			Assert.IsFalse(PeopleCross);
			Assert.IsFalse(VehiclesCross);
			Call(Game, "AddGamePoints", 5);
			Assert.IsTrue((bool)Call(bridge, "TryRepair", Game));
			yield return Until(() => !Get<bool>(bridge, "IsBroken"), 30, "The bridge was never repaired");
			yield return null;
			Assert.IsTrue(Get<bool>(bridge, "HasWalkway"));
			Assert.IsTrue(PeopleCross);
			Assert.IsTrue(VehiclesCross);
		}

		[UnityTest]
		public IEnumerator BrokenBridge_TakesNoMoreDamage()
		{
			yield return BuildBridge();
			Call(bridge, "TakeDamage", 1000f);
			float health = Get<float>(bridge, "Health");
			Call(bridge, "TakeDamage", 1000f);
			yield return null;
			Assert.AreEqual(health, Get<float>(bridge, "Health"));
			Assert.IsTrue(Get<bool>(bridge, "NeedsRepair"));
		}

		// A guest who mends buildings raises the health without a repair.
		[UnityTest]
		public IEnumerator BrokenBridge_OpensWithFullHealthHoweverItGotThere()
		{
			yield return BuildBridge();
			Call(bridge, "TakeDamage", 1000f);
			yield return null;
			Set(bridge, "Health", Get<float>(bridge, "MaxHealth"));
			yield return null;
			yield return null;
			Assert.IsFalse(Get<bool>(bridge, "IsBroken"));
			Assert.IsTrue(VehiclesCross);
		}

		[UnityTest]
		public IEnumerator BridgeLostDuringTheWalkwayWork_ClosesTheRoad()
		{
			yield return BuildBridge();
			Call(Game, "AddGamePoints", 5);
			Assert.IsTrue((bool)Call(bridge, "TryUpgrade", Walkway, Game));
			yield return null;
			Call(bridge, "TakeDamage", 1000f);
			yield return Until(() => !VehiclesCross, 2);
			Assert.IsFalse(PeopleCross);
		}

		[UnityTest]
		public IEnumerator Bridge_DoesNotBurn()
		{
			yield return BuildBridge();
			Call(bridge, "StartFire");
			yield return null;
			Assert.IsFalse(Get<bool>(bridge, "IsOnFire"));
		}
	}
}
#endif
