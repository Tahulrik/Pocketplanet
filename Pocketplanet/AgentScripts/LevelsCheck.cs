using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Takes every station and landmark through its three levels in Play Mode, with a picture of each. Pictures land in Temp/levels-*.png.
public static class LevelsCheck
{
	const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
	static readonly StringBuilder log = new();

	public static Task<string> Power() => Life("Utilities/PowerPlant");
	public static Task<string> Water() => Life("Utilities/WaterPlant");
	public static Task<string> Bank() => Life("Special/Building_Small_Bank");
	public static Task<string> Entrance() => Life("Landmarks/BunkerEntrance");
	public static Task<string> Harbor() => Life("Landmarks/Harbor");
	public static Task<string> Airport() => Life("Landmarks/Airport");
	public static Task<string> Factory() => Life("Landmarks/Factory");
	public static Task<string> Subway() => Life("Landmarks/SubwayStation");
	public static Task<string> Fire() => Life("Special/Special_Building_BrandStation");
	public static Task<string> Hospital() => Life("Special/Special_Building_Hospital_White");
	public static Task<string> Police() => Life("Special/Special_Building_Politi");
	public static Task<string> Military() => Life("Special/Special_Building_MilitaryBase");

	/// <summary>Raises the plants and the bank of the city itself, and looks at workers, points and saving.</summary>
	public static async Task<string> Utilities()
	{
		Begin();
		var city = Object.FindObjectsByType<Building>().Where(one => one is UtilityPlant or Building_Normal_Service_Bank).ToList();
		foreach (var building in city)
		{
			foreach (var action in new BuildingActionProvider().ActionsFor(building.gameObject))
				log.Append(Hidden(action, "Label")).Append(" · ");
			log.AppendLine();
		}
		for (int level = 2; level <= 3; level++)
		{
			foreach (var building in city)
				Call(Hidden(building, "Growth"), "End", true);
			await Awaitable.WaitForSecondsAsync(2f);
			foreach (var building in city)
			{
				string info = (string)typeof(BuildingActionProvider).GetMethod("Describe", Any).Invoke(null, new object[] { building });
				var saved = new Saving.SavedValues();
				Call(building, "SaveUpgrades", saved);
				var copy = Object.Instantiate(Resources.Load<GameObject>("Buildings/" + (building is Building_Normal_Service_Bank ? "Special/Building_Small_Bank" : "Utilities/" + building.GetComponentInChildren<SpriteRenderer>().sprite.name[..^1])), building.transform.position, Quaternion.identity).GetComponent<Building>();
				Call(copy, "Prepare", saved);
				await Awaitable.WaitForSecondsAsync(.3f);
				Call(copy, "LoadUpgrades", saved);
				log.AppendLine($"{building.name} {LevelOf(building)}: {info.Replace("\n", " | ")} || posts {Hidden(building, "Posts")} copy {LevelOf(copy)} {copy.GetComponentInChildren<SpriteRenderer>().sprite.name} works {copy.IsOperational}");
				Object.Destroy(copy.gameObject);
			}
			log.AppendLine($"capacity {Hidden(Hidden(GameHandler.Instance, "Treasury"), "Capacity")} fire share {Hidden(Object.FindAnyObjectByType<Building_Normal_Residence>(), "FireShare")}");
		}
		var award = typeof(Building).Assembly.GetType("DailyAward");
		var bothParts = award.GetMethod("op_Addition").Invoke(null, new[] { award.GetMethod("For", Any).Invoke(null, new object[] { 5, 12 }), award.GetMethod("OfInterest", Any).Invoke(null, new object[] { 5 }) });
		typeof(Building).Assembly.GetType("AwardToast").GetMethod("Show", Any).Invoke(null, new[] { GameHandler.Instance.transform, bothParts, "+17" });
		await Awaitable.WaitForSecondsAsync(1f);
		await Shoot("Utilities-award");
		return log.Append("done").ToString();
	}

	static object City => typeof(Building).Assembly.GetType("PlanetDistricts").GetProperty("Current", Any).GetValue(null);

