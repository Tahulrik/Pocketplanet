#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class ShopProgressionTests
	{
		const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
		Component game;
		Component menu;
		Component shop;
		Component days;

		[UnitySetUp]
		public IEnumerator StartTown()
		{
			yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
				new LoadSceneParameters(LoadSceneMode.Single));
			yield return null;
			yield return null;
			game = Find("GameHandler");
			menu = Find("ArcMenuView");
			days = Find("BankEventHandler");
			shop = Find("Building_Normal_Service_Store");
			if (Get<bool>(shop, "IsAbandoned"))
			{
				shop = Object.Instantiate(Resources.Load<GameObject>("Buildings/Special/Building_Normal_Store_Hardware"))
					.GetComponent("Building_Normal_Service_Store");
				yield return null;
			}
			Finish(shop);
			while (Get<string>(shop, "DisplayName") != "Hardware")
				Assert.IsTrue((bool)Call(shop, "TryDemote"));
			ForgetChoices(shop);
			Call(game, "AddGamePoints", 400);
		}

		[UnityTest]
		public IEnumerator EveryNormalShopCanChangeTradeOnce()
		{
			var trades = new[]
			{
				(prefab: "Donut", label: "Doughnuts", art: "Bakery", goods: "Food"),
				(prefab: "Hardware", label: "Tool shop", art: "Hardware", goods: "Construction"),
				(prefab: "Barber", label: "Barber", art: "Barber", goods: "Haircuts"),
				(prefab: "Electric", label: "Electronics", art: "Electric", goods: "Electronics")
			};
			Call(game, "AddGamePoints", 20);
			foreach (var start in trades)
			{
				var prefab = Resources.Load<GameObject>("Buildings/Special/Building_Normal_Store_" + start.prefab);
				var store = Object.Instantiate(prefab).GetComponent("Building_Normal_Service_Store");
				yield return null;
				var facade = Get<SpriteRenderer>(store, "Facade");
				var width = facade.sprite.bounds.size.x;
				var choices = Choices(store);
				Assert.AreEqual(5, choices.Length);
				Assert.False(choices.Contains(start.label));
				foreach (var next in trades.Where(t => t.prefab != start.prefab))
				{
					Upgrade(store, next.label);
					Assert.AreEqual(next.goods, Get<object>(store, "Products").ToString());
					Assert.AreEqual(next.art, facade.sprite.name);
					Assert.AreEqual(width, facade.sprite.bounds.size.x * facade.transform.localScale.x, .001f);
					Assert.AreEqual(width, store.GetComponentInChildren<BoxCollider2D>().size.x, .001f);
					Assert.IsTrue(Get<bool>(store.GetComponent("PlanetOccupant"), "IsReserved"));
					Assert.IsTrue((bool)Call(store, "TryDemote"));
					Assert.AreEqual(start.art, facade.sprite.name);
					Assert.AreEqual(start.goods, Get<object>(store, "Products").ToString());
					CollectionAssert.AreEqual(new[] { next.label }, Choices(store), "Only its own trade can be built back");
					ForgetChoices(store);
				}
				CheckClosedTrade(store);
			}
		}

		static void CheckClosedTrade(Component store)
		{
			Assert.IsTrue((bool)Call(store, "TryAbandon"));
			var renderer = Get<SpriteRenderer>(store, "Facade");
			var windows = renderer.transform.Find("Boarded windows").GetComponent<SpriteRenderer>();
			Assert.AreEqual(renderer.sprite.name, windows.sprite.name);
			Assert.AreEqual("PocketPlanet/Abandoned", renderer.sharedMaterial.shader.name);
			var rows = Object.FindAnyObjectByType(Type.GetType("PocketPlanet.Planet.BuildRowSelection, PocketPlanet.Planet", true));
			Call(rows, "PushForward");
			Assert.AreEqual(renderer.color, windows.color);
			Call(rows, "PushBack");
			Assert.AreEqual(renderer.color, windows.color);
		}

		[UnityTest]
		public IEnumerator DemolitionUsesThePlotWidthAfterChangingTrade()
		{
			var bakery = Object.Instantiate(Resources.Load<GameObject>("Buildings/Special/Building_Normal_Store_Donut"))
				.GetComponent("Building_Normal_Service_Store");
			yield return null;
			CheckImpact(shop, "Doughnuts");
			CheckImpact(bakery, "Tool shop");
		}

		void CheckImpact(Component store, string trade)
		{
			float width = Get<SpriteRenderer>(store, "Facade").localBounds.size.x;
			Upgrade(store, trade);
			Call(store, "Kill");
			Assert.AreEqual(width, Get<float>(store.GetComponent("GroundImpact"), "radius"), .001f);
		}

		[UnityTest]
		public IEnumerator ConvertedBakeryFeedsCustomersAndRemembersItsPantry()
		{
			var home = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"))
				.GetComponent("Building_Normal_Residence");
			yield return null;
			yield return null;
			var person = ((GameObject)Get<IList>(home, "Inhabitants")[0]).GetComponent("Citizen_Civilian");
			Call(Get<object>(person, "CurrentAction"), "StopAction");
			person.transform.position = shop.transform.position;
			var needs = Get<object>(person, "Needs");
			Set(needs, "nextMeal", 0f);
			Upgrade(shop, "Doughnuts");
			StartVisit(person);
			FinishVisit(person);
			Assert.IsFalse(Get<bool>(needs, "Hungry"));
			Assert.AreEqual(96, Get<float>(Get<object>(person, "stats"), "MoneyAmount"));
			Assert.AreEqual(104, Get<float>(shop, "moneyAmount"));

			var rooms = Activator.CreateInstance(GameType("Buildings.WorkplaceRooms"), shop, "Bakery");
			shop.GetType().GetProperty("Workplace", Instance).SetValue(shop, rooms);
			var all = Get<IList>(rooms, "All");
			var pantry = all[1];
			UpgradeRoom(pantry);
			UpgradeRoom(all[0]);
			float health = Get<float>(shop, "MaxHealth");
			Simulate(4);
			Assert.AreEqual(1, all.Count);
			Assert.AreEqual("Tool shop", Get<string>(all[0], "Name"));
			Assert.AreEqual(2, Get<int>(all[0], "Level"));
			Assert.IsFalse((bool)Call(pantry, "TryUpgrade", game));
			ForgetChoices(shop);
			Upgrade(shop, "Barber");
			Assert.AreEqual("Salon", Get<string>(all[0], "Name"));
			Assert.AreEqual(2, Get<int>(all[1], "Level"));
			Assert.AreEqual(health, Get<float>(shop, "MaxHealth"));
			Assert.AreEqual(104, Get<float>(shop, "moneyAmount"));
		}

		[UnityTest]
		public IEnumerator BakeryKeepsSellingFoodAndPlazaCutsItsPrice()
		{
			shop = Object.Instantiate(Resources.Load<GameObject>("Buildings/Special/Building_Normal_Store_Donut"))
				.GetComponent("Building_Normal_Service_Store");
			var home = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"))
				.GetComponent("Building_Normal_Residence");
			yield return null;
			yield return null;
			var person = ((GameObject)Get<IList>(home, "Inhabitants")[0]).GetComponent("Citizen_Civilian");
			Call(Get<object>(person, "CurrentAction"), "StopAction");
			person.transform.position = shop.transform.position;
			var needs = Get<object>(person, "Needs");
			var stats = Get<object>(person, "stats");
			Upgrade(shop, "Dealership");
			Set(needs, "nextMeal", 0f);
			StartVisit(person);
			FinishVisit(person);
			Assert.AreEqual(96, Get<float>(stats, "MoneyAmount"));
			Assert.IsFalse(Get<bool>(needs, "OwnsCar"));
			Upgrade(shop, "Car plaza");
			Set(needs, "nextMeal", 0f);
			StartVisit(person);
			FinishVisit(person);
			Assert.AreEqual(93, Get<float>(stats, "MoneyAmount"));
			Assert.IsFalse(Get<bool>(needs, "Hungry"));
		}

		[UnityTest]
		public IEnumerator LosingTheSpeakerReleasesTheListener()
		{
			var prefab = Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001");
			var first = Object.Instantiate(prefab).GetComponent("Building_Normal_Residence");
			var second = Object.Instantiate(prefab).GetComponent("Building_Normal_Residence");
			yield return null;
			yield return null;
			var speaker = ((GameObject)Get<IList>(first, "Inhabitants")[0]).GetComponent("Citizen_Civilian");
			var listener = ((GameObject)Get<IList>(second, "Inhabitants")[0]).GetComponent("Citizen_Civilian");
			Call(Get<object>(speaker, "CurrentAction"), "StopAction");
			Call(Get<object>(listener, "CurrentAction"), "StopAction");
			speaker.transform.position = listener.transform.position;
			var talk = Activator.CreateInstance(GameType("Citizens.Actions.TalkAction"), speaker, listener, 15f);
			Set(speaker, "CurrentAction", talk);
			for (float end = Time.time + 5; Time.time < end && Get<object>(listener, "CurrentState").ToString() != "Talking";)
				yield return null;
			Assert.AreEqual("Talking", Get<object>(listener, "CurrentState").ToString(), "The speaker never stood face to face");
			Object.Destroy(speaker.gameObject);
			yield return null;
			Assert.AreEqual("Idle", Get<object>(listener, "CurrentState").ToString());
		}

		[UnityTest]
		public IEnumerator DeclineDownsizesAHomeWhenNoShopCanLoseALevel()
		{
			var home = Object.Instantiate(Resources.Load<GameObject>("Buildings/MediumHouses/Building_Medium"))
				.GetComponent("Building_Normal_Residence");
			yield return null;
			yield return null;
			var rooms = Get<IEnumerable>(Get<object>(home, "Rooms"), "All").Cast<object>().ToArray();
			UpgradeRoom(rooms[0]);
			Simulate(4);
			StringAssert.Contains("House downsized", Get<string>(days, "Outcome"));
			Assert.AreEqual("Medium", Get<object>(home, "buildingSize").ToString(), "It stands until the work is done");
			Call(Get<object>(home, "Work"), "End", true);
			Assert.AreEqual("Small", Get<object>(home, "buildingSize").ToString());
			Assert.IsTrue(Get<bool>(home.GetComponent("PlanetOccupant"), "IsReserved"));
			Assert.AreEqual(2, Get<int>(rooms[0], "Level"));
		}

		[UnityTest]
		public IEnumerator UpgradeTreeAndBudgetEvents()
		{
			var first = Choice(shop, "Dealership");
			int points = Get<int>(game, "gamePoints");
			Call(game, "SpendGamePoint", points);
			Execute(first);
			Assert.AreEqual("Hardware", Get<string>(shop, "DisplayName"));
			Call(game, "AddGamePoints", points);
			Execute(first);
			Assert.AreEqual("Hardware", Get<string>(shop, "DisplayName"), "It opens when it is built");
			Assert.AreEqual(points - 25, Get<int>(game, "gamePoints"));
			Execute(first);
			Assert.AreEqual(points - 25, Get<int>(game, "gamePoints"), "Already building");
			Finish(shop);
			Upgrade(shop, "Auto mall");
			Assert.AreEqual("Auto mall", Get<string>(shop, "DisplayName"));
			Assert.AreEqual(points - 60, Get<int>(game, "gamePoints"));
			Assert.IsFalse(Actions(shop).Any(a => Label(a) == "Upgrade"));

			Simulate(4);
			Assert.AreEqual("Dealership", Get<string>(shop, "DisplayName"));
			CollectionAssert.AreEqual(new[] { "Auto mall" }, Choices(shop));
			Simulate(34);
			Assert.AreEqual("Dealership", Get<string>(shop, "DisplayName"));
			Finish(shop);
			Assert.AreEqual("Auto mall", Get<string>(shop, "DisplayName"));
			Simulate(4);
			Simulate(4);
			Assert.AreEqual("Hardware", Get<string>(shop, "DisplayName"));
			CollectionAssert.AreEqual(new[] { "Dealership" }, Choices(shop));
			ForgetChoices(shop);
			Simulate(34);
			Assert.AreEqual("Food", Get<object>(shop, "FutureProducts").ToString());
			Finish(shop);
			Assert.AreEqual("Food", Get<object>(shop, "Products").ToString());
			points = Get<int>(game, "gamePoints");
			Execute(first);
			Assert.AreEqual(points, Get<int>(game, "gamePoints"), "Stale option");
			Simulate(4);
			ForgetChoices(shop);
			Upgrade(shop, "Market");
			Upgrade(shop, "Supermarket");
			Assert.AreEqual("Supermarket", Get<string>(shop, "DisplayName"));
			Simulate(4);
			Simulate(4);
			Simulate(2);
			Finish(shop);
			Assert.AreEqual("Market", Get<string>(shop, "DisplayName"));
			Simulate(25);
			StringAssert.Contains("abandoned", Get<string>(days, "Outcome"));
			yield return null;
		}

		[UnityTest]
		public IEnumerator AnUpgradeIsBuiltBehindScaffoldingWhileTheShopStaysOpen()
		{
			Execute(Choice(shop, "Doughnuts"));
			yield return null;
			yield return null;
			Assert.IsTrue(HasScaffold());
			Assert.AreEqual("Construction", Get<object>(shop, "Products").ToString());
			Assert.AreEqual("Food", Get<object>(shop, "FutureProducts").ToString());
			Assert.IsFalse((bool)Call(shop, "TryDemote"));
			Call(shop, "StartFire");
			float paused = Get<float>(shop, "UpgradeProgress");
			yield return new WaitForSeconds(.5f);
			Assert.AreEqual(paused, Get<float>(shop, "UpgradeProgress"), "A fire pauses the work");
			Call(shop, "StopFire");
			Set(Get<object>(shop, "conversion"), "worked", 1000f);
			yield return new WaitForSeconds(.3f);
			Assert.AreEqual("Doughnuts", Get<string>(shop, "DisplayName"));
			Assert.IsTrue(HasScaffold(), "Comes down step by step");
			yield return new WaitForSeconds(2);
			Assert.IsFalse(HasScaffold());
		}

		[UnityTest]
		public IEnumerator TheScaffoldingGrowsAndTheShopHoldsStillBehindIt()
		{
			Execute(Choice(shop, "Doughnuts"));
			yield return new WaitForSeconds(.3f);
			int poles = ScaffoldSize();
			yield return new WaitForSeconds(2.5f);
			int standing = ScaffoldSize();
			Assert.Greater(poles, 0);
			Assert.Greater(standing, poles);
			var graphics = shop.transform.Find("Graphics");
			var rest = graphics.localScale;
			for (int i = 0; i < 5; i++)
			{
				yield return new WaitForSeconds(.3f);
				Assert.AreEqual(rest, graphics.localScale);
			}
			Assert.AreEqual(standing, ScaffoldSize(), "Stands until the work is done");
		}

		[UnityTest]
		public IEnumerator AnUpgradeEndsWithTheShop()
		{
			Execute(Choice(shop, "Doughnuts"));
			Assert.IsTrue((bool)Call(shop, "TryAbandon"));
			yield return null;
			yield return null;
			Assert.IsFalse(HasScaffold());
			Assert.AreEqual("Hardware", Get<string>(shop, "DisplayName"));
		}

		[UnityTest]
		public IEnumerator AFinishedUpgradeWaitsUntilThePlayerLeavesTheInterior()
		{
			ForgetChoices(shop);
			var barber = Object.Instantiate(Resources.Load<GameObject>("Buildings/Special/Building_Normal_Store_Barber"))
				.GetComponent("Building_Normal_Service_Store");
			yield return null;
			yield return null;
			Execute(Choice(barber, "Tool shop"));
			Assert.IsTrue((bool)GameType("HouseInterior").GetMethod("Open").Invoke(null, new object[] { barber }));
			Set(Get<object>(barber, "conversion"), "worked", 100f);
			yield return new WaitForSeconds(.5f);
			Assert.AreEqual("Barber", Get<string>(barber, "DisplayName"));
			Object.Destroy(Object.FindAnyObjectByType(GameType("HouseInterior")));
			yield return null;
			yield return null;
			Assert.AreEqual("Tool shop", Get<string>(barber, "DisplayName"));
		}

		[UnityTest]
		public IEnumerator OnlyTheUpgradedRoomIsUnderConstruction()
		{
			var home = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"))
				.GetComponent("Building_Normal_Residence");
			yield return null;
			var rooms = Get<IEnumerable>(Get<object>(home, "Rooms"), "All").Cast<object>().ToArray();
			int points = Get<int>(game, "gamePoints");
			Assert.IsTrue((bool)Call(rooms[0], "TryUpgrade", game));
			Assert.IsFalse((bool)Call(rooms[0], "TryUpgrade", game));
			Assert.AreEqual(points - 1, Get<int>(game, "gamePoints"));
			Assert.AreEqual(1, Get<int>(rooms[0], "Level"));
			Assert.AreEqual(1, rooms.Count(room => Get<bool>(room, "IsUnderConstruction")));
			yield return new WaitForSeconds(1f);
			Assert.AreEqual(1, Get<int>(rooms[0], "Level"), "It takes longer than that");
			Call(rooms[0], "Work", 1000f);
			Assert.AreEqual(2, Get<int>(rooms[0], "Level"));
			Assert.IsFalse(Get<bool>(rooms[0], "IsUnderConstruction"));
		}

		bool HasScaffold() => ScaffoldSize() > 0;

		int ScaffoldSize() => shop.GetComponentsInChildren<MeshFilter>()
			.Where(mesh => mesh.name == "Upgrade scaffold").Sum(mesh => mesh.sharedMesh.vertexCount);

		[UnityTest]
		public IEnumerator ShoppingAndAbandonment()
		{
			var home = Object.Instantiate(Resources.Load<GameObject>("Buildings/MediumHouses/Building_Medium"),
				shop.transform.position, Quaternion.identity).GetComponent("Building_Normal_Residence");
			yield return null;
			yield return null;
			var guests = Get<IList>(home, "Inhabitants").Cast<GameObject>()
				.Select(go => go.GetComponent("Citizen_Civilian")).ToArray();
			Assert.GreaterOrEqual(guests.Length, 2);
			var person = guests[0];
			var needs = Get<object>(person, "Needs");
			var stats = Get<object>(person, "stats");
			Call(Get<object>(person, "CurrentAction"), "StopAction");
			person.transform.position = shop.transform.position;
			Upgrade(shop, "Dealership");
			StartVisit(person);
			Simulate(4);
			FinishVisit(person);
			Assert.IsFalse(Get<bool>(needs, "OwnsCar"));
			Assert.AreEqual(100, Get<float>(stats, "MoneyAmount"));
			Upgrade(shop, "Dealership");
			StartVisit(person);
			Set(stats, "MoneyAmount", 0f);
			FinishVisit(person);
			Assert.IsFalse(Get<bool>(needs, "OwnsCar"));
			Set(stats, "MoneyAmount", 100f);
			StartVisit(person);
			FinishVisit(person);
			Assert.IsTrue(Get<bool>(needs, "OwnsCar"));
			Assert.AreEqual(50, Get<float>(stats, "MoneyAmount"));
			Set(needs, "nextMeal", 0f);
			Assert.IsTrue(Get<bool>(needs, "Hungry"));
			Upgrade(shop, "Car plaza");
			StartVisit(person);
			FinishVisit(person);
			Assert.IsFalse(Get<bool>(needs, "Hungry"));
			Assert.AreEqual(47, Get<float>(stats, "MoneyAmount"));
			Assert.AreEqual(153, Get<float>(shop, "moneyAmount"));

			Simulate(4);
			var stale = Choice(shop, "Car plaza");
			foreach (var guest in guests.Take(2))
			{
				var action = Get<object>(guest, "CurrentAction");
				if (action != null)
					Call(action, "StopAction");
				guest.transform.position = shop.transform.position;
				var visit = Activator.CreateInstance(GameType("Citizens.Actions.BuyFromStore"), guest, shop);
				Set(guest, "CurrentAction", visit);
				Call(visit, "ExecuteAction");
			}
			Assert.AreEqual(2, Get<IList>(shop, "PeopleInside").Count);
			var mood = Get<object>(person, "mood");
			int happy = Get<int>(mood, "Happiness");
			Assert.IsTrue((bool)Call(shop, "TryAbandon"));
			Assert.AreEqual(happy - 10, Get<int>(mood, "Happiness"));
			Assert.IsEmpty(Get<IList>(shop, "PeopleInside"));
			Assert.IsFalse(guests.Take(2).Any(p => Get<bool>(p, "inBuilding")));
			CheckClosed(shop, stale);
			Demolish(shop);
			Assert.AreEqual(happy, Get<int>(mood, "Happiness"));
			var room = Get<IEnumerable>(Get<object>(home, "Rooms"), "All").Cast<object>().First();
			var expansion = Children(Actions(home).Single(a => Label(a) == "Upgrade")).First();
			Assert.IsTrue((bool)Call(home, "TryAbandon"));
			CheckClosed(home, expansion);
			Assert.IsFalse((bool)Call(room, "TryUpgrade", game));
			Assert.IsEmpty(Get<IList>(home, "Inhabitants"));
			Demolish(home);
			yield return null;
			Assert.IsTrue(shop == null && home == null);
		}

		void CheckClosed(Component building, object stale)
		{
			Assert.IsFalse(Get<bool>(building, "IsOperational"));
			var facade = Get<SpriteRenderer>(building, "Facade");
			Assert.AreEqual("PocketPlanet/Abandoned", facade.sharedMaterial.shader.name);
			Assert.IsNotNull(facade.transform.Find("Boarded windows").GetComponent<SpriteRenderer>().sprite);
			var sign = facade.transform.Find("Shop sign");
			if (sign != null && sign.gameObject.activeSelf)
				Assert.AreEqual(facade.sharedMaterial, sign.GetComponent<SpriteRenderer>().sharedMaterial);
			CollectionAssert.AreEquivalent(new[] { "Info", "Demolish" }, Actions(building).Select(Label));
			int before = Get<int>(game, "gamePoints");
			Execute(stale);
			Assert.AreEqual(before, Get<int>(game, "gamePoints"));
			Call(building, "TakeDamage", 1000f);
			Call(building, "StartFire");
			Assert.IsFalse(Get<bool>(building, "IsOnFire"));
			Assert.IsTrue(Get<bool>(building.GetComponent("PlanetOccupant"), "IsReserved"));
		}

		void Demolish(Component building)
		{
			Execute(Children(Actions(building).Single(a => Label(a) == "Demolish")).Single(a => Label(a) == "Confirm"));
			Assert.IsFalse(Get<bool>(building.GetComponent("PlanetOccupant"), "IsReserved"));
		}

		void StartVisit(Component person)
		{
			Call(person, "GetNewTask");
			var action = Get<object>(person, "CurrentAction");
			Assert.AreEqual(shop.gameObject, Get<GameObject>(action, "CurrentActionTarget"));
			Call(action, "ExecuteAction");
			Assert.IsTrue(Get<bool>(person, "inBuilding"));
		}

		static void FinishVisit(Component person)
		{
			var action = Get<object>(person, "CurrentAction");
			Set(action, "timer", 30f);
			Call(action, "ExecuteAction");
		}

		void Simulate(int day) => Assert.IsTrue((bool)Call(days, "SimulateDay", day));
		void Execute(object action) => Call(action, "Execute", menu);

		void Upgrade(Component store, string choice)
		{
			Execute(Choice(store, choice));
			Finish(store);
		}

		static void Finish(Component store)
		{
			if (Get<object>(store, "conversion") is Component work)
				Call(work, "End", true);
		}

		static void ForgetChoices(Component store) => Set(store, "commitment", Get<object>(store, "Branch"));

		void UpgradeRoom(object room)
		{
			Assert.IsTrue((bool)Call(room, "TryUpgrade", game));
			Call(room, "FinishWork");
		}

		static string[] Choices(Component store) =>
			Children(Actions(store).Single(a => Label(a) == "Upgrade")).Select(Label).ToArray();
		static object Choice(Component target, string name) =>
			Children(Actions(target).Single(a => Label(a) == "Upgrade")).Single(a => Label(a) == name);
		static object[] Actions(Component target) => ((IEnumerable)Call(Activator.CreateInstance(
			GameType("BuildingActionProvider")), "ActionsFor", target.gameObject)).Cast<object>().ToArray();
		static object[] Children(object action) => Get<IEnumerable>(action, "Children").Cast<object>().ToArray();
		static string Label(object action) => Get<string>(action, "Label");

		static Type GameType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
		static Component Find(string name) => (Component)Object.FindAnyObjectByType(GameType(name));
		static T Get<T>(object target, string name) => (T)(target.GetType().GetProperty(name, Instance)?.GetValue(target)
			?? target.GetType().GetField(name, Instance)?.GetValue(target));
		static void Set(object target, string name, object value) => target.GetType().GetField(name, Instance).SetValue(target, value);
		static object Call(object target, string name, params object[] args) =>
			target.GetType().GetMethod(name, Instance).Invoke(target, args);
	}
}
#endif
