#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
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
			yield return TestTown.Load();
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
			Assert.AreEqual("Tool shop", Get<string>(shop, "DisplayName"));
			Call(game, "AddGamePoints", 400);
		}

		[UnityTest]
		public IEnumerator EveryShopCanChangeItsTradeForEver()
		{
			var trades = new[]
			{
				(label: "Doughnuts", goods: "Food"), (label: "Tool shop", goods: "Construction"),
				(label: "Barber", goods: "Haircuts"), (label: "Electronics", goods: "Electronics"), (label: "General store", goods: "None")
			};
			foreach (string path in new[] { "Plots/Shop_Small", "Plots/Shop_Medium", "Plots/Shop_Wide",
				"Special/Building_Normal_Store_Donut", "Special/Building_Normal_Store_Hardware" })
			{
				var store = Object.Instantiate(Resources.Load<GameObject>("Buildings/" + path)).GetComponent("Building_Normal_Service_Store");
				yield return null;
				var facade = Get<SpriteRenderer>(store, "Facade");
				float width = facade.sprite.bounds.size.x * facade.transform.localScale.x;
				foreach (var next in trades.Concat(trades).Where(trade => trade.label != Get<string>(store, "DisplayName")))
				{
					int points = Get<int>(game, "gamePoints");
					Upgrade(store, next.label);
					Assert.AreEqual(next.label, Get<string>(store, "DisplayName"), path);
					Assert.AreEqual(points - 1, Get<int>(game, "gamePoints"));
					Assert.AreEqual(next.goods, Get<object>(store, "Products").ToString());
					Assert.AreEqual(width, facade.sprite.bounds.size.x * facade.transform.localScale.x, .03f, path);
					Assert.IsTrue(Get<bool>(store.GetComponent("PlanetOccupant"), "IsReserved"));
				}
				CheckClosedTrade(store);
			}
		}

		[TestCase("Small", 2, "Market")]
		[TestCase("Medium", 3, "Market", "Dealership")]
		[TestCase("Wide", 4, "Market", "Dealership")]
		public void ABiggerPlotHasMoreRoomsAndMayBecomeMore(string plot, int rooms, params string[] bigger)
		{
			var store = Object.Instantiate(Resources.Load<GameObject>("Buildings/Plots/Shop_" + plot)).GetComponent("Building_Normal_Service_Store");
			Assert.AreEqual(rooms, Get<IEnumerable>(store, "InteriorRooms").Cast<object>().Count());
			string[] usual = { "Doughnuts", "Tool shop", "Barber", "Electronics" };
			CollectionAssert.AreEquivalent(usual.Concat(bigger), OffersOf(store));
			Object.Destroy(store.gameObject);
		}

		static string[] OffersOf(Component store) => ((IEnumerable)GameType("Buildings.ShopType").GetField("All").GetValue(null)).Cast<object>()
			.Where(type => (bool)Call(store, "Offers", type)).Select(type => Get<string>(type, "Name")).ToArray();

		static void CheckClosedTrade(Component store)
		{
			Assert.IsTrue((bool)Call(store, "TryAbandon"));
			var renderer = Get<SpriteRenderer>(store, "Facade");
			var windows = renderer.transform.Find("Boarded windows").GetComponent<SpriteRenderer>();
			Assert.AreEqual(Get<string>(Get<object>(Get<object>(store, "Openings"), "Map"), "BoardArt"), windows.sprite.name);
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
			var facade = Get<SpriteRenderer>(store, "Facade");
			float width = facade.localBounds.size.x * facade.transform.localScale.x;
			Upgrade(store, trade);
			Call(store, "Kill");
			Assert.AreEqual(width, Get<float>(store.GetComponent("GroundImpact"), "radius"), .001f);
		}

		[UnityTest]
		public IEnumerator ConvertedBakeryFeedsCustomersAndRemembersItsPantry()
		{
			var home = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"),
				shop.transform.position, Quaternion.identity).GetComponent("Building_Normal_Residence");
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

			var all = Get<IList>(shop, "InteriorRooms");
			var pantry = all[1];
			UpgradeRoom(pantry);
			UpgradeRoom(all[0]);
			float health = Get<float>(shop, "MaxHealth");
			Simulate(4);
			Assert.AreEqual("Doughnuts", Get<string>(shop, "DisplayName"), "There is no level to lose");
			Upgrade(shop, "Barber");
			Assert.AreEqual(2, all.Count);
			Assert.AreEqual("Salon", Get<string>(all[0], "Name"));
			Assert.AreEqual(2, Get<int>(all[0], "Level"));
			Assert.IsFalse((bool)Call(pantry, "TryUpgrade", game), "That room is gone");
			Assert.AreEqual(2, Get<int>(all[1], "Level"));
			Assert.AreEqual(health, Get<float>(shop, "MaxHealth"));
			Assert.AreEqual(104, Get<float>(shop, "moneyAmount"));
		}

		[UnityTest]
		public IEnumerator BiggerFoodShopsAreCheaper()
		{
			yield return MoveToPlot("Wide");
			var home = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"),
				shop.transform.position, Quaternion.identity).GetComponent("Building_Normal_Residence");
			yield return null;
			yield return null;
			var person = ((GameObject)Get<IList>(home, "Inhabitants")[0]).GetComponent("Citizen_Civilian");
			Call(Get<object>(person, "CurrentAction"), "StopAction");
			person.transform.position = shop.transform.position;
			var needs = Get<object>(person, "Needs");
			var stats = Get<object>(person, "stats");
			float money = 100;
			foreach (var (type, price) in new[] { ("Market", 3), ("Supermarket", 2), ("Car plaza", 3) })
			{
				Upgrade(shop, type);
				Set(needs, "nextMeal", 0f);
				StartVisit(person);
				FinishVisit(person);
				Assert.AreEqual(money -= price, Get<float>(stats, "MoneyAmount"), type);
				Assert.IsFalse(Get<bool>(needs, "Hungry"));
			}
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
			Call(Get<object>(home, "Wealth"), "Set", 100f);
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
		public IEnumerator BiggerTypesNeedTheStepBeforeOnlyTheFirstTime()
		{
			yield return MoveToPlot("Wide");
			CollectionAssert.DoesNotContain(Choices(shop), "Auto mall");
			int points = Get<int>(game, "gamePoints");
			Execute(Choice(shop, "Auto mall"));
			Assert.AreEqual(points, Get<int>(game, "gamePoints"), "It needs a dealership first");
			Execute(Choice(shop, "Dealership"));
			Assert.AreEqual("General store", Get<string>(shop, "DisplayName"), "It opens when it is built");
			Assert.AreEqual(points - 25, Get<int>(game, "gamePoints"));
			Execute(Choice(shop, "Market"));
			Assert.AreEqual(points - 25, Get<int>(game, "gamePoints"), "Already building");
			Finish(shop);
			Upgrade(shop, "Auto mall");
			Assert.AreEqual(points - 60, Get<int>(game, "gamePoints"));
			Upgrade(shop, "Barber");
			Upgrade(shop, "Auto mall");
			Assert.AreEqual("Auto mall", Get<string>(shop, "DisplayName"));
			Assert.AreEqual(points - 62, Get<int>(game, "gamePoints"), "Going back costs one point");
		}

		[UnityTest]
		public IEnumerator ABadWeekTakesTheHighestTypeAlsoWhileItIsParked()
		{
			yield return MoveToPlot("Wide");
			Upgrade(shop, "Market");
			Upgrade(shop, "Supermarket");
			Simulate(4);
			Assert.AreEqual("Market", Get<string>(shop, "DisplayName"));
			Upgrade(shop, "Barber");
			Simulate(4);
			Assert.AreEqual("Barber", Get<string>(shop, "DisplayName"));
			Assert.IsFalse(Get<bool>(shop, "CanLoseLevel"));
			Assert.AreEqual(25, (int)Call(shop, "PriceOf", TypeNamed("Market")), "It has to be earned again");
		}

		[UnityTest]
		public IEnumerator AFreeUpgradeNeverTakesFoodOrCarsAway()
		{
			yield return MoveToPlot("Wide");
			Upgrade(shop, "Doughnuts");
			for (int i = 0; i < 4; i++)
			{
				Simulate(34);
				Finish(shop);
				StringAssert.Contains("Food", Get<object>(shop, "Products").ToString());
			}
			Simulate(25);
			StringAssert.Contains("abandoned", Get<string>(days, "Outcome"));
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
			Assert.IsFalse(Get<bool>(shop, "CanLoseLevel"));
			Call(shop, "StartFire");
			float paused = Get<float>(shop, "UpgradeProgress");
			yield return new WaitForSeconds(.5f);
			Assert.AreEqual(paused, Get<float>(shop, "UpgradeProgress"), "A fire pauses the work");
			Call(shop, "StopFire");
			yield return new WaitForSeconds(2.5f);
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
			Assert.AreEqual("Tool shop", Get<string>(shop, "DisplayName"));
		}

		[UnityTest]
		public IEnumerator AFinishedUpgradeWaitsUntilThePlayerLeavesTheInterior()
		{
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
			Call(Get<object>(home, "Wealth"), "Set", 100f);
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
			yield return MoveToPlot("Wide");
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
			yield return new WaitForSeconds(1.1f);
			int happy = Get<int>(mood, "Happiness");
			Assert.IsTrue((bool)Call(shop, "TryAbandon"));
			yield return new WaitForSeconds(1.1f);
			Assert.AreEqual(happy - 10, Get<int>(mood, "Happiness"));
			Assert.IsEmpty(Get<IList>(shop, "PeopleInside"));
			Assert.IsFalse(guests.Take(2).Any(p => Get<bool>(p, "inBuilding")));
			CheckClosed(shop, stale);
			Demolish(shop);
			yield return new WaitForSeconds(1.1f);
			Assert.AreEqual(happy - 10, Get<int>(mood, "Happiness"), "What is done is done");
			var room = Get<IEnumerable>(Get<object>(home, "Rooms"), "All").Cast<object>().First();
			var expansion = Actions(home).Single(a => Label(a) == "Upgrade");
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
			CollectionAssert.AreEquivalent(new[] { "Info", "Move", "Demolish" }, Actions(building).Select(Label));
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

		IEnumerator MoveToPlot(string plot)
		{
			var place = shop.transform.position;
			Object.Destroy(shop.gameObject);
			yield return null;
			shop = Object.Instantiate(Resources.Load<GameObject>("Buildings/Plots/Shop_" + plot), place, Quaternion.identity)
				.GetComponent("Building_Normal_Service_Store");
			yield return null;
			yield return null;
		}

		static object TypeNamed(string name) => GameType("Buildings.ShopType").GetMethod("Named").Invoke(null, new object[] { name });

		void UpgradeRoom(object room)
		{
			Assert.IsTrue((bool)Call(room, "TryUpgrade", game));
			Call(room, "FinishWork");
		}

		static string[] Choices(Component store) =>
			Options(store).Where(a => Get<bool>(a, "IsAvailable")).Select(Label).ToArray();
		static object Choice(Component target, string name) => Options(target).Single(a => Label(a) == name);
		static object[] Options(Component target) =>
			Actions(target).Where(a => Label(a) is "Trade" or "Upgrade").SelectMany(Children).ToArray();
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