	static void LookAt(float arc, float height)
	{
		var frame = (PlanetFrame)Hidden(Hidden(City, "Planet"), "Frame");
		Object.FindAnyObjectByType<CameraController>().FocusOn((Vector3)frame.ToWorld(new PlanetCoord(arc, height)));
	}

	/// <summary>Bunker, vault and generator grow twice. The pictures show each level, and the work halfway.</summary>
	public static async Task<string> Underground()
	{
		Begin();
		var rooms = Object.FindObjectsByType<Damageable>().Where(one => one.GetType().Name is "Bunker" or "Vault" or "Generator").ToArray();
		log.AppendLine($"rooms {rooms.Length}");
		foreach (var bunker in rooms.Where(one => one.GetType().Name == "Bunker"))
			log.AppendLine("drill " + Call(Hidden(City, "Emergency"), "CallDrill", bunker));
		foreach (var room in rooms)
		{
			string name = room.GetType().Name;
			LookAt((float)Hidden(room, "Arc"), -.8f);
			await Awaitable.WaitForSecondsAsync(1.5f);
			await Shoot($"{name}-1");
			for (int level = 2; level <= 3; level++)
			{
				var upgrade = ((IEnumerable<ContextAction>)Call(System.Activator.CreateInstance(typeof(Building).Assembly.GetType(name + "ActionProvider"), true), "ActionsFor", room.gameObject)).First(one => one.Label == "Upgrade");
				Describe(upgrade, "  ");
				log.AppendLine($"grow {Call(room, "Grow")}");
				var work = Hidden(room, "Growth");
				Call(work, "Advance", (float)Hidden(work, "SecondsLeft") * .9f);
				await Awaitable.WaitForSecondsAsync(.3f);
				await Shoot($"{name}-{level}-dig");
				Call(work, "Advance", 1000f);
				await Awaitable.WaitForSecondsAsync(2.3f);
				await Shoot($"{name}-{level}");
				log.AppendLine($"{name} level {Hidden(room, "Level")} health {room.Health}/{room.MaxHealth} size {Hidden(room, "Size")} capacity {Hidden(room, "Capacity")} room {Hidden(room, "Room")} tank {Hidden(room, "Tank")} fuel {Hidden(room, "Fuel")} total {Hidden(Hidden(GameHandler.Instance, "Treasury"), "Capacity")}");
			}
		}
		return log.Append("done").ToString();
	}

	/// <summary>How the underground rooms behave: questions, range, saving, a collapse during the work and entrances that reach further.</summary>
	public static async Task<string> UndergroundRules()
	{
		Begin();
		var bunker = One("Bunker");
		var generator = One("Generator");
		var vault = One("Vault");
		await Ask(generator, "generator", "Upgrade");
		await Ask(vault, "vault", "Upgrade");
		await Ask(bunker, "bunker-choices", "Upgrade");
		await Ask(bunker, "bunker", "Upgrade", "Level 2");
		log.AppendLine($"grow {Call(bunker, "Grow")} work {Hidden(Hidden(bunker, "Work"), "SecondsLeft")}");
		await Awaitable.WaitForSecondsAsync(.5f);
		await Shoot("bunker-work");
		foreach (float span in new[] { 3.2f, 4.2f, 5.2f })
			log.AppendLine($"places within {span}: {Enumerable.Range(0, 480).Count(step => ((System.Collections.ICollection)Call(Hidden(City, "Entrances"), "LeadsWithin", step * .1f, span)).Count > 0)}");
		Call(vault, "Grow");
		Call(Hidden(vault, "Growth"), "Advance", 1000f);
		await Awaitable.WaitForSecondsAsync(.3f);
		Call(vault, "Grow");
		await Awaitable.WaitForSecondsAsync(.5f);
		await Shoot("vault-both");
		var record = System.Activator.CreateInstance(typeof(Building).Assembly.GetType("Saving.SavedValues"), true);
		Call(vault, "Save", record);
		Call(vault, "TakeDamage", 1000f);
		await Awaitable.WaitForSecondsAsync(.5f);
		log.AppendLine($"collapsed level {Hidden(vault, "Level")} max {vault.MaxHealth} growth {Hidden(vault, "Growth")} size {Hidden(vault, "Size")}");
		await Shoot("vault-collapsed");
		Call(vault, "Load", record);
		await Awaitable.WaitForSecondsAsync(.5f);
		log.AppendLine($"loaded level {Hidden(vault, "Level")} health {vault.Health}/{vault.MaxHealth} growth {Hidden(Hidden(vault, "Growth"), "Progress")}");
		await Shoot("vault-loaded");
		return log.Append("done").ToString();
	}

