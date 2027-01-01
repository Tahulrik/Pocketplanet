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

	public static Task<string> Harbor() => Life("Landmarks/Harbor");
	public static Task<string> Airport() => Life("Landmarks/Airport");
	public static Task<string> Factory() => Life("Landmarks/Factory");
	public static Task<string> Subway() => Life("Landmarks/SubwayStation");
	public static Task<string> Fire() => Life("Special/Special_Building_BrandStation");
	public static Task<string> Hospital() => Life("Special/Special_Building_Hospital_White");
	public static Task<string> Police() => Life("Special/Special_Building_Politi");
	public static Task<string> Military() => Life("Special/Special_Building_MilitaryBase");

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
			log.AppendLine($"paid {Call(building, station ? "TryUpgradeCore" : "TryGrow", GameHandler.Instance)}");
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
		log.AppendLine("inside " + HouseInterior.Open(building));
		await Awaitable.WaitForSecondsAsync(1.5f);
		await Shoot($"{name}-3-inside");
		Object.Destroy(Object.FindAnyObjectByType<HouseInterior>()?.gameObject);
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

	static void Tell(Building building)
	{
		log.AppendLine($"level {Hidden(building, "Level")} health {building.Health}/{building.MaxHealth} front {building.GetComponentInChildren<SpriteRenderer>().sprite.name}"
			+ $" worth {typeof(Building).Assembly.GetType("BuildingWorth").GetMethod("Of", Any).Invoke(null, new object[] { building })}"
			+ $" vans {Object.FindObjectsByType<MonoBehaviour>().Count(one => one.GetType().Name == "DeliveryVan")}");
		string actions = building is EmergencyStation ? "StationActions" : "LandmarkActions";
		if (building is GrowingLandmark && (int)Hidden(building, "Level") == 3)
			return;
		var action = (ContextAction)typeof(Building).Assembly.GetType(actions).GetMethod(building is EmergencyStation ? "Upgrade" : "Grow", Any)
			.Invoke(null, new object[] { building });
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
		Call(factory, "ShowLevel", 3);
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
