#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	/// <summary>Saves a town, opens it in a fresh scene and looks whether it is still the same.</summary>
	public class CitySavingTests : TownTest
	{
		static string Folder => Path.Combine(Application.temporaryCachePath, "city-saving-tests");

		static object NewFile()
		{
			Directory.CreateDirectory(Folder);
			return Make("Saving.CityFile", Path.Combine(Folder, "city.json"));
		}

		[TearDown]
		public void ForgetFile()
		{
			Call(GameType("Saving.CitySaver"), "Stop", "the test is over");
			StaffingOffDuringTests.Switch(false);
			UseFile(null);
			if (Directory.Exists(Folder))
				Directory.Delete(Folder, true);
		}

		static void UseFile(object file) => GameType("Saving.SaveLocation").GetProperty("Trial").SetValue(null, file);

		object Collect() => Call(Make("Saving.CityArchive", Game), "Collect");

		IEnumerator SaveAndOpen(System.Action<object> change = null)
		{
			var city = Collect();
			change?.Invoke(city);
			var file = NewFile();
			Call(file, "Write", city);
			UseFile(file);
			yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
			yield return Until(() => !Get<bool>(GameType("Saving.CitySaver"), "IsLoading"), 60);
			Game = (Component)Object.FindAnyObjectByType(GameType("GameHandler"));
		}

		Component Reopened(string prefab) => Object.FindObjectsByType(GameType("Buildings.Building")).Cast<Component>()
			.Single(building => building.name.StartsWith(prefab));

		[UnityTest]
		public IEnumerator AResidentFinishesTheSameSentenceAfterReopening([Values] bool clearDen)
		{
			yield return Build(Police, Middle(Here) + 1.5f);
			Component suspect = null;
			yield return Outside(Middle(Here) + 1, person => suspect = person);
			Call(GameType("Buildings.CriminalHideout"), "Establish", Home, 0);
			if (clearDen)
				Assert.IsNotNull(Call(GameType("Buildings.CriminalHideout"), "LuckyBreak"));
			Assert.IsTrue((bool)Call(suspect, "TryCommitCrime"));
			Call(GameType("Citizens.Actions.ResidentOffence"), "ResumeChase", suspect);
			var cells = Get<object>(Made, "Guests");
			yield return Until(() => (float)Call(cells, "TimeLeft", suspect) > 0, 60);
			Call(cells, "Tick", 10f);
			yield return SaveAndOpen();
			cells = Get<object>(Reopened(Police), "Guests");
			suspect = People("Citizen_Civilian").Single(person => StatusOf(person) == "Arrested");
			float left = (float)Call(cells, "TimeLeft", suspect);
			Assert.That(left, Is.GreaterThan(0f).And.LessThanOrEqualTo(20f));
			Call(cells, "Tick", left + 1f);
			Assert.IsTrue(suspect != null && !Get<bool>(suspect, "inBuilding"));
			Assert.AreEqual(clearDen, Get<object>(suspect, "Crime") == null);
			Assert.IsFalse((bool)Call(suspect, "TryCommitCrime"));
		}

		[UnityTest]
		public IEnumerator AProtectedRobberLeavesJailWithoutAnotherCharge()
		{
			yield return Build(Police, Middle(Here) + 1.5f);
			Call(GameType("Buildings.CriminalHideout"), "Establish", Home, 0);
			var prisoner = (Component)Call(Home, "SpawnRobber");
			Assert.IsTrue((bool)Call(prisoner, "TryCommitCrime"));
			Set(Stats(prisoner), "CurrentStatus", System.Enum.Parse(GameType("Citizens.Status"), "Arrested"));
			Call(Get<object>(Made, "Guests"), "Admit", prisoner);
			yield return SaveAndOpen();
			prisoner = People("Citizen_Criminal_Robber").Single();
			Assert.AreEqual("Arrested", StatusOf(prisoner));
			Call(Get<object>(Reopened(Police), "Guests"), "Tick", 31f);
			yield return null;
			Assert.IsTrue(prisoner != null);
			Assert.AreEqual("Alive", StatusOf(prisoner));
			Assert.IsNull(ActionOf(prisoner));
			Assert.IsFalse(Get<bool>(Get<object>(prisoner, "Offences"), "Ready"));
		}

		[UnityTest]
		public IEnumerator ReopeningKeepsTheDenItsResidentsAndAnIndependentOffender()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 60);
			Call(GameType("Buildings.CriminalHideout"), "Establish", Home, 0);
			var arriving = Call(Home, "SpawnRobber");
			Assert.IsTrue((bool)Call(arriving, "TryCommitCrime"));
			Call(arriving, "LayLow");
			yield return SaveAndOpen();
			var robber = People("Citizen_Criminal_Robber").Single();
			Assert.Greater(Get<float>(robber, "Rest"), 0);
			Assert.IsTrue(Get<bool>(robber, "Protected"));
			Assert.IsFalse((bool)Call(robber, "TryCommitCrime"));
			var resident = People("Citizen_Civilian").First();
			var crime = Get<object>(resident, "Crime");
			Call(crime, "Serve", resident);
			Assert.IsTrue(Get<bool>(crime, "Robber"));
		}

		[UnityTest]
		public IEnumerator TheSavedTownReplacesTheStartingTown()
		{
			var peaks = Peaks();
			yield return Build("Building_Small_Bank", Middle(Here) + 1.5f);
			int buildings = Object.FindObjectsByType(GameType("Buildings.Building")).Length;
			float arc = ArcOf(Home);
			yield return SaveAndOpen();
			yield return null;
			Assert.AreEqual(buildings, Object.FindObjectsByType(GameType("Buildings.Building")).Length);
			Assert.AreEqual(arc, ArcOf(Reopened(Get<GameObject[]>(Game, "SmallHouses")[0].name)), .01f);
			Assert.IsNull(PlanetHost.Active.ClimateSeed);
			CollectionAssert.AreEqual(peaks, Peaks());
		}

		static (float, SurfaceRow, MountainKind)[] Peaks() => PlanetHost.Active.Planet.Surface.Mountains
			.Select(m => (m.Range.Center, m.Row, m.Climate)).ToArray();

		[UnityTest]
		public IEnumerator ReopeningKeepsTheRolledLandscape()
		{
			PlanetHost.Active.ClimateSeed = 873;
			yield return SaveAndOpen();
			Assert.AreEqual(873, PlanetHost.Active.ClimateSeed);
			var peaks = Peaks();
			yield return SaveAndOpen();
			Assert.AreEqual(873, PlanetHost.Active.ClimateSeed);
			CollectionAssert.AreEqual(peaks, Peaks());
		}

		[UnityTest]
		public IEnumerator HeroInterventionsStaySpentAcrossCostumeChangesAndReopening()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 60);
			Component identity = (Component)Call(GameType("HeroIdentity"), "Assign", People("Citizen_Civilian").First(), true);
			void Rescue(Component house)
			{
				Assert.IsTrue((bool)Call(house, "TryStartFire"));
				Assert.IsTrue(Get<bool>(identity, "Called"));
				Call(identity, "Change");
				var hero = Get<Component>(identity, "Avatar");
				hero.transform.position = Get<SpriteRenderer>(house, "Facade").bounds.center;
				Call(Get<object>(hero, "intercept"), "Pursue", hero);
				Assert.IsFalse(Get<bool>(house, "IsOnFire"));
				Call(identity, "Return");
			}
			Rescue(Home);
			yield return SaveAndOpen();
			identity = (Component)Object.FindObjectsByType(GameType("HeroIdentity")).Single();
			var home = Get<Component>(Get<Component>(identity, "resident"), "HomeBuilding");
			Rescue(home);
			Rescue(home);
			Assert.IsTrue((bool)Call(home, "TryStartFire"));
			Assert.IsFalse(Get<bool>(identity, "Called"));
			Call(home, "StopFire");
		}

		[UnityTest]
		public IEnumerator TheHeroKeepsTheirDiscoveredIdentity()
		{
			yield return StreetOfHomes();
			var person = People("Citizen_Civilian").First();
			var role = Call(GameType("HeroIdentity"), "Assign", person, true);
			var title = Get<string>(role, "Title");
			yield return SaveAndOpen();
			var loaded = Object.FindObjectsByType(GameType("HeroIdentity")).Single();
			Assert.AreEqual(title, Get<string>(loaded, "Title"));
			Assert.IsTrue(Get<bool>(loaded, "Known"));
		}

		[UnityTest]
		public IEnumerator AReturningSaucerKeepsItsFourGuestsAndFlightPosition()
		{
			yield return Build("AlienShip", Middle(Here) + 2f);
			float offshore = Shores(Here)[1] + .11f;
			Call(Get<object>(Made, "Flight"), "FlyTo", offshore);
			yield return SaveAndOpen();
			var ship = Reopened("AlienShip");
			Assert.Less(ArcRange.Distance(offshore, ArcOf(ship), Frame.Circumference), 2f);
			yield return null;
			Assert.IsFalse(Get<bool>(ship, "Hostile"));
			Assert.AreEqual(4, People("Citizen_Guest").Count(guest => guest.name.StartsWith("Alien_") && Get<bool>(guest, "inBuilding")));
			Assert.AreEqual(4, Get<IList>(ship, "PeopleInside").Count);
		}

		[UnityTest]
		public IEnumerator AResidentTakenJustBeforeSavingDoesNotReturn()
		{
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			yield return Until(() => person.transform.GetChild(0).gameObject.activeInHierarchy, 10);
			Assert.IsTrue((bool)Call(GameType("BuildingArrival"), "TryArrive", Get<object>(GameType("ArrivalGroup"), "Raid")));
			yield return null;
			var ship = Reopened("Raider");
			Put(person, ArcOf(ship));
			int before = People("Citizen_Civilian").Length;
			var raid = Get<object>(ship, "raid");
			Call(raid, "Advance", 10f);
			Assert.IsTrue(Get<bool>(raid, "Tractor"));
			yield return SaveAndOpen();
			yield return null;
			Assert.AreEqual(before - 1, People("Citizen_Civilian").Length);
			Assert.AreEqual(1, Get<int>(Get<object>(Reopened("Raider"), "raid"), "shots"));
			Assert.IsFalse(People("Citizen_Guest").Any(guest => guest.name.StartsWith("Alien_")));
		}

		[UnityTest]
		public IEnumerator WhatWaitsAndWhatOverlaps_ComesBack()
		{
			Call(Get<object>(Game, "Reserve"), "Add", "Zoo", 2);
			yield return StreetOfHomes();
			FullPlanet.Fill();
			Assert.IsTrue((bool)Call(GameType("BuildingArrival"), "TryArrive", GameType("ArrivalGroup").GetField("Circus", Members).GetValue(null)));
			var before = Reopened("Circus").GetComponent<PocketPlanet.Planet.PlanetOccupant>().Placement.Value;
			Assert.IsTrue(before.Overlaps);
			yield return SaveAndOpen();
			yield return null;
			Assert.AreEqual(2, (int)Call(Get<object>(Game, "Reserve"), "CountOf", "Zoo"));
			var after = Reopened("Circus").GetComponent<PocketPlanet.Planet.PlanetOccupant>().Placement.Value;
			Assert.IsTrue(after.Overlaps);
			Assert.AreEqual(before.Row, after.Row);
			Assert.AreEqual(before.Range.Start, after.Range.Start, .001f);
		}

		[UnityTest]
		public IEnumerator ABusinessStaysSoldOrAbandoned()
		{
			yield return Build("Office", ArcOf(Home) + 2f);
			Call(Get<object>(Made, "Sale"), "TrySell");
			yield return Build("Factory", Middle(There));
			Assert.IsTrue((bool)Call(Made, "TryAbandon"));
			yield return SaveAndOpen();
			yield return null;
			var left = Get<object>(Get<object>(Reopened("Office"), "Sale"), "untilDecline");
			Assert.That(left, Is.Not.Null.And.LessThan(120f).And.GreaterThan(60f));
			Assert.IsTrue(Get<bool>(Reopened("Factory"), "IsAbandoned"));
		}

		[UnityTest]
		public IEnumerator ABuildingKeepsItsRoomsHealthAndWealth()
		{
			foreach (var room in Get<IEnumerable>(Home, "InteriorRooms"))
				Call(room, "RaiseTo", 3);
			Call(Home, "TakeDamage", 20f);
			Call(Get<object>(Home, "Wealth"), "Set", 14f);
			float health = Get<float>(Home, "Health");
			float most = Get<float>(Home, "MaxHealth");
			float wealth = Get<float>(Get<object>(Home, "Wealth"), "Value");
			yield return SaveAndOpen();
			var home = Reopened(Get<GameObject[]>(Game, "SmallHouses")[0].name);
			Assert.AreEqual(health, Get<float>(home, "Health"), .01f);
			Assert.AreEqual(most, Get<float>(home, "MaxHealth"), .01f);
			Assert.AreEqual(wealth, Get<float>(Get<object>(home, "Wealth"), "Value"), 2f);
			foreach (var room in Get<IEnumerable>(home, "InteriorRooms"))
				Assert.AreEqual(3, Get<int>(room, "Level"));
		}

		[UnityTest]
		public IEnumerator TheSameResidentsStillLiveThere()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30);
			var names = People("Citizen_Civilian").Select(person => person.name).OrderBy(name => name).ToArray();
			yield return SaveAndOpen();
			var people = People("Citizen_Civilian");
			CollectionAssert.AreEqual(names, people.Select(person => person.name).OrderBy(name => name).ToArray());
			Assert.IsTrue(people.All(person => Get<Component>(person, "HomeBuilding") != null));
			yield return Until(() => Time.timeSinceLevelLoad > 5f, 30);
			Assert.AreEqual(names.Length, People("Citizen_Civilian").Length, "Another family moved in");
		}

		[UnityTest]
		public IEnumerator WhatThePlayerPickedForARoomIsKept_AndBringsNobodyNew()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30);
			Set(Game, "gamePoints", 5);
			Call(Get<object>(Home, "Rooms"), "GrowTo", 4);
			var kitchen = Get<IEnumerable>(Get<object>(Home, "Rooms"), "All").Cast<object>().ElementAt(3);
			PickForOldHome(kitchen);
			Call(kitchen, "FinishWork");
			yield return Until(() => People("Citizen_Civilian").Length == 2, 30, "Nobody moved in");
			var leaving = People("Citizen_Civilian")[0];
			Get<IList>(Home, "Inhabitants").Remove(leaving.gameObject);
			Object.Destroy(leaving.gameObject);
			yield return null;
			PickForOldHome(kitchen);
			yield return SaveAndOpen();
			yield return Until(() => Time.timeSinceLevelLoad > 3f, 30);
			Assert.AreEqual(1, People("Citizen_Civilian").Length, "Somebody moved in because of loading");
			var home = Reopened(Get<GameObject[]>(Game, "SmallHouses")[0].name);
			kitchen = Get<IEnumerable>(Get<object>(home, "Rooms"), "All").Cast<object>().ElementAt(3);
			Call(kitchen, "FinishWork");
			Assert.AreEqual(2, Get<int>(kitchen, "Places"));
			Assert.AreEqual(0, Get<int>(kitchen, "Bonus"));
		}

		void PickForOldHome(object kitchen)
		{
			var mode = GameType("GodMode").GetProperty("Enabled", Members);
			var previous = mode.GetValue(null);
			try
			{
				mode.SetValue(null, true);
				Assert.IsTrue(Pick(kitchen, "People"));
			}
			finally
			{
				mode.SetValue(null, previous);
			}
		}

		bool Pick(object room, string pick)
		{
			var type = GameType("Buildings.RoomPick");
			return (bool)room.GetType().GetMethod("TryUpgrade", new[] { GameType("GameHandler"), type }).Invoke(room, new[] { Game, System.Enum.Parse(type, pick) });
		}

		[UnityTest]
		public IEnumerator TheChoicesAboutWorkAreKept()
		{
			StaffingOffDuringTests.Switch(true);
			MovePlantsOutOfReach();
			yield return Build(Shop, Middle(Here) + 2);
			var shop = Made;
			yield return Build("Building_Normal_Store_Hardware", Middle(Here) - 2);
			var closed = Made;
			yield return Until(() => People("Citizen_Civilian").Length > 0 && Get<object>(closed, "Staff") != null && Get<object>(shop, "Staff") != null, 30);
			Call(FirstPost(shop), "TryKeep", People("Citizen_Civilian")[0]);
			Call(FirstPost(closed), "SetRule", System.Enum.Parse(GameType("Citizens.Jobs.SlotRule"), "Closed"));
			Call(FirstPost(shop), "SetRule", System.Enum.Parse(GameType("Citizens.Jobs.SlotRule"), "Last"));
			yield return SaveAndOpen();
			Assert.AreEqual("Last", Get<object>(FirstPost(Reopened(Shop)), "Rule").ToString());
			Assert.AreSame(FirstPost(Reopened(Shop)), Get<object>(People("Citizen_Civilian")[0], "KeptAt"));
			Assert.AreEqual("Closed", Get<object>(FirstPost(Reopened("Building_Normal_Store_Hardware")), "Rule").ToString());
		}

		[UnityTest]
		public IEnumerator TheLastWorkplaceIsKept()
		{
			yield return Build(Shop, Middle(Here) + 2);
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30);
			var person = People("Citizen_Civilian")[0];
			person.GetType().GetProperty("LastWorkplace", Members).SetValue(person, Made);
			yield return SaveAndOpen();
			Assert.AreSame(Reopened(Shop), Get<Component>(People("Citizen_Civilian")[0], "LastWorkplace"));
		}

		static object FirstPost(Component place) => Get<IEnumerable>(Get<object>(place, "Staff"), "Posts").Cast<object>().First();

		[UnityTest]
		public IEnumerator AHouseUpgradeContinuesWithItsResidentsAtHome()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30);
			var names = People("Citizen_Civilian").Select(person => person.name).OrderBy(name => name).ToArray();
			Assert.IsTrue((bool)Call(Get<object>(Game, "ConstructionHandler"), "UpgradeSelectedBuilding", Home, Get<GameObject[]>(Game, "MediumHouses")[0]));
			Set(Get<object>(Home, "Work"), "worked", 20f);
			yield return SaveAndOpen();
			CollectionAssert.AreEqual(names, People("Citizen_Civilian").Select(person => person.name).OrderBy(name => name).ToArray());
			var home = Get<Component>(People("Citizen_Civilian")[0], "HomeBuilding");
			Assert.IsNotNull(home);
			Assert.Greater(Get<float>(Get<object>(home, "Work"), "Progress"), .3f);
			FinishWork(home);
			yield return null;
			yield return null;
			yield return SaveAndOpen();
			home = Get<Component>(People("Citizen_Civilian")[0], "HomeBuilding");
			Assert.AreEqual("Medium", Get<object>(home, "buildingSize").ToString());
			CollectionAssert.IsSubsetOf(names, People("Citizen_Civilian").Select(person => person.name).ToArray());
		}

		[UnityTest]
		public IEnumerator AMoveContinuesToTheSamePlot()
		{
			var validator = PlanetHost.Active.Planet.Placement;
			var footprint = (Footprint)Call(GameType("Buildings.MoveRules"), "FootprintOf", Home);
			float old = ArcOf(Home);
			var plot = validator.FindAnywhere(footprint, old + 4f).Value;
			Call(Game, "AddGamePoints", 10);
			Assert.IsTrue((bool)Call(Home, "TryMove", plot, Game));
			Set(Get<object>(Home, "Move"), "worked", 10f);
			yield return SaveAndOpen();
			var home = Reopened(Get<GameObject[]>(Game, "SmallHouses")[0].name);
			Assert.AreEqual(old, ArcOf(home), .01f);
			Assert.Greater(Get<float>(Get<object>(home, "Move"), "Progress"), .4f);
			Assert.IsFalse(PlanetHost.Active.Planet.Placement.Check(footprint, plot.Range.Center, plot.Row).IsValid, "The plot was given away");
			FinishWork(home);
			yield return Until(() => Get<object>(home, "Move") == null, 5);
			Assert.AreEqual(plot.Range.Center, ArcOf(home), .01f);
		}

		[UnityTest]
		public IEnumerator AResortUpgradeContinues()
		{
			yield return Place(Resources.Load<GameObject>("Buildings/Landmarks/Resort"), Middle(Here) + 2);
			Call(Game, "AddGamePoints", 100);
			Assert.IsTrue((bool)Call(Made, "TryUpgrade", Game));
			int guests = Get<int>(Made, "GuestPlaces");
			Set(Get<object>(Made, "Work"), "worked", 30f);
			yield return SaveAndOpen();
			var resort = Reopened("Resort");
			Assert.AreEqual(guests, Get<int>(resort, "GuestPlaces"));
			Assert.Greater(Get<float>(Get<object>(resort, "Work"), "Progress"), .4f);
			FinishWork(resort);
			yield return null;
			yield return null;
			Assert.Greater(Get<int>(resort, "GuestPlaces"), guests);
		}

		[UnityTest]
		public IEnumerator ASiloUpgradeContinuesWithItsMissiles()
		{
			yield return Place(Resources.Load<GameObject>("Buildings/Special/Special_Building_Missile_Silo"), Middle(Here) + 2);
			Call(Game, "AddGamePoints", 100);
			Assert.IsTrue((bool)Call(Made, "TryInstall", SiloPart.Missiles, Game));
			FinishWork(Made);
			yield return null;
			yield return null;
			Assert.IsTrue((bool)Call(Made, "TryUpgradeCore", Game));
			Set(Get<object>(Made, "Work"), "worked", 45f);
			Get<MissileStock>(Made, "Missiles").Restore(3);
			yield return SaveAndOpen();
			var silo = Reopened("Special_Building_Missile_Silo");
			Assert.AreEqual(3, Get<MissileStock>(silo, "Missiles").Count);
			Assert.IsFalse(Get<SiloSlots>(silo, "Slots").IsExpanded);
			Assert.Greater(Get<float>(Get<object>(silo, "Work"), "Progress"), .4f);
			FinishWork(silo);
			yield return null;
			yield return null;
			Assert.IsTrue(Get<SiloSlots>(silo, "Slots").IsExpanded);
			Assert.AreEqual(3, Get<MissileStock>(silo, "Missiles").Count);
		}

		[UnityTest]
		public IEnumerator AShopKeepsItsTypeAndEverythingItHasBeen()
		{
			yield return Build("Shop_Wide", Middle(Here) + 1.5f);
			foreach (string type in new[] { "Market", "Supermarket", "Barber" })
			{
				Call(Game, "AddGamePoints", 100);
				Assert.IsTrue((bool)Call(Made, "TryUpgrade", ShopTypeNamed(type), Game), type);
				FinishWork(Made);
				yield return Until(() => Get<string>(Made, "DisplayName") == type, 30);
			}
			yield return SaveAndOpen();
			var shop = Reopened("Shop_Wide");
			Assert.AreEqual("Barber", Get<string>(shop, "DisplayName"));
			Assert.AreEqual(4, Get<IEnumerable>(shop, "InteriorRooms").Cast<object>().Count());
			Assert.AreEqual(1, Call(shop, "PriceOf", ShopTypeNamed("Supermarket")));
			Assert.IsTrue(Get<bool>(shop, "CanLoseLevel"));
		}

		[UnityTest]
		public IEnumerator AShopKeepsItsStockAndRoomPicks()
		{
			yield return Build("Shop_Wide", Middle(Here) + 1.5f);
			var pick = System.Enum.Parse(GameType("Buildings.RoomPick"), "Workers");
			var room = Get<IEnumerable>(Made, "InteriorRooms").Cast<object>().First();
			for (int i = 0; i < 2; i++)
			{
				Call(Game, "AddGamePoints", 1);
				room.GetType().GetMethod("TryUpgrade", new[] { GameType("GameHandler"), pick.GetType() }).Invoke(room, new[] { Game, pick });
				Call(room, "FinishWork");
			}
			Set(Get<object>(Made, "Stock"), "<Count>k__BackingField", 4);
			yield return SaveAndOpen();
			var shop = Reopened("Shop_Wide");
			Assert.AreEqual(3, Get<int>(shop, "Posts"));
			Assert.AreEqual(4, Get<int>(Get<object>(shop, "Stock"), "Count"), 1);
		}

		// As it was written before shops could change type for ever.
		[UnityTest]
		public IEnumerator AShopFromAnOlderSaveOpensAsWhatItWas()
		{
			yield return Build(Shop, Middle(Here) + 1.5f);
			yield return SaveAndOpen(city =>
			{
				var records = Get<IList>(Call(city, "Find", "Buildings"), "records").Cast<object>();
				var record = records.Single(one => (string)Call(one, "Text", "prefab", null) == Shop);
				var entries = Get<IList>(record, "entries");
				for (int i = entries.Count - 1; i >= 0; i--)
					if (Get<string>(entries[i], "name").StartsWith("shopType"))
						entries.RemoveAt(i);
				Call(record, "Set", "branch", "/Dealership/Auto mall");
				Call(record, "Set", "rooms", "2 3");
				Call(record, "Set", "roomPicks", "");
				Call(record, "Set", "extraHealth", "50");
			});
			var shop = Reopened(Shop);
			Assert.AreEqual("Auto mall", Get<string>(shop, "DisplayName"));
			Assert.AreEqual("Food, Cars", Get<object>(shop, "Products").ToString(), "It keeps its doughnut counter");
			CollectionAssert.AreEqual(new[] { 2, 3 }, Get<IEnumerable>(shop, "InteriorRooms").Cast<object>().Take(2).Select(room => Get<int>(room, "Level")).ToArray());
			Assert.AreEqual(1, Get<int>(shop, "VisitorHappiness"), "The counter makes customers happier");
			Assert.AreEqual(20, Get<int>(shop, "StockLimit"), "The stockroom holds more");
			Assert.AreEqual(Get<float>(shop, "plainMaxHealth"), Get<float>(shop, "MaxHealth"));
			Assert.AreEqual(1, Call(shop, "PriceOf", ShopTypeNamed("Dealership")));
		}

		static object ShopTypeNamed(string name) => Call(GameType("Buildings.ShopType"), "Named", name);

		[UnityTest]
		public IEnumerator BunkersStayFurnishedAndConnected()
		{
			var city = Get<object>(GameType("PlanetDistricts"), "Current");
			var kind = Prefab("Bunker").GetComponent(GameType("BuriedBuilding"));
			var first = Call(city, "Dig", kind, Middle(Here));
			var second = Call(city, "Dig", kind, Middle(Here) + 3f);
			Assert.IsNotNull(first);
			Assert.IsNotNull(second);
			Set(first, "<Bunks>k__BackingField", 2);
			Assert.IsTrue((bool)Call(District("Network"), "Link", first, second));
			yield return SaveAndOpen();
			var shelters = Get<IEnumerable>(District("Network"), "Shelters").Cast<object>().ToArray();
			Assert.AreEqual(2, shelters.Length);
			Assert.AreEqual(1, shelters.Count(shelter => Get<int>(shelter, "Bunks") == 2));
			Assert.AreEqual(1, Get<IEnumerable>(District("Network"), "Passages").Cast<object>().Count());
		}

		[UnityTest]
		public IEnumerator WorkUndergroundContinuesWhereItWas()
		{
			var city = Get<object>(GameType("PlanetDistricts"), "Current");
			var kind = Prefab("Vault").GetComponent(GameType("BuriedBuilding"));
			Call(Call(city, "Dig", kind, Middle(Here)), "BeginConstruction", .4f);
			Assert.IsNotNull(Call(city, "Dig", kind, Middle(Here) + 3f));
			yield return SaveAndOpen();
			var vaults = Get<IEnumerable>(District("Vaults"), "All").Cast<object>().ToArray();
			Assert.AreEqual(2, vaults.Length);
			var unfinished = vaults.Single(vault => Get<bool>(vault, "IsUnderConstruction"));
			Assert.AreEqual(.4f, Get<float>(unfinished, "Progress"), .15f);
		}

		[UnityTest]
		public IEnumerator ABuildingSiteContinuesWhereItStood()
		{
			var prefab = Get<GameObject[]>(Game, "SmallHouses")[1];
			Assert.IsTrue((bool)Call(Get<object>(Game, "ConstructionHandler"), "TryBuildAtRandom", prefab));
			var site = (Component)Object.FindAnyObjectByType(GameType("Buildings.Building_ConstructionSite"));
			Set(site, "BuildingProgress", 40f);
			yield return SaveAndOpen();
			site = (Component)Object.FindAnyObjectByType(GameType("Buildings.Building_ConstructionSite"));
			Assert.IsNotNull(site);
			Assert.AreEqual(40f, Get<float>(site, "BuildingProgress"), 15f);
			Assert.AreEqual(prefab, Get<GameObject>(site, "buildingPrefab"));
		}

		Vector2 OnTheSea => Frame.ToWorld(new PlanetCoord(ArcRange.Wrap(Shores(Here)[1] + 2f, Frame.Circumference), 0f));

		// The next random look is another one, so a look that was not saved is noticed.
		static void MakeOtherLookNext(string saved) => GameType("Buildings.BridgeKinds").GetField("upcoming", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)
			.SetValue(null, System.Enum.Parse(GameType("Buildings.BridgeKind"), saved == "Arch" ? "Beam" : "Arch"));

		[UnityTest]
		public IEnumerator ABridgeKeepsItsLookAndWalkway([Values("Beam", "Arch", "Suspension")] string look, [Values] bool walkway)
		{
			var bridge = Object.Instantiate(Prefab("Bridge"), OnTheSea, Quaternion.identity).GetComponent(GameType("Buildings.Building"));
			var upgrades = GameType("Buildings.BridgeUpgrade");
			Call(bridge, "Apply", Call(upgrades, "To", System.Enum.Parse(GameType("Buildings.BridgeKind"), look)));
			if (walkway)
				Call(bridge, "Apply", Get<object>(upgrades, "Walkway"));
			yield return null;
			yield return null;
			MakeOtherLookNext(look);
			yield return SaveAndOpen();
			yield return null;
			bridge = Reopened("Bridge");
			Assert.AreEqual(look, Get<object>(bridge, "Kind").ToString());
			Assert.AreEqual(walkway, Get<bool>(bridge, "HasWalkway"));
		}

		[UnityTest]
		public IEnumerator ABrokenBridgeIsStillBrokenAndCanBeRepaired()
		{
			var bridge = Object.Instantiate(Prefab("Bridge"), OnTheSea, Quaternion.identity).GetComponent(GameType("Buildings.Building"));
			yield return null;
			yield return null;
			Call(bridge, "TakeDamage", 1000f);
			yield return SaveAndOpen();
			yield return null;
			bridge = Reopened("Bridge");
			Assert.IsTrue(Get<bool>(bridge, "IsBroken"));
			Assert.IsTrue(Get<LandMap>(GameType("Citizens.Reach"), "Roads").IsSea(ArcOf(bridge)));
			Assert.IsFalse(Get<bool>(bridge, "IsOperational"));
			Assert.IsTrue(Get<bool>(bridge, "NeedsRepair"));
		}

		[UnityTest]
		public IEnumerator ABridgeSiteKeepsItsLook()
		{
			Assert.IsTrue((bool)Call(Get<object>(Game, "ConstructionHandler"), "TryPlaceConstructionSite", OnTheSea, Prefab("Bridge"), null));
			yield return null;
			yield return null;
			string Look() => Get<object>(((Component)Object.FindAnyObjectByType(GameType("Buildings.BridgeSite"))), "Kind").ToString();
			string look = Look();
			MakeOtherLookNext(look);
			yield return SaveAndOpen();
			yield return null;
			Assert.AreEqual(look, Look());
		}

		[UnityTest]
		public IEnumerator UnlimitedFundsAreNotSaved()
		{
			int own = Get<int>(Game, "gamePoints");
			Call(Game, "SetUnlimitedFunds", true);
			yield return SaveAndOpen();
			Assert.AreEqual(own, Get<int>(Game, "gamePoints"));
		}

		[UnityTest]
		public IEnumerator AnUnknownBuildingDoesNotStopTheRest()
		{
			LogAssert.ignoreFailingMessages = true;
			yield return SaveAndOpen(city =>
			{
				var section = Call(city, "Find", "Buildings");
				Call(Call(section, "AddRecord"), "Set", "prefab", "No such building");
			});
			LogAssert.ignoreFailingMessages = false;
			Assert.IsNotNull(Reopened(Get<GameObject[]>(Game, "SmallHouses")[0].name));
			Assert.IsTrue(File.Exists(Path.Combine(Folder, "city.json.failed")), "The city as it was is kept");
		}

		[UnityTest]
		public IEnumerator TwoBuildingsOnOnePlotBothFindLand()
		{
			yield return Build("Building_Small_Bank", Middle(Here) + 1.5f);
			int buildings = Object.FindObjectsByType(GameType("Buildings.Building")).Length;
			yield return SaveAndOpen(city =>
			{
				var records = Get<IList>(Call(city, "Find", "Buildings"), "records");
				records.Add(records[records.Count - 1]);
			});
			yield return null;
			Assert.AreEqual(buildings + 1, Object.FindObjectsByType(GameType("Buildings.Building")).Length);
		}
	}
}
#endif