	static Damageable One(string kind) => Object.FindObjectsByType<Damageable>().First(one => one.GetType().Name == kind);

	static async Task Ask(Component room, string name, params string[] buttons)
	{
		LookAt((float)Hidden(room, "Arc"), -.8f);
		await Awaitable.WaitForSecondsAsync(1.5f);
		Object.FindAnyObjectByType<WorldTapSelector>().Selection.Select(room.gameObject);
		await Awaitable.WaitForSecondsAsync(.6f);
		foreach (string button in buttons)
		{
			Press(button);
			await Awaitable.WaitForSecondsAsync(.6f);
		}
		await Shoot("ask-" + name);
	}

	/// <summary>Whether somebody at a power plant is let go once it needs nobody.</summary>
	public static async Task<string> FreedWorker()
	{
		Begin();
		var plant = Object.FindObjectsByType<UtilityPlant>().First(one => one.Service == UtilityKind.Power);
		Time.timeScale = 8f;
		for (int i = 0; i < 120 && !(bool)Hidden(plant, "IsStaffed"); i++)
			await Awaitable.WaitForSecondsAsync(1f);
		log.AppendLine($"at work {Hidden(plant, "IsStaffed")} inside {plant.PeopleInside.Count}");
		Call(Hidden(plant, "Growth"), "End", true);
		Call(Hidden(plant, "Growth"), "End", true);
		await Awaitable.WaitForSecondsAsync(3f);
		log.AppendLine($"posts {Hidden(plant, "Posts")} staffed {Hidden(plant, "IsStaffed")} inside {plant.PeopleInside.Count} works {plant.IsOperational} sign {plant.transform.GetComponentsInChildren<Transform>().Any(one => one.name.Contains("acancy"))}");
		return log.Append("done").ToString();
	}

	/// <summary>Fronts and the rooms behind them, each from the same place. The number after a path is the level.</summary>
	public static Task<string> RoomsOfHomes() => OutsideAndInside("SmallHouses/Building_Small_001:1", "SmallHouses/Building_Small_003:1", "Plots/House_Medium_3:1", "Plots/House_Wide_1:1", "MediumHouses/Building_Medium:1", "Plots/Tower_Wide_1:1");
	public static Task<string> RoomsOfShops() => OutsideAndInside("Plots/Shop_Small:1", "Plots/Shop_Medium:1", "Plots/Shop_Wide:1", "Special/Building_Normal_Store_Hardware:1", "Special/Building_Normal_Store_Electric:1", "Special/Building_Special_ItalianRestaurant:1");
	public static Task<string> RoomsOfStations() => OutsideAndInside("Special/Special_Building_BrandStation:1", "Special/Special_Building_BrandStation:2", "Special/Special_Building_Politi:3", "Special/Special_Building_Hospital_White:1", "Landmarks/Factory:1", "Landmarks/Factory:2");
	public static Task<string> RoomsOfUtilities() => OutsideAndInside("Special/Building_Small_Bank:1", "Special/Building_Small_Bank:2", "Utilities/PowerPlant:1", "Utilities/PowerPlant:3", "Utilities/WaterPlant:2", "Utilities/WaterPlant:3");

	/// <summary>The rooms of a resort in the city at each of its sizes.</summary>
	public static async Task<string> RoomsOfAResort()
	{
		Begin();
		var resort = Object.FindAnyObjectByType<Resort>();
		BuildRowSelection.Active.Select(resort.GetComponent<RowDepthStyle>().Row);
		Object.FindAnyObjectByType<CameraController>().FocusOn(resort.transform);
		await Awaitable.WaitForSecondsAsync(1.2f);
		for (int size = 1; size <= 3; size++)
		{
			await LookInside(resort, "rooms-Resort-" + size);
			if (size < 3)
				Call(resort, "Rise");
			await Awaitable.WaitForSecondsAsync(.5f);
		}
		return log.Append("done").ToString();
	}

