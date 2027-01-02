#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class ResortTests
	{
		const BindingFlags Members = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
		static GameObject Prefab => Resources.Load<GameObject>("Buildings/Landmarks/Resort");

		[UnitySetUp]
		public IEnumerator StartTown()
		{
			yield return TestTown.Load();
			yield return null;
			yield return null;
			Assert.IsTrue(PlanetHost.Active.Planet.Surface.Mountains.Any(m => m.IsSnowy), "Main needs a mountain in the snow");
			Assert.IsTrue(PlanetHost.Active.Planet.Surface.Mountains.Any(m => !m.IsSnowy), "Main needs a mountain outside the snow");
		}

		[TearDown]
		public void RestoreTime() => Time.timeScale = 1f;

		[UnityTest]
		public IEnumerator TheSkiSlopeIsHeardUpCloseAndFadesWhenItCloses()
		{
			Component resort = null;
			yield return Open(r => resort = r);
			var camera = Object.FindAnyObjectByType(GameType("CameraController"));
			camera.GetType().GetMethod("FocusOn", new[] { typeof(Transform) }).Invoke(camera, new object[] { resort.transform });
			yield return new WaitForSecondsRealtime(2);
			var sounds = GameObject.Find("AudioManager").GetComponents<AudioSource>();
			AudioSource Loop(string name) => sounds.Single(s => s.clip && s.clip.name == name);
			Assert.Greater(Loop("Ski").volume, 0);
			Assert.AreEqual(0, Loop("Country").volume);
			Assert.AreEqual(5, resort.transform.Find("Slope").Cast<Transform>().Count(t => t.name == "Slalom flag"));
			Assert.AreEqual(0, Loop("Beach").volume);
			resort.gameObject.SetActive(false);
			yield return new WaitForSecondsRealtime(.8f);
			Assert.AreEqual(0, Loop("Ski").volume);
		}

		[UnityTest]
		public IEnumerator VisitorsRideUpAndSkiDown_ThenEverythingStandsStill()
		{
			Component resort = null;
			yield return Open(r => resort = r);
			var chair = resort.transform.Find("Slope/Chair");
			var parked = chair.localPosition;
			yield return new WaitForSeconds(0.3f);
			Assert.AreEqual(parked, chair.localPosition, "The lift runs without visitors");

			var person = Resident();
			var mood = Get<object>(person, "mood");
			((Behaviour)mood).enabled = false;
			int happiness = Get<int>(mood, "Happiness");
			Send(person, resort);
			yield return null;
			yield return null;
			Assert.IsTrue(Inside(resort).Contains(person.gameObject));

			float peak = resort.transform.Find("Slope").Cast<Transform>().Where(t => t.name == "Lift station").Max(t => t.localPosition.y);
			float highest = 0f;
			Time.timeScale = 6f;
			for (float end = Time.time + 120f; Time.time < end && Inside(resort).Contains(person.gameObject);)
			{
				var skier = resort.transform.Find("Slope/Skier");
				if (skier != null && skier.gameObject.activeSelf)
					highest = Mathf.Max(highest, skier.localPosition.y);
				yield return null;
			}
			Assert.AreEqual(peak, highest, 0.1f, "The visitor never reached the peak");
			Assert.IsFalse(Get<bool>(person, "inBuilding"));
			Assert.AreEqual(happiness, Get<int>(mood, "Happiness"));
			yield return null;
			yield return null;
			Assert.IsNull(resort.transform.Find("Slope/Skier"));
			parked = chair.localPosition;
			yield return null;
			Assert.AreEqual(parked, chair.localPosition);
		}

		[UnityTest]
		public IEnumerator PowerCut_SendsVisitorsOut()
		{
			Component resort = null;
			yield return Open(r => resort = r);
			var person = Resident();
			Send(person, resort);
			yield return null;
			yield return null;
			Assert.IsNotEmpty(Inside(resort));
			GameObject.Find("PowerPlant").SetActive(false);
			yield return null;
			yield return null;
			Assert.IsEmpty(Inside(resort));
			Assert.IsFalse(Get<bool>(person, "inBuilding"));
			yield return null;
			Assert.IsNull(resort.transform.Find("Slope/Skier"));
		}

		[UnityTest]
		public IEnumerator AfterAPowerCutWithAFullQueue_TheNextVisitorStillRides()
		{
			Component resort = null;
			yield return Open(r => resort = r);
			var home = Get<object>(Resident(), "HomeBuilding");
			var guests = Enumerable.Range(0, 4)
				.Select(_ => ((GameObject)Call(home, "CreatePerson")).GetComponent("Citizen_Civilian")).ToArray();
			yield return null;
			foreach (var guest in guests)
				Send(guest, resort);
			yield return null;
			yield return null;
			yield return null;
			Assert.AreEqual(4, Inside(resort).Length);
			var plant = GameObject.Find("PowerPlant");
			plant.SetActive(false);
			yield return null;
			yield return null;
			Assert.IsEmpty(Inside(resort));
			plant.SetActive(true);
			yield return null;
			Send(guests[0], resort);
			Time.timeScale = 6f;
			bool rode = false;
			for (float end = Time.time + 60f; Time.time < end && !rode;)
			{
				yield return null;
				var skier = resort.transform.Find("Slope/Skier");
				rode = skier != null && skier.gameObject.activeSelf;
			}
			Assert.IsTrue(rode);
		}

		[UnityTest]
		public IEnumerator InTheBackRows_TheTopStationStandsOnThePeak()
		{
			Component resort = null;
			yield return Open(r => resort = r);
			var row = resort.GetComponent<RowDepthStyle>().Row;
			var planet = PlanetHost.Active.Planet;
			var mountain = planet.Surface.MountainAt(row, planet.Frame.ToCoord(resort.transform.position).Arc);
			var art = GameObject.Find(mountain.Id).GetComponentInChildren<SpriteRenderer>();
			var station = resort.transform.Find("Slope").Cast<Transform>().Where(t => t.name == "Lift station").OrderBy(t => t.localPosition.y).Last();
			foreach (var active in SurfaceRows.FrontToBack)
			{
				BuildRowSelection.Active.Select(active);
				yield return null;
				var summit = art.transform.TransformPoint(0f, art.sprite.bounds.max.y, 0f);
				float gap = Vector3.Dot(station.position - summit, resort.transform.up);
				Assert.AreEqual(0f, gap, 0.005f, $"Active row {active}");
			}
		}

		[UnityTest]
		public IEnumerator ConstructionTakesTheMountain_AndDemolitionFreesIt()
		{
			var planet = PlanetHost.Active.Planet;
			var mountain = planet.Surface.Mountains.First(m => m.IsSnowy);
			var footprint = PlanetFootprint.For(Prefab);
			var arc = mountain.Range.Center;
			var builder = Object.FindAnyObjectByType(GameType("ConstructionHandler"));
			Assert.IsFalse(Get<GameObject[]>(builder, "Buildings").Contains(Prefab), "The city builds landmarks by itself");

			var position = planet.Frame.ToWorld(new PlanetCoord(arc, 0f));
			Assert.IsTrue((bool)Call(builder, "TryPlaceConstructionSite", position, Prefab, (SurfaceRow?)mountain.Row));
			Assert.AreEqual(PlacementReason.Occupied, planet.Placement.Check(footprint, arc, mountain.Row).Reason);

			var site = Object.FindObjectsByType(GameType("Buildings.Building_ConstructionSite")).Cast<Component>()
				.Single(s => Get<GameObject>(s, "buildingPrefab") == Prefab);
			GameType("Buildings.Building_ConstructionSite").GetField("BuildingProgress").SetValue(site, 100f);
			Component resort = null;
			for (float end = Time.time + 15f; Time.time < end && (resort == null || !Get<bool>(resort, "Open"));)
			{
				yield return null;
				resort = (Component)Object.FindAnyObjectByType(GameType("Buildings.Resort"));
			}
			Assert.IsNotNull(resort);
			Assert.IsTrue(Get<bool>(resort, "Open"));
			Assert.IsNull(resort.transform.Find("Foundation"));
			Assert.IsNull(resort.transform.Find("Garden/Trail"));
			Assert.AreEqual(PlacementReason.Occupied, planet.Placement.Check(footprint, arc, mountain.Row).Reason);

			Call(resort, "Kill");
			Assert.IsFalse(Get<bool>(resort, "Open"));
			Assert.IsTrue(planet.Placement.Check(footprint, arc, mountain.Row).IsValid);
			Assert.IsFalse(planet.Surface.Row(mountain.Row).IsFree(mountain.Range));
		}

		[UnityTest]
		public IEnumerator Rooms_AddChairsAndHealth()
		{
			Component resort = null;
			yield return Open(r => resort = r);
			var game = Object.FindAnyObjectByType(GameType("GameHandler"));
			Call(game, "AddGamePoints", 10);
			BuildRowSelection.Active.Select(resort.GetComponent<RowDepthStyle>().Row);
			Assert.IsTrue((bool)GameType("HouseInterior").GetMethod("Open").Invoke(null, new object[] { resort }));
			var rooms = ((IEnumerable)Get<object>(Get<object>(resort, "Workplace"), "All")).Cast<object>().ToArray();
			float health = Get<float>(resort, "MaxHealth");
			Assert.IsTrue(UpgradeAtOnce(rooms[0], game));
			Assert.AreEqual(health + 25f, Get<float>(resort, "MaxHealth"));
			foreach (int chairs in new[] { 6, 8 })
			{
				Assert.IsTrue(UpgradeAtOnce(rooms[1], game));
				Assert.AreEqual(chairs, Get<int>(resort, "Chairs"));
				yield return null;
				Assert.AreEqual(chairs, resort.transform.Find("Slope").Cast<Transform>().Count(t => t.name == "Chair"));
			}
		}

		[UnityTest]
		public IEnumerator Upgrades_MakeTheLodgeAHotel_WithRoomsForMoreAndHappierGuests()
		{
			Component resort = null;
			yield return Open(r => resort = r);
			var game = Object.FindAnyObjectByType(GameType("GameHandler"));
			Call(game, "AddGamePoints", 100);
			Call(resort, "TakeDamage", 20f);
			float missing = Get<float>(resort, "MaxHealth") - Get<float>(resort, "Health");
			var facade = resort.transform.Find("Graphics/Building").GetComponent<SpriteRenderer>();
			foreach (var (guests, rooms, picture) in new[] { (8, 4, "SkiHotel"), (12, 6, "SkiGrandHotel") })
			{
				Assert.IsTrue((bool)Call(resort, "TryUpgrade", game));
				Assert.Less(Get<int>(resort, "GuestPlaces"), guests, "It is still being built");
				Assert.IsFalse((bool)Call(resort, "TryUpgrade", game), "One level at a time");
				Call(Get<object>(resort, "Work"), "End", true);
				Assert.AreEqual(guests, Get<int>(resort, "GuestPlaces"));
				Assert.AreEqual(rooms, Rooms(resort).Length);
				Assert.AreEqual(picture, facade.sprite.name);
				Assert.AreEqual(missing, Get<float>(resort, "MaxHealth") - Get<float>(resort, "Health"), 1e-3f);
				yield return null;
			}
			Assert.IsFalse((bool)Call(resort, "TryUpgrade", game), "There is no level above the grand hotel");

			foreach (var room in Rooms(resort))
				while (UpgradeAtOnce(room, game)) { }
			Assert.AreEqual(20, Get<int>(resort, "GuestPlaces"));
			Assert.AreEqual(8, Get<int>(resort, "Chairs"));
			Assert.IsTrue(Get<bool>(resort, "HasCabins"));

			var person = Resident();
			var mood = Get<object>(person, "mood");
			((Behaviour)mood).enabled = false;
			int before = Get<int>(mood, "Happiness");
			Send(person, resort);
			yield return null;
			yield return null;
			Time.timeScale = 6f;
			for (float end = Time.time + 120f; Time.time < end && Inside(resort).Contains(person.gameObject);)
				yield return null;
			Assert.AreEqual(before + 6, Get<int>(mood, "Happiness"));
		}

		static bool UpgradeAtOnce(object room, object game)
		{
			if (!(bool)Call(room, "TryUpgrade", game))
				return false;
			Call(room, "FinishWork");
			return true;
		}

		static object[] Rooms(Component resort) =>
			((IEnumerable)Get<object>(resort, "InteriorRooms")).Cast<object>().ToArray();

		[UnityTest]
		public IEnumerator ADesertLodgeGrowsAShadedLookout()
		{
			var surface = PlanetHost.Active.Planet.Surface;
			var profile = surface.Profile;
			var site = Enumerable.Range(0, profile.SampleCount)
				.Select(i => ArcRange.Centered((i + .5f) * profile.Spacing, 2.4f, profile.Circumference))
				.Where(range => profile.IsAll(range, s => s.Terrain == TerrainKind.Land))
				.First(range => surface.Row(SurfaceRow.Front).IsFree(range) && surface.Mountains.All(m => !m.Range.Overlaps(range)));
			Assert.IsTrue(surface.TryAddMountain(new MountainFeature(surface.Mountains.Count, site,
				SurfaceRow.Front, 2f, MountainLayout.PeakShare, 0, MountainKind.Desert)));
			Component resort = null;
			yield return OpenAt(site.Center, r => resort = r);
			Assert.AreEqual("Desert lodge", Get<string>(resort, "DisplayName"));
			var garden = resort.transform.Find("Garden");
			Assert.AreEqual("ResortCactus", garden.Find("Plant").GetComponent<SpriteRenderer>().sprite.name);
			Call(resort, "Rise");
			yield return null;
			var shade = garden.Find("Shelter").GetComponent<SpriteRenderer>();
			Assert.IsTrue(shade.enabled);
			Assert.AreEqual("DesertCanopy", shade.sprite.name);
			Call(resort, "Rise");
			yield return null;
			Assert.AreEqual("Desert grand hotel", Get<string>(resort, "DisplayName"));
			Assert.IsTrue(garden.Find("Summit flag").GetComponent<SpriteRenderer>().enabled);
		}

		[UnityTest]
		public IEnumerator OnAGreenMountain_TheLookoutGrowsWithTheResort()
		{
			Component resort = null;
			yield return OpenAt(MountainArc(snowy: false), r => resort = r);
			Assert.IsTrue(resort.GetComponent<PlanetOccupant>().OnMountain);
			Assert.AreEqual("Country house", Get<string>(resort, "DisplayName"));
			Assert.IsNull(resort.transform.Find("Slope/Chair"));
			Assert.IsNull(resort.transform.Find("Slope/Piste"));
			var garden = resort.transform.Find("Garden");
			Assert.IsTrue(garden.Find("Trail").GetComponent<SpriteRenderer>().sprite);
			var deck = garden.Find("Lookout");
			var shelter = garden.Find("Shelter").GetComponent<SpriteRenderer>();
			var flag = garden.Find("Summit flag").GetComponent<SpriteRenderer>();
			Assert.IsFalse(shelter.enabled);
			Assert.IsFalse(flag.enabled);
			var planet = PlanetHost.Active.Planet;
			var row = resort.GetComponent<RowDepthStyle>().Row;
			var mountain = planet.Surface.MountainAt(row, planet.Frame.ToCoord(resort.transform.position).Arc);
			var art = GameObject.Find(mountain.Id).GetComponentInChildren<SpriteRenderer>();
			foreach (var active in SurfaceRows.FrontToBack)
			{
				BuildRowSelection.Active.Select(active);
				yield return null;
				var summit = art.transform.TransformPoint(0f, art.sprite.bounds.max.y, 0f);
				Assert.Less(Vector2.Distance(summit, deck.TransformPoint(0, .15f, 0)), .005f);
			}
			for (int level = 2; level <= 3; level++)
			{
				Call(resort, "Rise");
				yield return null;
				Assert.IsTrue(shelter.enabled);
				Assert.AreEqual(level == 3, flag.enabled);
			}
		}

		[UnityTest]
		public IEnumerator OnGreenLand_GuestsSitByACampfire_ThatBurnsOnlyForThem()
		{
			Component resort = null;
			yield return OpenAt(MountainArc(snowy: false), r => resort = r);
			var garden = resort.transform.Find("Garden");
			Assert.AreEqual(4, garden.Cast<Transform>().Count(t => t.name == "Log"));
			Assert.IsNull(garden.Find("Sun chair"));
			var fire = garden.Find("Campfire").GetComponent<SpriteRenderer>();
			Assert.IsFalse(fire.enabled);

			Send(Resident(), resort);
			bool sat = false;
			Time.timeScale = 6f;
			for (float end = Time.time + 30f; Time.time < end && !sat;)
			{
				yield return null;
				var stick = garden.Find("Camper/Marshmallow");
				sat = stick != null && stick.gameObject.activeInHierarchy && stick.GetComponent<SpriteRenderer>().enabled;
			}
			Assert.IsTrue(sat, "Nobody sat down by the fire");
			Assert.IsTrue(fire.enabled);
			var camper = garden.Find("Camper");
			float peak = garden.Find("Lookout").localPosition.y + .15f;
			for (float end = Time.time + 16f; Time.time < end;)
			{
				yield return null;
				if (camper && camper.gameObject.activeInHierarchy && Mathf.Abs(camper.localPosition.y - peak) < .005f)
					yield break;
			}
			Assert.Fail("The guest never reached the lookout");
		}

		[UnityTest]
		public IEnumerator BesideTheSea_GuestsLieInTheSunAndSwim()
		{
			Component resort = null;
			yield return OpenAt(BeachArc(), r => resort = r);
			var facade = resort.transform.Find("Graphics/Building").GetComponent<SpriteRenderer>();
			Assert.AreEqual("BeachLodge", facade.sprite.name);
			Assert.AreEqual("Beach house", Get<string>(resort, "DisplayName"));
			Assert.IsNull(resort.transform.Find("Slope/Chair"));
			Assert.IsNull(resort.transform.Find("Foundation"));
			var beach = resort.transform.Find("Beach");
			Assert.AreEqual(4, beach.Cast<Transform>().Count(t => t.name == "Sun chair"));

			var person = Resident();
			Send(person, resort);
			yield return null;
			yield return null;
			Assert.IsTrue(Inside(resort).Contains(person.gameObject));
			var profile = PlanetHost.Active.Planet.Surface.Profile;
			bool lay = false, swam = false;
			Time.timeScale = 6f;
			for (float end = Time.time + 120f; Time.time < end && Inside(resort).Contains(person.gameObject);)
			{
				var bather = beach.Find("Bather");
				if (bather != null && bather.gameObject.activeSelf)
				{
					lay |= bather.localEulerAngles.z > 1f;
					swam |= profile.TerrainAt(PlanetHost.Active.Planet.Frame.ToCoord(bather.position).Arc) == TerrainKind.Water;
				}
				yield return null;
			}
			Assert.IsTrue(lay, "Nobody lay down");
			Assert.IsTrue(swam, "Nobody reached the sea");
			yield return null;
			yield return null;
			Assert.IsNull(beach.Find("Bather"));
		}

		[UnityTest]
		public IEnumerator AConstructionSiteOnTheBeach_HasNoStoneFoundation()
		{
			var builder = Object.FindAnyObjectByType(GameType("ConstructionHandler"));
			var planet = PlanetHost.Active.Planet;
			float arc = BeachArc();
			var row = planet.Placement.Check(PlanetFootprint.For(Prefab), arc).Row;
			Assert.IsTrue((bool)Call(builder, "TryPlaceConstructionSite", planet.Frame.ToWorld(new PlanetCoord(arc, 0f)), Prefab, (SurfaceRow?)row));
			var site = Object.FindObjectsByType(GameType("Buildings.Building_ConstructionSite")).Cast<Component>()
				.Single(s => Get<GameObject>(s, "buildingPrefab") == Prefab);
			Assert.IsNull(site.transform.Find("Foundation"));
			yield return null;
		}

		[UnityTest]
		public IEnumerator InEveryLayer_TheSandEndsAtTheWaterline()
		{
			Component resort = null;
			yield return OpenAt(BeachArc(), r => resort = r);
			var planet = PlanetHost.Active.Planet;
			float width = PlanetFootprint.For(Prefab).Width;
			var sand = resort.transform.Find("Beach/Ground").GetComponent<SpriteRenderer>();
			foreach (var active in SurfaceRows.FrontToBack)
			{
				BuildRowSelection.Active.Select(active);
				yield return null;
				yield return null;
				Assert.AreEqual(width, sand.sprite.bounds.size.x * sand.transform.lossyScale.x, 0.02f, $"Active row {active}");
			}
			Assert.AreNotEqual(0, Beaches.SeaSide(planet.Surface.Profile,
				ArcRange.Centered(planet.Frame.ToCoord(resort.transform.position).Arc, width, planet.Frame.Circumference)));
		}

		static float BeachArc()
		{
			var planet = PlanetHost.Active.Planet;
			var beach = planet.Placement.FindAnywhere(PlanetFootprint.For(Prefab), 0f,
				arc => SurfaceRows.FrontToBack.All(row => planet.Surface.MountainAt(row, arc) == null));
			Assert.IsTrue(beach.HasValue, "Main needs a free beach");
			return beach.Value.Range.Center;
		}

		static IEnumerator Open(Action<Component> ready) =>
			OpenAt(MountainArc(snowy: true), ready);

		static float MountainArc(bool snowy) =>
			PlanetHost.Active.Planet.Surface.Mountains.First(m => m.IsSnowy == snowy).Range.Center;

		static IEnumerator OpenAt(float arc, Action<Component> ready)
		{
			var position = PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(arc, 0f));
			var resort = Object.Instantiate(Prefab, position, Quaternion.identity).GetComponent("Resort");
			yield return null;
			yield return null;
			Assert.IsTrue(Get<bool>(resort, "Open"));
			ready(resort);
		}

		static Component Resident() => Object.FindObjectsByType(GameType("Citizens.Citizen_Civilian")).Cast<Component>()
			.First(p => p.GetType() == GameType("Citizens.Citizen_Civilian"));

		static void Send(Component person, Component resort)
		{
			if (Get<object>(person, "CurrentAction") is { } current)
				Call(current, "StopAction");
			person.transform.position = resort.transform.position;
			var visit = Activator.CreateInstance(GameType("Citizens.Actions.ResortVisit"), person, resort);
			person.GetType().GetField("CurrentAction").SetValue(person, visit);
		}

		static GameObject[] Inside(Component resort) => ((IEnumerable)Get<object>(resort, "PeopleInside")).Cast<GameObject>().ToArray();
		static Type GameType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
		static T Get<T>(object target, string name) => (T)(target.GetType().GetProperty(name, Members)?.GetValue(target)
			?? target.GetType().GetField(name, Members)?.GetValue(target));
		static object Call(object target, string name, params object[] arguments) =>
			target.GetType().GetMethod(name, Members, null, arguments.Select(a => a.GetType()).ToArray(), null) is { } exact
				? exact.Invoke(target, arguments)
				: target.GetType().GetMethod(name, Members).Invoke(target, arguments);
	}
}
#endif
