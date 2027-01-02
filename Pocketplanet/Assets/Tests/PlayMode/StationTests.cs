#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class StationTests : SiloFixture
	{
		const string StationName = "Space station";

		static object Stations => Get<object>(Orbit, "Stations");
		static object[] All => ((IEnumerable)Get<object>(Stations, "All")).Cast<object>().ToArray();
		static object Station => All[0];
		static int Count => Get<int>(Stations, "Count");
		static float ArcOf(object station) => Get<float>(station, "Arc");
		static int Satellites => Get<int>(Orbit, "Count");
		static int Wings => Get<int>(Station, "Wings");
		static bool Exists => Get<bool>(Station, "Exists");
		static GameObject Body => GameObject.Find(StationName);
		bool Send(StationPart part) => (bool)Call(Orbit, "LaunchPart", silo, part);
		static void Fly(float seconds) => Call(Orbit, "Move", seconds);
		static bool Meteor(Vector2 point) => (bool)Call(Orbit, "Intercept", point, point, .1f);

		static object Make(string type, params object[] arguments) =>
			System.Activator.CreateInstance(GameType(type), Members, null, arguments, null);

		void PrepareRocket()
		{
			Assert.IsTrue((bool)Call(silo, "TryBuildRocket", game));
			Call(Get<object>(silo, "Pads"), "Advance", RocketYard.BuildSeconds);
		}

		void Add(StationPart part)
		{
			PrepareRocket();
			Assert.IsTrue(Send(part));
			Fly(8.1f);
			Fly(1f);
		}

		[UnityTest]
		public IEnumerator TheFirstRocketBuildsTheCore_AboveItsSilo()
		{
			Install(SiloPart.RocketPad);
			PrepareRocket();
			var frame = PlanetHost.Active.Planet.Frame;
			float pad = frame.ToCoord(silo.transform.Find("Graphics/Building/Rocket 1").position).Arc;
			int points = Points;
			Assert.IsFalse(Send(StationPart.Habitation), "A wing needs a core");
			Assert.IsTrue(Send(StationPart.Core));
			Assert.AreEqual(points, Points, "The load is free");
			Assert.AreEqual(0, Satellites);
			Fly(3.9f);
			Assert.IsNull(Body);
			Fly(.2f);
			Assert.IsNotNull(Body);
			var place = frame.ToCoord(Body.transform.position);
			Assert.AreEqual(pad, place.Arc, .01f);
			Assert.AreEqual(7.5f, place.Height, .1f);
			yield return null;
		}

		[UnityTest]
		public IEnumerator FourWingsFit_AndNeverMore()
		{
			Install(SiloPart.RocketPad);
			Add(StationPart.Core);
			for (int i = 1; i <= 4; i++)
			{
				Add(StationPart.Habitation);
				Assert.AreEqual(i, Wings);
			}
			PrepareRocket();
			Assert.IsFalse(Send(StationPart.Habitation));
			var size = Extent();
			Assert.LessOrEqual(size.x, 4.81f);
			Assert.LessOrEqual(size.y, 3f);
			Assert.IsTrue((bool)Call(Orbit, "Launch", silo), "A satellite still fits");
			yield return null;
		}

		[UnityTest]
		public IEnumerator EachDockShowsWealthAndHappinessIndependently()
		{
			Install(SiloPart.RocketPad);
			Add(StationPart.Core);
			Add(StationPart.Habitation);
			Add(StationPart.Garden);
			Add(StationPart.MedicalBay);
			Add(StationPart.Laboratory);
			Assert.AreEqual(5, Body.transform.childCount);
			foreach (Transform part in Body.transform)
			{
				var hull = part.GetComponent<SpriteRenderer>().sprite;
				var finish = part.GetComponent(GameType("StationFinish"));
				var metal = part.Find("Hull finish").GetComponent<SpriteRenderer>();
				var sills = part.Find("Cabin sills").GetComponent<SpriteRenderer>();
				Call(finish, "Show", -100f, 100f);
				Assert.AreEqual(hull.name + "Worn", metal.sprite.name);
				Assert.AreEqual(hull.name + "Bloom", sills.sprite.name);
				Assert.AreEqual(hull.bounds, metal.sprite.bounds);
				Assert.AreEqual(hull.bounds, sills.sprite.bounds);
				Call(finish, "Show", 100f, -100f);
				Assert.AreEqual(hull.name + "Gold", metal.sprite.name);
				Assert.AreEqual(hull.name + "Shut", sills.sprite.name);
				Call(finish, "Show", 10f, 10f);
				Assert.IsFalse(metal.gameObject.activeSelf);
				Assert.IsFalse(sills.gameObject.activeSelf);
			}
			yield return null;
		}

		static Vector2 Extent()
		{
			var parts = Body.GetComponentsInChildren<SpriteRenderer>();
			var min = Vector2.positiveInfinity;
			var max = Vector2.negativeInfinity;
			foreach (var part in parts)
			{
				Vector2 half = part.sprite.bounds.extents;
				Vector2 centre = part.transform.localPosition;
				min = Vector2.Min(min, centre - half);
				max = Vector2.Max(max, centre + half);
			}
			return max - min;
		}

		[UnityTest]
		public IEnumerator TwoStationsFit_SideBySide_AndNeverMore()
		{
			Install(SiloPart.RocketPad);
			Add(StationPart.Core);
			PrepareRocket();
			Assert.IsTrue(Send(StationPart.Core));
			Assert.AreEqual(2, Count, "A core on its way counts");
			Fly(8.1f);
			Assert.IsTrue(All.All(station => Get<bool>(station, "Exists")));
			var frame = PlanetHost.Active.Planet.Frame;
			float apart = ArcRange.Distance(ArcOf(All[0]), ArcOf(All[1]), frame.Circumference) * (frame.Radius + 7.5f) / frame.Radius;
			Assert.Greater(apart, (float)GameType("SpaceStation").GetField("Width", Members).GetValue(null), "They overlap");
			PrepareRocket();
			Assert.IsFalse(Send(StationPart.Core));
			var centre = (Vector2)Body.transform.position;
			Assert.IsTrue(Meteor(centre));
			Assert.AreEqual(1, Count);
			Assert.IsTrue(Send(StationPart.Core), "A lost one can be replaced");
			yield return null;
		}

		[UnityTest]
		public IEnumerator WingsGoToTheOtherStation_WhenTheNearestIsFull()
		{
			Install(SiloPart.RocketPad);
			Add(StationPart.Core);
			Add(StationPart.Core);
			for (int i = 1; i <= 4; i++)
				Add(StationPart.Habitation);
			Assert.AreEqual(4, Wings);
			Add(StationPart.Habitation);
			Assert.AreEqual(4, Wings);
			Assert.AreEqual(1, Get<int>(All[1], "Wings"));
			Assert.AreSame(All[1], Get<object>(Stations, "Shown"));
			yield return null;
		}

		[UnityTest]
		public IEnumerator BothStationsAreStillThereAfterLoading()
		{
			Install(SiloPart.RocketPad);
			Add(StationPart.Core);
			Add(StationPart.Core);
			Add(StationPart.Habitation);
			var arcs = All.Select(ArcOf).ToArray();
			var saved = Make("Saving.SavedValues");
			Call(Orbit, "Save", saved);
			Call(Orbit, "Dispose");
			var loaded = Make("SpaceStations", PlanetHost.Active.Planet.Frame);
			Call(loaded, "Load", saved);
			var stations = ((IEnumerable)Get<object>(loaded, "All")).Cast<object>().ToArray();
			CollectionAssert.AreEqual(arcs, stations.Select(ArcOf).ToArray());
			CollectionAssert.AreEqual(new[] { 1, 0 }, stations.Select(station => Get<int>(station, "Wings")).ToArray());
			Call(loaded, "Remove");
			yield return null;
		}

		[UnityTest]
		public IEnumerator AFormerSolarDockIsFreeAndTheNextLaserKeepsItsCharge()
		{
			var saved = Make("Saving.SavedValues");
			var set = saved.GetType().GetMethod("Set", new[] { typeof(string), typeof(string) });
			set.Invoke(saved, new object[] { "docks", "0 1 3" });
			set.Invoke(saved, new object[] { "parts", "0 7 5" });
			set.Invoke(saved, new object[] { "charges", "0 0 0.75" });
			Call(Orbit, "Load", saved);
			Assert.AreEqual(1, Wings);
			Assert.AreEqual(2, Body.transform.childCount);
			Assert.AreEqual(.75f, (float)Call(Get<object>(Station, "Modules"), "ChargeAt", 3));
			Assert.IsFalse(Get<System.Collections.Generic.IReadOnlyList<StationPart>>(Stations, "Loads").Contains((StationPart)7));
			var plan = Get<StationPlan>(Station, "plan");
			Assert.AreEqual(3, plan.FreeDocks);
			Assert.IsTrue(plan.TrySend(StationPart.Laboratory, out int dock));
			Assert.AreEqual(1, dock);
			yield return null;
		}

		[UnityTest]
		public IEnumerator ACityWithMoreSatellitesKeepsThem_ButGetsNoMore()
		{
			Install(SiloPart.RocketPad);
			var saved = Make("Saving.SavedValues");
			saved.GetType().GetMethod("Set", new[] { typeof(string), typeof(string) }).Invoke(saved, new object[] { "satellites", "0 5 10 15 20 25" });
			Call(Orbit, "Load", saved);
			Assert.AreEqual(6, Satellites);
			PrepareRocket();
			Assert.IsFalse((bool)Call(Orbit, "Launch", silo));
			yield return null;
		}

		[UnityTest]
		public IEnumerator AFullOrbitOfSatellites_DoesNotBlockTheStation()
		{
			Install(SiloPart.RocketPad);
			for (int i = 0; i < 4; i++)
			{
				PrepareRocket();
				Assert.IsTrue((bool)Call(Orbit, "Launch", silo));
				Fly(4.1f);
			}
			PrepareRocket();
			Assert.IsFalse((bool)Call(Orbit, "Launch", silo));
			Assert.IsTrue(Send(StationPart.Core));
			Fly(4.1f);
			Assert.AreEqual(4, Satellites);
			yield return null;
		}

		[UnityTest]
		public IEnumerator AWingFromTheFarSide_DocksWithinEightSeconds()
		{
			Install(SiloPart.RocketPad);
			Add(StationPart.Core);
			PrepareRocket();
			var station = (Vector2)Body.transform.position;
			silo.transform.position = -silo.transform.position;
			var rocket = silo.transform.Find("Graphics/Building/Rocket 1");
			Assert.IsTrue(Send(StationPart.Habitation));
			var before = (Vector2)rocket.position;
			float longest = 0;
			for (int i = 0; i < 78; i++)
			{
				Fly(.1f);
				longest = Mathf.Max(longest, Vector2.Distance(before, rocket.position));
				before = rocket.position;
			}
			Assert.AreEqual(0, Wings);
			Assert.Less(Vector2.Distance(station, rocket.position), 3f);
			Assert.Less(longest, 2f, "No jumps");
			Fly(.3f);
			Assert.AreEqual(1, Wings);
			yield return null;
		}

		[UnityTest]
		public IEnumerator AMeteorTakesTheNewestWing_ThenTheCore()
		{
			Install(SiloPart.RocketPad);
			Add(StationPart.Core);
			Add(StationPart.Habitation);
			var centre = (Vector2)Body.transform.position;
			Assert.IsFalse(Meteor(centre * 1.6f), "A miss");
			Assert.IsTrue(Meteor(centre));
			Assert.AreEqual(0, Wings);
			Assert.IsTrue(Exists);
			Assert.AreEqual("Habitation wing", Get<string>(Orbit, "LastLoss"));
			Assert.IsTrue(Meteor(centre));
			Assert.IsFalse(Exists);
			Assert.IsFalse(Meteor(centre));
			yield return null;
			Assert.IsNull(Body);
			Add(StationPart.Core);
			Assert.IsTrue(Exists);
			Assert.AreEqual(1, Body.transform.childCount);
			Assert.AreEqual("Core", Body.transform.GetChild(0).GetComponent<SpriteRenderer>().sprite.name);
		}

		[UnityTest]
		public IEnumerator AShieldTakesTheMeteor_AndIsUsedUp()
		{
			Install(SiloPart.RocketPad);
			Add(StationPart.Core);
			Add(StationPart.Shield);
			Add(StationPart.Habitation);
			Assert.IsNotNull(GameObject.Find("Station shield"));
			var centre = (Vector2)Body.transform.position;
			Assert.IsTrue(Meteor(centre));
			Assert.AreEqual("Shield", Get<string>(Orbit, "LastLoss"));
			Assert.AreEqual(1, Wings);
			Fly(1f);
			yield return null;
			Assert.IsNull(GameObject.Find("Station shield"));
			Assert.IsTrue(Meteor(centre));
			Assert.AreEqual("Habitation wing", Get<string>(Orbit, "LastLoss"));
		}

		[UnityTest]
		public IEnumerator NoMeteorSlipsThroughTheCore([Values(0f, .4f, .78f)] float across)
		{
			Install(SiloPart.RocketPad);
			Add(StationPart.Core);
			Vector2 above = Body.transform.TransformPoint(new Vector3(across, 3f));
			Vector2 below = Body.transform.TransformPoint(new Vector3(across, -3f));
			Assert.IsTrue((bool)Call(Orbit, "Intercept", above, below, .1f));
			Assert.IsFalse(Exists);
			yield return null;
		}

		[UnityTest]
		public IEnumerator OnlyTheStationItselfIsTapped([Values(0f, 45f, 90f)] float tilt)
		{
			Install(SiloPart.RocketPad);
			Add(StationPart.Core);
			Body.transform.rotation = Quaternion.Euler(0, 0, tilt);
			var picker = GameType("WorldPicker").GetMethod("Pick", Members);
			GameObject Tap(Vector3 local) => (GameObject)picker.Invoke(null, new object[] { (Vector2)Body.transform.TransformPoint(local), .1f });
			Assert.AreEqual(Body, Tap(Vector3.zero));
			Assert.AreEqual(Body, Tap(Vector3.right * .6f));
			Assert.AreNotEqual(Body, Tap(new Vector3(2.4f, 1.2f)));
			Assert.AreNotEqual(Body, Tap(new Vector3(-2.4f, -1.2f)));
			yield return null;
		}

		[UnityTest]
		public IEnumerator AMeteorOnTheWay_FreesTheDock()
		{
			Install(SiloPart.RocketPad);
			PrepareRocket();
			var rocket = silo.transform.Find("Graphics/Building/Rocket 1");
			Send(StationPart.Core);
			Fly(1f);
			Assert.IsTrue(Meteor(rocket.TransformPoint(Vector3.up * .138f)));
			Assert.AreEqual(0, Satellites);
			Fly(8f);
			Assert.IsFalse(Exists);
			PrepareRocket();
			Assert.IsTrue(Send(StationPart.Core));
			yield return null;
		}

		[UnityTest]
		public IEnumerator AWingIsLost_WhenTheCoreGoesFirst()
		{
			Install(SiloPart.RocketPad);
			Add(StationPart.Core);
			PrepareRocket();
			Send(StationPart.Habitation);
			Assert.IsTrue(Meteor(Body.transform.position));
			Fly(8.1f);
			Assert.IsFalse(Exists);
			Assert.AreEqual(0, Wings);
			Assert.AreEqual("Core and wing", Get<string>(Orbit, "LastLoss"));
			Assert.AreEqual(0, Satellites);
			yield return null;
		}
	}
}
#endif