	static async Task<string> OutsideAndInside(params string[] buildings)
	{
		Begin();
		var spot = Object.FindObjectsByType<Building_Normal_Residence>().First().transform.position;
		foreach (string entry in buildings)
		{
			string path = entry.Split(':')[0];
			int level = int.Parse(entry.Split(':')[1]);
			var building = Object.Instantiate(Resources.Load<GameObject>("Buildings/" + path), spot, Quaternion.identity).GetComponent<Building>();
			await Awaitable.WaitForSecondsAsync(.3f);
			if (building is EmergencyStation && level > 1)
				Call(building, "ShowLevel", level);
			else if (level > 1)
				Call(Hidden(building, "Growth"), "Restore", level);
			BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
			Object.FindAnyObjectByType<CameraController>().FocusOn(building.transform);
			await Awaitable.WaitForSecondsAsync(1.2f);
			string name = "rooms-" + path.Split('/').Last().Replace(' ', '_') + "-" + level;
			await Shoot(name);
			log.AppendLine(name);
			await LookInside(building, name);
			Object.Destroy(building.gameObject);
			await Awaitable.WaitForSecondsAsync(.2f);
		}
		return log.Append("done").ToString();
	}

	/// <summary>Taps a harbor that stands in the city, pays for its upgrade in the menu, and reads one from a save without levels.</summary>
	public static async Task<string> TapHarbor()
	{
		Begin();
		var harbor = Object.FindAnyObjectByType<Harbor>();
		BuildRowSelection.Active.Select(harbor.GetComponent<RowDepthStyle>().Row);
		Object.FindAnyObjectByType<CameraController>().FocusOn(harbor.transform);
		await Awaitable.WaitForSecondsAsync(1.5f);
		var middle = harbor.GetComponentInChildren<SpriteRenderer>().bounds.center;
		var picked = WorldPicker.Pick(middle, .05f);
		log.AppendLine($"picked {picked?.name} level {LevelOf(harbor)} points {GameHandler.Instance.gamePoints}");
		Object.FindAnyObjectByType<WorldTapSelector>().Selection.Select(picked);
		foreach (var action in new BuildingActionProvider().ActionsFor(harbor.gameObject))
			log.Append(Hidden(action, "Label")).Append(" · ");
		await Awaitable.WaitForSecondsAsync(.6f);
		await Shoot("harbor-tap");
		Press("Upgrade");
		await Awaitable.WaitForSecondsAsync(.6f);
		await Shoot("harbor-ask");
		Press("Confirm");
		await Awaitable.WaitForSecondsAsync(3f);
		await Shoot("harbor-work");
		log.AppendLine($"\npoints {GameHandler.Instance.gamePoints} work {Hidden(harbor, "IsUnderWork")}");
		if ((bool)Hidden(harbor, "IsUnderWork"))
			await Finish(harbor);
		await Shoot("harbor-done");
		log.AppendLine($"level {LevelOf(harbor)}");
		var copy = Object.Instantiate(Resources.Load<GameObject>("Buildings/Landmarks/Harbor"), harbor.transform.position, Quaternion.identity).GetComponent<Building>();
		Call(copy, "Prepare", new Saving.SavedValues());
		Call(copy, "LoadUpgrades", new Saving.SavedValues());
		await Awaitable.WaitForSecondsAsync(.3f);
		log.AppendLine($"old save: level {LevelOf(copy)} {copy.GetComponentInChildren<SpriteRenderer>().sprite.name} ready {Hidden(copy, "Ready")} can grow {Hidden(Hidden(copy, "Growth"), "CanGrow")}");
		foreach (var action in new BuildingActionProvider().ActionsFor(copy.gameObject))
			log.Append(Hidden(action, "Label")).Append(" · ");
		return log.Append("done").ToString();
	}

