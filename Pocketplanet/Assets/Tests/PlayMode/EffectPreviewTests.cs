#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	/// <summary>While a building looks for a place the camera zooms out and tells what it would change.</summary>
	public class EffectPreviewTests : TownTest
	{
		Component Rig => Get<Component>(Game, "CameraController");
		float Zoom => Get<float>(Rig, "CurrentZoomAmount");
		float Height => Get<float>(Rig, "PannedHeight");

		static Component BuildingOn(GameObject prefab) => prefab.GetComponent(GameType("Buildings.Building"));

		/// <summary>The effects on one building, or on the candidate itself.</summary>
		static string[] Effects(Component candidate, float arc, Component target)
		{
			var survey = Make("Buildings.EffectSurvey", candidate);
			Call(survey, "Look", arc);
			return Get<IEnumerable>(survey, target == null ? "Itself" : "Others").Cast<object>()
				.Where(effect => target == null || Get<Component>(effect, "Target") == target)
				.Select(effect => $"{Get<object>(effect, "Kind")} {Get<string>(effect, "Amount")}").ToArray();
		}

		IEnumerator LookAt(Component building)
		{
			Time.timeScale = 1;
			BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
			Call(Rig, "FocusOn", building.transform);
			yield return new WaitForSeconds(2);
		}

		static void OpenMove(Component building) => Call(GameType("MoveSpotPicker"), "Open", building);
		static void CloseMove() => Call(GameType("MoveSpotPicker"), "Close");

		[UnityTest]
		public IEnumerator Moving_ZoomsOut_AndComesBackToTheSameView()
		{
			yield return Build("Factory", Middle(Here) + 3);
			var factory = Made;
			yield return LookAt(factory);
			float zoom = Zoom, height = Height;
			var turn = Rig.transform.rotation;
			OpenMove(factory);
			yield return new WaitForSeconds(1);
			Assert.Less(Zoom, zoom - .05f);
			Assert.IsTrue(Get<bool>(Rig, "IsZoomedIn"), "The city view was left");
			float side = Camera.main.orthographicSize * Camera.main.aspect;
			var range = Object.FindAnyObjectByType<RangeBand>().Current;
			Assert.Greater(side, Frame.Radius * Mathf.Sin(range.Length / 2f / Frame.Radius), "The range doesn't fit");
			Rig.transform.Rotate(0, 0, 30);
			CloseMove();
			yield return new WaitForSeconds(1);
			Assert.AreEqual(zoom, Zoom, .001f);
			Assert.AreEqual(height, Height, .001f);
			Assert.Less(Quaternion.Angle(turn, Rig.transform.rotation), .1f);
		}

		[UnityTest]
		public IEnumerator NearAShore_TheWholeRangeIsInView()
		{
			var land = new LandMap(PlanetHost.Active.Planet.Surface.Profile);
			float shore = Middle(Here);
			while (!land.IsSea(shore + 1f))
				shore += .1f;
			yield return Build(Shop, shore);
			yield return LookAt(Made);
			OpenMove(Made);
			yield return new WaitForSeconds(1);
			float side = Camera.main.orthographicSize * Camera.main.aspect;
			var range = Object.FindAnyObjectByType<RangeBand>().Current;
			float middle = Frame.ToCoord(Frame.Center + (Vector2)Rig.transform.up * Frame.Radius).Arc;
			foreach (float end in new[] { range.Start, range.End })
				Assert.Greater(side, Frame.Radius * Mathf.Sin(Mathf.Min(ArcRange.Distance(middle, end, Frame.Circumference) / Frame.Radius, Mathf.PI / 2f)), "An end of the range is outside the screen");
			Assert.GreaterOrEqual(Height, 0f, "The view opened the underground");
			CloseMove();
		}

		[UnityTest]
		public IEnumerator ClosingAtOnce_StillComesBack()
		{
			yield return LookAt(Home);
			float zoom = Zoom;
			OpenMove(Home);
			yield return new WaitForSeconds(.2f);
			CloseMove();
			yield return new WaitForSeconds(.2f);
			OpenMove(Home);
			yield return new WaitForSeconds(.2f);
			CloseMove();
			yield return new WaitForSeconds(1);
			Assert.AreEqual(zoom, Zoom, .001f);
		}

		[UnityTest]
		public IEnumerator AnotherLook_OnTheWayBack_DoesNotKeepTheWideView()
		{
			yield return Build("Factory", Middle(Here) + 3);
			yield return LookAt(Made);
			float zoom = Zoom;
			OpenMove(Made);
			yield return new WaitForSeconds(1);
			CloseMove();
			yield return null;
			yield return null;
			Call(Rig, "FocusOn", Home.transform);
			yield return new WaitForSeconds(2);
			Assert.AreEqual(zoom, Zoom, .001f);
		}

		[UnityTest]
		public IEnumerator ASelection_OnTheWayBack_DoesNotKeepTheWideView([Values("PanToSelection", "CancelMotion")] string interruption)
		{
			yield return Build("Factory", Middle(Here) + 3);
			yield return LookAt(Made);
			float zoom = Zoom;
			OpenMove(Made);
			yield return new WaitForSeconds(1);
			CloseMove();
			yield return null;
			yield return null;
			if (interruption == "CancelMotion")
				Call(Rig, interruption);
			else
				Call(Rig, interruption, (Vector2)Home.transform.position);
			yield return new WaitForSeconds(1);
			Assert.AreEqual(zoom, Zoom, .001f);
			Assert.IsFalse(Get<bool>(Rig, "HasWideFrame"));
		}

		[UnityTest]
		public IEnumerator APinch_CantLeaveTheOverview()
		{
			yield return LookAt(Home);
			OpenMove(Home);
			yield return new WaitForSeconds(1);
			Call(Rig, "ScaleView", 10f);
			Call(Rig, "ReleaseZoom");
			yield return new WaitForSeconds(1);
			Assert.IsTrue(Get<bool>(Rig, "IsZoomedIn"));
			CloseMove();
		}

		[UnityTest]
		public IEnumerator Following_GoesOnAfterwards()
		{
			yield return LookAt(Home);
			Call(Rig, "Follow", Home.transform);
			Call(Rig, "OpenOverview", 2.5f, false, null);
			yield return new WaitForSeconds(1);
			Call(Rig, "CloseOverview");
			yield return new WaitForSeconds(1);
			Assert.AreEqual(Home.transform, Get<Transform>(Rig, "followTarget"));
		}

		[UnityTest]
		public IEnumerator HomesMakeAShopWealthier_ButAShopNeverMakesHomesWealthier()
		{
			var shop = BuildingOn(Prefab(Shop));
			var home = BuildingOn(Get<GameObject[]>(Game, "SmallHouses")[0]);
			float arc = ArcOf(Home);
			CollectionAssert.IsEmpty(Effects(shop, arc + 1.5f, Home).Where(IsWealth));
			CollectionAssert.Contains(Effects(shop, arc + 1.5f, null), "Wealth 1/2");
			yield return Build(Shop, arc + 1.5f);
			CollectionAssert.IsEmpty(Effects(home, arc, null).Where(IsWealth));
			CollectionAssert.Contains(Effects(home, arc + 2.5f, Made), "Wealth +");
			var second = Made;
			yield return PlaceHome(arc + 3);
			CollectionAssert.Contains(Effects(Home, arc - 3.5f, second), "Wealth 1/2", "Growth stops, the level stays");
		}

		static bool IsWealth(string effect) => effect.StartsWith("Wealth");

		[UnityTest]
		public IEnumerator AFactory_BothersHomes_AndDecidesWhichShopsHaveGoods()
		{
			var factory = BuildingOn(Prefab("Factory"));
			float arc = ArcOf(Home);
			yield return Build(Shop, arc + 1.5f);
			var shop = Made;
			CollectionAssert.Contains(Effects(factory, arc + 3f, Home), "Happiness −10");
			CollectionAssert.DoesNotContain(Effects(factory, arc + 4.5f, Home), "Happiness −10");
			CollectionAssert.AreEqual(new[] { "Goods +20%" }, Effects(factory, arc + 3f, shop).Where(label => !label.StartsWith("Wealth")));
			CollectionAssert.Contains(Effects(factory, arc + Frame.Circumference / 2f, shop), "Goods None");
			yield return Build("Factory", arc + 3.5f);
			CollectionAssert.DoesNotContain(Effects(factory, arc + 3f, Home), "Happiness −10", "Only the worst smoke counts");
			CollectionAssert.Contains(Effects(BuildingOn(Get<GameObject[]>(Game, "SmallHouses")[0]), arc, null), "Happiness −5", "The shop makes up for some of the smoke");
			CollectionAssert.DoesNotContain(Effects(Made, arc + Frame.Circumference / 2f, Home), "Happiness +10", "Nobody gets back what they lost");
		}

		[UnityTest]
		public IEnumerator AShop_MakesHomesInRangeHappier_AndFeedsThem()
		{
			var shop = BuildingOn(Prefab(Shop));
			var home = BuildingOn(Get<GameObject[]>(Game, "SmallHouses")[0]);
			float arc = ArcOf(Home);
			CollectionAssert.IsSubsetOf(new[] { "Happiness +5", "Food +" }, Effects(shop, arc + 3f, Home));
			CollectionAssert.Contains(Effects(home, arc, null), "Food None");
			yield return Build(Shop, arc + 3f);
			CollectionAssert.IsEmpty(Effects(shop, arc - 3f, Home), "A second one adds nothing");
			CollectionAssert.Contains(Effects(home, arc, null), "Happiness +5");
			CollectionAssert.DoesNotContain(Effects(home, arc, null), "Food None");
			CollectionAssert.Contains(Effects(Made, arc + Frame.Circumference / 2f, Home), "Food None");
			CollectionAssert.DoesNotContain(Effects(Made, arc + Frame.Circumference / 2f, Home), "Happiness −5", "They keep what they enjoyed");
		}

		[UnityTest]
		public IEnumerator AStation_CoversWhatIsInRange_AndASecondOneAddsLess()
		{
			var fire = BuildingOn(Prefab(FireStation));
			float arc = ArcOf(Home);
			CollectionAssert.Contains(Effects(fire, arc + 2f, Home), "Cover ++");
			CollectionAssert.DoesNotContain(Effects(fire, arc + 3.5f, Home), "Cover ++");
			yield return Build(FireStation, arc + 2f);
			CollectionAssert.Contains(Effects(fire, arc - 2f, Home), "Cover +");
		}

		[UnityTest]
		public IEnumerator EffectsGoAway_WithTheBuildingThatCausedThem()
		{
			yield return Build(FireStation, ArcOf(Home) + 2f);
			yield return LookAt(Made);
			OpenMove(Made);
			yield return new WaitForSeconds(1);
			var picker = Object.FindAnyObjectByType(GameType("MoveSpotPicker"));
			for (int i = 0; i < 180 && Get<object>(Get<object>(picker, "search"), "Objection").ToString() != "None"; i++)
			{
				Rig.transform.Rotate(0, 0, 2);
				yield return null;
			}
			yield return null;
			Assert.IsNotNull(Object.FindAnyObjectByType(GameType("EffectView")));
			Assert.Greater(Object.FindObjectsByType<Transform>().Count(part => part.name == "Outline"), 0);
			CloseMove();
			yield return null;
			yield return null;
			Assert.IsNull(Object.FindAnyObjectByType(GameType("EffectView")));
			Assert.AreEqual(0, Object.FindObjectsByType<Transform>().Count(part => part.name == "Outline"));
		}
	}
}
#endif
