#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class BuildMenuTests : TownTest
	{
		const string Surface = "Shop_Small";

		static Component Drawer => (Component)Object.FindAnyObjectByType(GameType("BuildDrawer"));

		static Component[] Cards => Drawer.GetComponentsInChildren(GameType("DragObjectToWorld"), true).Cast<Component>().ToArray();

		static string CategoryOf(Component card) => Get<object>(Get<object>(card, "Info"), "Category").ToString();

		static bool IsUnderground(Component card) => Get<bool>(Get<object>(card, "Info"), "Underground");

		static bool NeedsGodMode(Component card) => Get<bool>(Get<object>(card, "Info"), "NeedsGodMode");

		static bool IsShown(Component card) => card.transform.parent.gameObject.activeSelf;

		static void Choose(string category) =>
			Call(Drawer, "Choose", Enum.Parse(GameType("CardCategory"), category));

		[UnityTest]
		public IEnumerator Drawer_OpensWithEverySurfaceBuilding_AndNothingUnderground()
		{
			yield return null;
			Assert.IsTrue(Cards.Any(IsShown));
			foreach (var card in Cards)
				Assert.AreEqual(!IsUnderground(card) && !NeedsGodMode(card), IsShown(card), card.transform.parent.name);
		}

		[UnityTest]
		public IEnumerator WhatComesByItself_IsOnlyOfferedInGodMode()
		{
			yield return null;
			var rare = Cards.Where(NeedsGodMode).ToArray();
			Assert.Greater(rare.Length, 3);
			Assert.IsFalse(rare.Any(IsShown));
			GodMode(true);
			yield return null;
			yield return null;
			Assert.IsTrue(rare.All(IsShown));
			GodMode(false);
			yield return null;
			yield return null;
			Assert.IsFalse(rare.Any(IsShown));
		}

		static void GodMode(bool on) => GameType("GodMode").GetProperty("Enabled", Members).SetValue(null, on);

		[TearDown]
		public void LeaveGodMode() => GodMode(false);

		[UnityTest]
		public IEnumerator ShopsAndHomes_AreOfferedOncePerPlot()
		{
			yield return null;
			string[] NamesIn(string category) => Cards.Where(card => CategoryOf(card) == category)
				.Select(card => Get<string>(Get<object>(card, "Info"), "Name")).ToArray();
			CollectionAssert.AreEquivalent(new[] { "Small house", "Medium house", "Wide house" }, NamesIn("Homes"));
			CollectionAssert.IsSubsetOf(new[] { "Small shop", "Medium shop", "Wide shop" }, NamesIn("Shops"));
			CollectionAssert.DoesNotContain(Cards.Select(card => card.transform.parent.name).ToArray(), "Building_Normal_Store_Barber Button");
		}

		[UnityTest]
		public IEnumerator EveryShopAndHome_HasASymbol()
		{
			yield return null;
			foreach (var card in Cards.Where(card => CategoryOf(card) is "Homes" or "Shops"))
				Assert.IsNotNull(card.transform.Find("Symbol"), card.transform.parent.name);
		}

		[UnityTest]
		public IEnumerator Filter_ShowsItsOwnCategory_AndAllBringsTheRestBack()
		{
			yield return null;
			int everything = Cards.Count(IsShown);
			Choose("Homes");
			Assert.IsTrue(Cards.Any(IsShown));
			Assert.IsTrue(Cards.Where(IsShown).All(card => CategoryOf(card) == "Homes"));
			Choose("All");
			Assert.AreEqual(everything, Cards.Count(IsShown));
		}

		[UnityTest]
		public IEnumerator Underground_ShowsOnlyBuriedBuildings_EvenAfterASurfaceFilter()
		{
			yield return null;
			Choose("Homes");
			Set(Drawer, "underground", true);
			Choose("Homes");
			Assert.IsTrue(Cards.Any(IsShown));
			Assert.IsTrue(Cards.Where(IsShown).All(IsUnderground));
			Set(Drawer, "underground", false);
			Choose("Homes");
			Assert.IsTrue(Cards.Where(IsShown).All(card => CategoryOf(card) == "Homes"));
		}

		[UnityTest]
		public IEnumerator EveryCard_HasANameAndATextForItsTooltip()
		{
			yield return null;
			foreach (var card in Cards)
			{
				var info = Get<object>(card, "Info");
				Assert.IsNotEmpty(Get<string>(info, "Name"), card.transform.parent.name);
				Assert.IsNotEmpty(Get<string>(info, "Detail"), card.transform.parent.name);
			}
		}

		[UnityTest]
		public IEnumerator Shadow_StandsWhereTheBuildingWillLand()
		{
			yield return null;
			var prefab = Prefab(Surface);
			var spawner = new GameObject("Held", typeof(SpriteRenderer)).AddComponent(GameType("ObjectSpawner"));
			Set(spawner, "prefab", prefab);
			Set(spawner, "currentType", Enum.Parse(GameType("EventCategory"), "Building"));
			Set(spawner, "costScript", prefab.GetComponentInChildren(GameType("EventCost")));
			var finger = Activator.CreateInstance(Type.GetType("Lean.Touch.LeanFinger, " + GameType("ObjectSpawner").GetField("SpawnFinger").FieldType.Assembly.FullName));
			var above = Frame.ToWorld(new PocketPlanet.Planet.PlanetCoord(Middle(Here) - 3, 2f));
			finger.GetType().GetField("ScreenPosition").SetValue(finger, (Vector2)Camera.main.WorldToScreenPoint(above));
			Set(spawner, "SpawnFinger", finger);
			spawner.gameObject.AddComponent(GameType("PlacementShadow"));
			yield return null;
			yield return null;
			var shadow = Get<Transform>(Get<object>(spawner.GetComponent(GameType("PlacementShadow")), "shadow"), "root");
			var landing = Get<Vector2>(Get<object>(spawner, "Spot"), "Position");
			Assert.AreEqual(0f, Vector2.Distance(landing, shadow.position), .001f);
			Assert.AreEqual(0f, Frame.ToCoord(shadow.position).Height, .01f);
			Object.Destroy(spawner.gameObject);
			yield return null;
			Assert.IsTrue(shadow == null, "The shadow stayed behind");
		}

		[UnityTest]
		public IEnumerator HoveringOverALayer_SwitchesToItAtOnce()
		{
			yield return null;
			var owner = new GameObject("Choosing");
			Func<PocketPlanet.Planet.SurfaceRow?> unknown = () => null;
			Call(GameType("LayerPicker"), "Open", owner, unknown);
			yield return null;
			var picker = owner.GetComponent(GameType("LayerPicker"));
			var back = owner.GetComponentsInChildren<Image>().Single(one => one.name == "Back layer");
			Call(picker, "Hover", Call(picker, "At", (Vector2)back.transform.position));
			Assert.AreEqual(PocketPlanet.Planet.SurfaceRow.Back, PocketPlanet.Planet.BuildRowSelection.ActiveRow);
			Object.Destroy(owner);
			PocketPlanet.Planet.BuildRowSelection.Active.Select(PocketPlanet.Planet.SurfaceRow.Front);
		}
	}
}
#endif