	static async Task LookInside(Building building, string name)
	{
		log.AppendLine("inside " + HouseInterior.Open(building));
		await Awaitable.WaitForSecondsAsync(1.5f);
		await Shoot($"{name}-inside");
		Object.Destroy(Object.FindAnyObjectByType<HouseInterior>()?.gameObject);
	}

	static async Task<string> Life(string path)
	{
		Begin();
		string name = path.Split('_', '/').Last();
		var spot = Object.FindObjectsByType<Building_Normal_Residence>().First().transform.position;
		var building = Object.Instantiate(Resources.Load<GameObject>("Buildings/" + path), spot, Quaternion.identity).GetComponent<Building>();
		await Awaitable.WaitForSecondsAsync(.5f);
		BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
		Object.FindAnyObjectByType<CameraController>().FocusOn(building.transform);
		await Awaitable.WaitForSecondsAsync(1.5f);
		bool station = building is EmergencyStation;
		for (int level = 1; level <= 3; level++)
		{
			Tell(building);
			await Shoot($"{name}-{level}");
			if (station && level > 1)
				await AddModule(building, level == 2 ? 0 : 1);
			if (station && level == 3)
				await AddModule(building, 1);
			if (level == 3)
				break;
			log.AppendLine($"paid {(station ? Call(building, "TryUpgradeCore", GameHandler.Instance) : Call(Hidden(building, "Growth"), "TryGrow", GameHandler.Instance))}");
			await Awaitable.WaitForSecondsAsync(3f);
			await Shoot($"{name}-{level}-scaffold");
			await Finish(building);
		}
		Tell(building);
		await Shoot($"{name}-3-full");
		building.StartFire();
		await Awaitable.WaitForSecondsAsync(3f);
		await Shoot($"{name}-3-fire");
		building.StopFire();
		await LookInside(building, $"{name}-3");
		Object.Destroy(building.gameObject);
		Application.logMessageReceived -= Note;
		return log.Append("done").ToString();
	}

	public static Task<string> SiloWithMissilesOnTop() => Silo(SiloPart.Missiles, "missiles");
	public static Task<string> SiloWithARocketOnTop() => Silo(SiloPart.RocketPad, "rocket");

	static async Task<string> Silo(SiloPart top, string name)
	{
		Begin();
		var spot = Object.FindObjectsByType<Building_Normal_Residence>().First().transform.position;
		var silo = Object.Instantiate(Resources.Load<GameObject>("Buildings/Special/Special_Building_Missile_Silo"), spot, Quaternion.identity).GetComponent<Building_PublicService_MissileSilo>();
		await Awaitable.WaitForSecondsAsync(.5f);
		BuildRowSelection.Active.Select(silo.GetComponent<RowDepthStyle>().Row);
		Object.FindAnyObjectByType<CameraController>().FocusOn(silo.transform);
		await Awaitable.WaitForSecondsAsync(1.5f);
		var game = GameHandler.Instance;
		foreach (var part in new[] { SiloPart.Missiles, SiloPart.RocketPad, top })
		{
			log.AppendLine($"{part} {Call(silo, "TryInstall", part, game)}");
			await Finish(silo);
			await Shoot($"Silo-{name}-{((SiloSlots)Hidden(silo, "Slots")).Bays}");
			if (((SiloSlots)Hidden(silo, "Slots")).CanExpand)
			{
				log.AppendLine($"points {game.gamePoints} next bay {Call(silo, "TryUpgradeCore", game)} points {game.gamePoints}");
				await Awaitable.WaitForSecondsAsync(3f);
				await Shoot($"Silo-{name}-{((SiloSlots)Hidden(silo, "Slots")).Bays}-scaffold");
				await Finish(silo);
			}
		}
		if (top == SiloPart.Missiles)
			for (int i = 0; i < 2; i++)
			{
				game.MeteorHandler.SpawnMeteor(spot);
				for (int shot = 0; shot < 9; shot++)
				{
					await Awaitable.WaitForSecondsAsync(.25f);
					await Shoot($"Silo-{name}-launch-{i}{shot}");
				}
			}
		else
		{
			log.AppendLine($"rockets {Call(silo, "TryBuildRocket", game)} {Call(silo, "TryBuildRocket", game)}");
			Call(Hidden(silo, "Rockets"), "Advance", 19f);
			await Awaitable.WaitForSecondsAsync(2f);
			await Shoot($"Silo-{name}-ready");
			log.AppendLine("inside " + HouseInterior.Open(silo));
			await Awaitable.WaitForSecondsAsync(1.5f);
			await Shoot($"Silo-{name}-inside");
			Object.Destroy(Object.FindAnyObjectByType<HouseInterior>()?.gameObject);
		}
		await CopyBySaving(silo, name);
		log.AppendLine($"missiles {Hidden(Hidden(silo, "Missiles"), "Count")} worth {typeof(Building).Assembly.GetType("BuildingWorth").GetMethod("Of", Any).Invoke(null, new object[] { silo })}");
		Application.logMessageReceived -= Note;
		return log.Append("done").ToString();
	}

