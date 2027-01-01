using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using Saving;
using UnityEngine;
using Object = UnityEngine.Object;

// Looks at every station in Play Mode: small, inside, its construction site, behind its scaffolding, grown with garage and helipad,
// and loaded from a save of before they started small. Pictures land in Temp/station-size-*.png.
public static class StationSizeCheck
{
	const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
	static readonly string[] Stations = { "BrandStation", "Hospital_White", "Politi", "MilitaryBase" };
	static readonly StringBuilder log = new();

	public static async Task<string> Small()
	{
		Begin();
		foreach (var name in Stations)
		{
			var station = Stand(name);
			await Look(station.gameObject, name + "-small");
			log.AppendLine($"{name}: picture {Width(station):0.00} plot {station.GetComponent<PlanetOccupant>().Placement?.Range.Length:0.00} footprint {PlanetFootprint.For(station.gameObject).Width:0.00}");
			HouseInterior.Open(station);
			await Awaitable.WaitForSecondsAsync(1.5f);
			await Shoot(name + "-inside");
			Object.Destroy(Object.FindAnyObjectByType<HouseInterior>()?.gameObject);
			await Awaitable.WaitForSecondsAsync(.5f);
			Object.Destroy(station.gameObject);
		}
		return End();
	}

	public static async Task<string> Growing()
	{
		Begin();
		foreach (var name in Stations)
		{
			var station = Stand(name);
			await Look(station.gameObject, null);
			log.AppendLine($"{name}: paid {Call(station, "TryUpgradeCore", GameHandler.Instance)}");
			await Awaitable.WaitForSecondsAsync(4f);
			await Shoot(name + "-scaffold");
			Finish(station);
			await Awaitable.WaitForSecondsAsync(2f);
			foreach (var module in System.Enum.GetValues(Hidden("StationModule")))
			{
				log.AppendLine($"{module} {Call(station, "TryAddModule", module, GameHandler.Instance)}");
				Finish(station);
				await Awaitable.WaitForSecondsAsync(.3f);
			}
			await Awaitable.WaitForSecondsAsync(2f);
			await Shoot(name + "-grown");
			Object.Destroy(station.gameObject);
		}
		return End();
	}

	public static async Task<string> Sites()
	{
		Begin();
		foreach (var name in Stations)
		{
			GameHandler.Instance.ConstructionHandler.CreateNewBuildingsAtRandomPosition(Prefab(name), 1);
			var site = Object.FindObjectsByType<Building_ConstructionSite>().First(one => one.buildingPrefab.name == Prefab(name).name);
			await Awaitable.WaitForSecondsAsync(6f);
			await Look(site.gameObject, name + "-site");
		}
		return End();
	}

	public static async Task<string> FromOldSaves()
	{
		Begin();
		foreach (bool upgraded in new[] { false, true })
		{
			var station = Object.Instantiate(Prefab("Politi"), Spot(), Quaternion.identity).GetComponent<EmergencyStation>();
			var record = new SavedValues();
			record.Set("core", upgraded);
			Call(station, "Prepare", record);
			await Awaitable.WaitForSecondsAsync(.5f);
			Call(station, "LoadUpgrades", record);
			await Look(station.gameObject, "old-" + upgraded);
			log.AppendLine($"upgraded {upgraded}: {station.GetComponentInChildren<SpriteRenderer>().sprite.name} {Width(station):0.00}");
			Object.Destroy(station.gameObject);
		}
		return End();
	}

	// For a loaded city (OldCityCheck.Stations) in which a small house stands to the left of each new station.
	public static async Task<string> Loaded()
	{
		Begin();
		foreach (var station in Object.FindObjectsByType<EmergencyStation>())
		{
			bool small = (bool)typeof(EmergencyStation).GetProperty("IsSmall", Any).GetValue(station);
			await Look(station.gameObject, (small ? "beside-" : "loaded-") + station.name.Replace("(Clone)", ""));
			log.AppendLine($"{station.name} {station.GetComponentInChildren<SpriteRenderer>().sprite.name} small {small}");
		}
		return End();
	}

	static void Begin()
	{
		log.Clear();
		Application.logMessageReceived += Note;
		GameHandler.Instance.AddGamePoints(500);
	}

	static string End()
	{
		Application.logMessageReceived -= Note;
		return log.Append("done").ToString();
	}

	static void Note(string text, string trace, LogType kind)
	{
		if (kind is LogType.Error or LogType.Exception)
			log.AppendLine($"{kind}: {text} {string.Join(" | ", trace.Split('\n').Take(3))}");
	}

	static GameObject Prefab(string name) => Resources.Load<GameObject>("Buildings/Special/Special_Building_" + name);
	static EmergencyStation Stand(string name) => Object.Instantiate(Prefab(name), Spot(), Quaternion.identity).GetComponent<EmergencyStation>();
	static Vector3 Spot() => Object.FindObjectsByType<Building_Normal_Residence>().First().transform.position;
	static float Width(EmergencyStation station) => station.GetComponentInChildren<SpriteRenderer>().sprite.bounds.size.x;
	static object Call(object on, string name, params object[] with) => on.GetType().GetMethod(name, Any).Invoke(on, with);

	static System.Type Hidden(string name) => typeof(EmergencyStation).Assembly.GetType("Buildings." + name);

	static void Finish(EmergencyStation station)
	{
		var work = station.GetComponent("UpgradeWork");
		work.GetType().GetField("worked", Any).SetValue(work, 10000f);
	}

	static async Task Look(GameObject at, string picture)
	{
		await Awaitable.WaitForSecondsAsync(.5f);
		BuildRowSelection.Active.Select(at.GetComponent<RowDepthStyle>().Row);
		Object.FindAnyObjectByType<CameraController>().FocusOn(at.transform);
		await Awaitable.WaitForSecondsAsync(1.5f);
		if (picture != null)
			await Shoot(picture);
	}

	static async Task Shoot(string name)
	{
		await Awaitable.EndOfFrameAsync();
		var picture = ScreenCapture.CaptureScreenshotAsTexture();
		System.IO.File.WriteAllBytes($"Temp/station-size-{name}.png", picture.EncodeToPNG());
		Object.Destroy(picture);
	}
}
