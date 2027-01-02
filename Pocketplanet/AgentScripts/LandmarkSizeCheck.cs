using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Looks at every landmark that starts small, in Play Mode: small, inside, on fire, its construction site, behind its scaffolding and grown.
// Loaded() is for a city opened by OldCityCheck. Pictures land in Temp/landmark-size-*.png.
public static class LandmarkSizeCheck
{
	const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
	static readonly StringBuilder log = new();

	public static Task<string> Harbor() => Life("Harbor");
	public static Task<string> Airport() => Life("Airport");
	public static Task<string> Factory() => Life("Factory");
	public static Task<string> Subway() => Life("SubwayStation");

	static async Task<string> Life(string name)
	{
		Begin();
		var landmark = Stand(name);
		await Look(landmark.gameObject, name + "-small");
		HouseInterior.Open(landmark);
		await Awaitable.WaitForSecondsAsync(1.5f);
		await Shoot(name + "-inside");
		Object.Destroy(Object.FindAnyObjectByType<HouseInterior>()?.gameObject);
		landmark.StartFire();
		await Awaitable.WaitForSecondsAsync(3f);
		await Shoot(name + "-fire");
		landmark.StopFire();
		await Awaitable.WaitForSecondsAsync(.5f);
		log.AppendLine($"{name}: paid {Call(Hidden(landmark, "Growth"), "TryGrow", GameHandler.Instance)} health {landmark.Health}/{landmark.MaxHealth}");
		await Awaitable.WaitForSecondsAsync(4f);
		await Shoot(name + "-scaffold");
		var work = landmark.GetComponent("UpgradeWork");
		work.GetType().GetField("worked", Any).SetValue(work, 10000f);
		await Awaitable.WaitForSecondsAsync(3f);
		await Shoot(name + "-grown");
		log.AppendLine($"{name}: small {landmark.IsSmall} health {landmark.Health}/{landmark.MaxHealth} front {Front(landmark)}");
		Object.Destroy(landmark.gameObject);
		return End();
	}

	public static async Task<string> Sites()
	{
		Begin();
		foreach (var name in new[] { "Factory", "SubwayStation", "Airport", "Harbor" })
		{
			GameHandler.Instance.ConstructionHandler.CreateNewBuildingsAtRandomPosition(Prefab(name), 1);
			var site = Object.FindObjectsByType<Building_ConstructionSite>().FirstOrDefault(one => one.buildingPrefab.name == name);
			log.AppendLine($"{name}: site {site != null}");
			if (site == null)
				continue;
			await Awaitable.WaitForSecondsAsync(3f);
			await Look(site.gameObject, name + "-site");
		}
		return End();
	}

	public static async Task<string> Loaded()
	{
		Begin();
		foreach (var landmark in Object.FindObjectsByType<GrowingLandmark>())
		{
			string row = landmark.GetComponent<RowDepthStyle>().Row.ToString();
			await Look(landmark.gameObject, $"loaded-{Front(landmark)}-{row}");
			log.AppendLine($"{landmark.name} {row} {Front(landmark)} small {landmark.IsSmall} health {landmark.Health}/{landmark.MaxHealth}");
		}
		return End();
	}

	// For the Travel level: who waits in the small terminals, and whether ship, plane and train carry people.
	public static Task<string> ByTrain() => Riders("SubwayStation");
	public static Task<string> ByShip() => Riders("Harbor");
	public static Task<string> ByPlane() => Riders("Airport");

	static async Task<string> Riders(string only)
	{
		Begin();
		foreach (var building in Object.FindObjectsByType<Building>().Where(one => one is Bridge or GrowingLandmark && !one.name.StartsWith(only)))
			building.Kill();
		await Awaitable.WaitForSecondsAsync(1f);
		var terminals = Object.FindObjectsByType<GrowingLandmark>().Where(one => one.name.StartsWith(only)).OrderBy(one => one.name).ToList();
		var waiting = terminals.ToDictionary(one => one, _ => 0);
		int riding = 0, arrived = 0;
		var before = new System.Collections.Generic.HashSet<Citizens.CitizenBehaviour>();
		Time.timeScale = 8f;
		for (int i = 0; i < 20; i++)
		{
			await Awaitable.WaitForSecondsAsync(8f);
			foreach (var terminal in terminals)
				if (Hidden(terminal, "WaitingRoom") is { } room)
					waiting[terminal] = Mathf.Max(waiting[terminal], (int)Hidden(room, "Taken"));
			var now = WorldObjects.People.Where(one => one != null && (bool)Hidden(Hidden(one, "Travel"), "Riding")).ToHashSet();
			riding = Mathf.Max(riding, now.Count);
			arrived += before.Count(one => one != null && !now.Contains(one));
			before = now;
		}
		Time.timeScale = 1f;
		foreach (var pair in waiting)
			log.AppendLine($"{pair.Key.name} {Front(pair.Key)} waiting at most {pair.Value}");
		log.AppendLine($"riding at most {riding}, arrived {arrived}");
		return End();
	}

	static object Hidden(object on, string name)
	{
		for (var type = on.GetType(); type != null; type = type.BaseType)
			if (type.GetProperty(name, Any | BindingFlags.DeclaredOnly) is { } property)
				return property.GetValue(on);
		return null;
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

	static GameObject Prefab(string name) => Resources.Load<GameObject>("Buildings/Landmarks/" + name);
	static GrowingLandmark Stand(string name) => Object.Instantiate(Prefab(name), Spot(), Quaternion.identity).GetComponent<GrowingLandmark>();
	static Vector3 Spot() => Object.FindObjectsByType<Building_Normal_Residence>().First().transform.position;
	static string Front(Building landmark) => landmark.GetComponentInChildren<SpriteRenderer>().sprite.name;
	static object Call(object on, string name, params object[] with) => on.GetType().GetMethod(name, Any).Invoke(on, with);

	static async Task Look(GameObject at, string picture)
	{
		await Awaitable.WaitForSecondsAsync(.5f);
		BuildRowSelection.Active.Select(at.GetComponent<RowDepthStyle>().Row);
		Object.FindAnyObjectByType<CameraController>().FocusOn(at.transform);
		await Awaitable.WaitForSecondsAsync(1.5f);
		await Shoot(picture);
	}

	static async Task Shoot(string name)
	{
		await Awaitable.EndOfFrameAsync();
		var picture = ScreenCapture.CaptureScreenshotAsTexture();
		System.IO.File.WriteAllBytes($"Temp/landmark-size-{name}.png", picture.EncodeToPNG());
		Object.Destroy(picture);
	}
}