	static async Task CopyBySaving(Building_PublicService_MissileSilo silo, string name)
	{
		var saved = new Saving.SavedValues();
		Call(silo, "SaveUpgrades", saved);
		silo.gameObject.SetActive(false);
		var old = new Saving.SavedValues();
		old.Set("core", true);
		foreach (var values in new[] { old, saved })
		{
			var copy = Object.Instantiate(Resources.Load<GameObject>("Buildings/Special/Special_Building_Missile_Silo"), silo.transform.position, Quaternion.identity).GetComponent<Building_PublicService_MissileSilo>();
			await Awaitable.WaitForSecondsAsync(.5f);
			Call(copy, "LoadUpgrades", values);
			Call(copy, "ResumeWork", values);
			var slots = (SiloSlots)Hidden(copy, "Slots");
			log.AppendLine($"loaded bays {slots.Bays} parts {string.Join(" ", slots.Parts)} missiles {Hidden(Hidden(copy, "Missiles"), "Count")} front {copy.GetComponentInChildren<SpriteRenderer>().sprite.name}");
			if (values == saved)
			{
				Call(copy, "FitSpaceplane", slots.Parts[2] == SiloPart.RocketPad ? 2 : 1);
				await Awaitable.WaitForSecondsAsync(1f);
				await Shoot($"Silo-{name}-loaded");
			}
			Object.Destroy(copy.gameObject);
			await Awaitable.WaitForSecondsAsync(.5f);
		}
		silo.gameObject.SetActive(true);
	}

	static async Task AddModule(Building station, int module)
	{
		var kind = typeof(Building).Assembly.GetType("Buildings.StationModule");
		log.AppendLine($"module {module}: {Call(station, "TryAddModule", System.Enum.ToObject(kind, module), GameHandler.Instance)}");
		await Awaitable.WaitForSecondsAsync(1f);
		await Finish(station);
	}

	static async Task Finish(Building building)
	{
		if (building.GetComponent("UpgradeWork") is { } work)
			work.GetType().GetField("worked", Any).SetValue(work, 10000f);
		await Awaitable.WaitForSecondsAsync(2.5f);
	}

	static int LevelOf(Building building) => (int)(Hidden(building, "Level") ?? Hidden(Hidden(building, "Growth"), "Level"));

	static void Tell(Building building)
	{
		log.AppendLine($"level {LevelOf(building)} health {building.Health}/{building.MaxHealth} front {building.GetComponentInChildren<SpriteRenderer>().sprite.name}"
			+ $" worth {typeof(Building).Assembly.GetType("BuildingWorth").GetMethod("Of", Any).Invoke(null, new object[] { building })}"
			+ $" vans {Object.FindObjectsByType<MonoBehaviour>().Count(one => one.GetType().Name == "DeliveryVan")}");
		string actions = building is EmergencyStation ? "StationActions" : "LandmarkActions";
		if (building is not EmergencyStation && LevelOf(building) == 3)
			return;
		var action = (ContextAction)typeof(Building).Assembly.GetType(actions).GetMethod(building is EmergencyStation ? "Upgrade" : "Grow", Any)
			.Invoke(null, building is EmergencyStation ? new object[] { building } : new object[] { building, building });
		Describe(action, "  ");
	}

	static void Describe(ContextAction action, string indent)
	{
		log.AppendLine($"{indent}{action.Label} [{action.Detail}] available {action.IsAvailable}");
		foreach (var child in action.Children ?? new ContextAction[0])
			Describe(child, indent + "  ");
	}

	/// <summary>For the Travel level: every terminal and station grows twice, and the vehicles follow.</summary>
	public static async Task<string> Traffic()
	{
		Begin();
		Seats("before");
		for (int level = 2; level <= 3; level++)
		{
			foreach (var landmark in Object.FindObjectsByType<GrowingLandmark>())
			{
				if (landmark.GetType().Name == "SubwayStation")
					log.AppendLine(((string)Hidden(landmark, "NextBenefit")).Replace("\n", " / "));
				Call(landmark, "Grow");
				await Awaitable.WaitForSecondsAsync(.2f);
			}
			Seats("level " + level);
		}
		Object.FindObjectsByType<GrowingLandmark>().First(one => one.GetType().Name == "SubwayStation").Kill();
		await Awaitable.WaitForSecondsAsync(1f);
		Seats("one station gone");
		Application.logMessageReceived -= Note;
		return log.Append("done").ToString();
	}

	/// <summary>The menu and the questions before an upgrade, as the player sees them.</summary>
	public static async Task<string> Menus()
	{
		Begin();
		foreach (var type in new[] { "Hospital", "Factory", "SubwayStation", "Harbor" })
		{
			var building = Object.FindObjectsByType<Building>().FirstOrDefault(one => one.GetType().Name.EndsWith(type) && one is EmergencyStation or GrowingLandmark && one.name.Contains(type));
			if (building == null)
			{
				log.AppendLine("no " + type);
				continue;
			}
			if (building is EmergencyStation)
				Call(building, "EnlargeCore");
			BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
			Object.FindAnyObjectByType<CameraController>().FocusOn(building.transform);
			await Awaitable.WaitForSecondsAsync(2f);
			Object.FindAnyObjectByType<WorldTapSelector>().Selection.Select(building.gameObject);
			await Awaitable.WaitForSecondsAsync(1f);
			Press("Upgrade");
			await Awaitable.WaitForSecondsAsync(.5f);
			await Shoot($"menu-{type}");
			if (building is not EmergencyStation)
				continue;
			Press("Level 3");
			await Awaitable.WaitForSecondsAsync(.5f);
			await Shoot($"menu-{type}-question");
		}
		Application.logMessageReceived -= Note;
		return log.Append("done").ToString();
	}

	static void Press(string label)
	{
		var view = Object.FindObjectsByType<MonoBehaviour>().First(one => one.GetType().Name == "ArcMenuView");
		var arch = view.GetType().GetField("arch", Any)?.GetValue(view) ?? Hidden(view, "arch");
		foreach (string ring in new[] { "primary", "secondary" })
			foreach (var button in (System.Collections.IEnumerable)arch.GetType().GetField(ring, Any).GetValue(arch))
				if (((ContextAction)Hidden(button, "Action")).Label == label)
				{
					Call(arch, "Press", button);
					return;
				}
		log.AppendLine("no button " + label);
	}

	/// <summary>The longest trains at a platform.</summary>
	public static async Task<string> LongTrain()
	{
		Begin();
		var city = typeof(Building).Assembly.GetType("PlanetDistricts").GetProperty("Current", Any).GetValue(null);
		var subway = Hidden(city, "Subway");
		var network = (TransitNetwork)Hidden(subway, "Network");
		foreach (var landmark in Object.FindObjectsByType<GrowingLandmark>())
			if (landmark.GetType().Name == "SubwayStation" && (int)Hidden(landmark, "Level") < 3)
				Call(landmark, "Grow");
		for (int i = 0; i < 200 && network.Trains[0].At == null; i++)
			await Awaitable.NextFrameAsync();
		var frame = (PlanetFrame)Hidden(Hidden(city, "Planet"), "Frame");
		Object.FindAnyObjectByType<CameraController>().FocusOn((Vector3)frame.ToWorld(new PlanetCoord(network.Trains[0].Arc, -1.7f)));
		await Awaitable.WaitForSecondsAsync(3f);
		await Shoot("train");
		Application.logMessageReceived -= Note;
		return log.Append("done").ToString();
	}

	/// <summary>The vans of a factory that was loaded at level 3.</summary>
	public static async Task<string> Vans()
	{
		Begin();
		foreach (var old in Object.FindObjectsByType<Factory>())
			Object.Destroy(old.gameObject);
		await Awaitable.WaitForSecondsAsync(.5f);
		var shop = Object.FindObjectsByType<Building_Normal_Service>().OrderByDescending(one => (bool)Hidden(one, "Open")).First();
		log.AppendLine($"{shop.name} open {Hidden(shop, "Open")}");
		var factory = Object.Instantiate(Resources.Load<GameObject>("Buildings/Landmarks/Factory"), shop.transform.position, Quaternion.identity).GetComponent<Factory>();
		Call(Hidden(factory, "Growth"), "Restore", 3);
		await Awaitable.WaitForSecondsAsync(1f);
		foreach (object goods in System.Enum.GetValues(Hidden(factory, "Product").GetType()))
			if (Call(factory, "NextCustomer") == null)
				Call(factory, "Make", goods);
		log.AppendLine($"running {Hidden(factory, "Running")} makes {Hidden(factory, "Product")} for {Call(factory, "NextCustomer")}");
		for (int i = 0; i < 6; i++)
		{
			await Awaitable.WaitForSecondsAsync(3f);
			log.AppendLine(string.Join(" ", Object.FindObjectsByType<SpriteRenderer>().Where(one => one.name == "Delivery van").Select(one => one.enabled ? one.transform.position.ToString() : "parked")));
		}
		Application.logMessageReceived -= Note;
		return log.Append("done").ToString();
	}

	static void Seats(string when)
	{
		var city = typeof(Building).Assembly.GetType("PlanetDistricts").GetProperty("Current", Any).GetValue(null);
		var network = (TransitNetwork)Hidden(Hidden(city, "Subway"), "Network");
		log.AppendLine($"{when}: trains {string.Join(", ", network.Trains.Select(train => $"{train.Seats.Count} seats {train.Carriages} carriages"))}"
			+ $" stairs {string.Join(", ", network.Stops.Select(stop => stop.StairSeconds))}");
		foreach (var terminal in Object.FindObjectsByType<GrowingLandmark>())
			if (terminal.GetType().Name is "Harbor" or "Airport" && Hidden(terminal, "Route") is { } route)
				log.AppendLine($"  {terminal.name} {((TransitTrain)Hidden(route, "Vehicle"))?.Seats.Count}");
	}

	static void Begin()
	{
		log.Clear();
		Application.logMessageReceived += Note;
		GameHandler.Instance.AddGamePoints(500);
	}

	static void Note(string text, string trace, LogType kind)
	{
		if (kind is LogType.Error or LogType.Exception)
			log.AppendLine($"{kind}: {text} {string.Join(" | ", trace.Split('\n').Take(3))}");
	}

	static object Hidden(object on, string name)
	{
		for (var type = on.GetType(); type != null; type = type.BaseType)
			if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property)
				return property.GetValue(on);
		return null;
	}

	static object Call(object on, string name, params object[] with)
	{
		for (var type = on.GetType(); type != null; type = type.BaseType)
			if (type.GetMethod(name, Any | BindingFlags.DeclaredOnly) is { } method)
				return method.Invoke(on, with);
		return null;
	}

	static async Task Shoot(string name)
	{
		await Awaitable.EndOfFrameAsync();
		var picture = ScreenCapture.CaptureScreenshotAsTexture();
		System.IO.File.WriteAllBytes($"Temp/levels-{name}.png", picture.EncodeToPNG());
		Object.Destroy(picture);
	}
}
