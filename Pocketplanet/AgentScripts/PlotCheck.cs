using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Looks at the plots in Play Mode: the build cards, every shop type on every plot, the inside of every home.
// Pictures land in Temp/plots-*.png, findings in the result.
public static class PlotCheck
{
	static readonly StringBuilder log = new();

	sealed class Menu : IContextMenu
	{
		public void ShowInfo(string text) => log.AppendLine("info: " + text);
		public void Close() { }
	}

	public static async Task<string> Cards()
	{
		log.Clear();
		var menu = Object.FindObjectsByType<Button>(FindObjectsInactive.Exclude).First(b => b.name == "BuildingMenu");
		var drawer = menu.GetComponent<TriggerButtonSetup>().Panel.GetComponent<Animator>();
		if (!drawer.GetBool("Trigger"))
			menu.onClick.Invoke();
		await Awaitable.WaitForSecondsAsync(1f);
		foreach (var filter in new[] { "All", "Homes", "Shops" })
		{
			var button = GameObject.Find("Filters").transform.Find(filter);
			if (button == null) { log.AppendLine("no filter " + filter); continue; }
			button.GetComponent<Button>().onClick.Invoke();
			await Shoot("cards-" + filter.ToLower());
			log.AppendLine(filter + ": " + string.Join(", ", Object.FindObjectsByType<DragObjectToWorld>(FindObjectsInactive.Exclude).Select(c => c.name)));
		}
		return log.ToString();
	}

	public static async Task<string> Insides()
	{
		log.Clear();
		Application.logMessageReceived += Note;
		GameHandler.Instance.AddGamePoints(500);
		var homes = Resources.LoadAll<GameObject>("Buildings").Where(p => p.TryGetComponent<Building_Normal_Residence>(out _) && p.name.EndsWith("1"));
		foreach (var prefab in homes.Concat(Resources.LoadAll<GameObject>("Buildings/Plots").Where(p => p.name.StartsWith("Shop"))))
			await Look(prefab);
		Application.logMessageReceived -= Note;
		return log.Append("done").ToString();
	}

	// Every front a shop can have on a plot and its boarded up state, side by side.
	public static async Task<string> Row()
	{
		log.Clear();
		Application.logMessageReceived += Note;
		var camera = Camera.main;
		var stage = new GameObject("Stage");
		float x = 0f;
		var made = new System.Collections.Generic.List<GameObject>();
		foreach (var prefab in Resources.LoadAll<GameObject>("Buildings/Plots").Where(p => p.name.EndsWith("_1") || p.name.StartsWith("Shop")))
		{
			var building = Object.Instantiate(prefab);
			made.Add(building);
			await Awaitable.WaitForSecondsAsync(.2f);
			building.GetComponent<Building>().TryAbandon();
		}
		await Awaitable.WaitForSecondsAsync(.5f);
		foreach (var one in made)
		{
			camera.GetComponentInParent<CameraController>()?.FocusOn(one.transform);
			await Awaitable.WaitForSecondsAsync(.6f);
			await Shoot("closed-" + one.name.Replace("(Clone)", ""));
			Object.Destroy(one);
		}
		Object.Destroy(stage);
		Application.logMessageReceived -= Note;
		return log.Append("done " + x).ToString();
	}

	// The menus of a new shop and a new home, and their construction sites.
	public static async Task<string> Menus()
	{
		log.Clear();
		Application.logMessageReceived += Note;
		GameHandler.Instance.AddGamePoints(500);
		foreach (var name in new[] { "Shop_Wide", "Shop_Small", "House_Medium_1" })
		{
			var building = Object.Instantiate(Resources.Load<GameObject>("Buildings/Plots/" + name));
			await Awaitable.WaitForSecondsAsync(.5f);
			BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
			var selector = Object.FindAnyObjectByType<WorldTapSelector>();
			Object.FindAnyObjectByType<CameraController>().FocusOn(building.transform);
			selector.Selection.Select(building);
			await Awaitable.WaitForSecondsAsync(1.2f);
			await Shoot("menu-" + name);
			foreach (var label in name.StartsWith("Shop") ? new[] { "Trade", "Upgrade" } : new[] { "Look" })
			{
				var text = selector.GetComponentsInChildren<Text>().FirstOrDefault(t => t.text == label);
				if (text == null) { log.AppendLine("no button " + label + ": " + string.Join(",", selector.GetComponentsInChildren<Text>().Select(t => t.text))); continue; }
				text.GetComponentInParent<Button>().onClick.Invoke();
				await Awaitable.WaitForSecondsAsync(.7f);
				await Shoot($"menu-{name}-{label}");
				text.GetComponentInParent<Button>().onClick.Invoke();
				await Awaitable.WaitForSecondsAsync(.4f);
			}
			selector.Selection.Clear();
			Object.Destroy(building);
			await Awaitable.WaitForSecondsAsync(.3f);
		}
		foreach (var name in new[] { "Shop_Small", "Shop_Medium", "Shop_Wide", "House_Medium_1", "House_Wide_1" })
		{
			Check(GameHandler.Instance.ConstructionHandler, name);
			var site = Object.FindObjectsByType<Building_ConstructionSite>().First(s => s.buildingPrefab.name == name);
			BuildRowSelection.Active.Select(site.GetComponent<RowDepthStyle>().Row);
			Object.FindAnyObjectByType<CameraController>().FocusOn(site.transform);
			await Awaitable.WaitForSecondsAsync(1.5f);
			await Shoot("site-" + name);
		}
		Application.logMessageReceived -= Note;
		return log.Append("done").ToString();
	}

	static void Check(ConstructionHandler handler, string name) =>
		handler.CreateNewBuildingsAtRandomPosition(Resources.Load<GameObject>("Buildings/Plots/" + name), 1);

	/// Builds a street of homes that all start from the same plan and lists the looks they get.
	public static string Street()
	{
		var handler = GameHandler.Instance.ConstructionHandler;
		var plan = Resources.Load<GameObject>("Buildings/Plots/House_Medium_1");
		handler.CreateNewBuildingsAtRandomPosition(plan, 12);
		var frame = PocketPlanet.Planet.PlanetHost.Active.Planet.Frame;
		return string.Join(", ", Object.FindObjectsByType<Building_ConstructionSite>()
			.Select(site => (site.GetComponent<PocketPlanet.Planet.PlanetOccupant>().Row, frame.ToCoord(site.transform.position).Arc, site.buildingPrefab.name))
			.OrderBy(site => site.Row).ThenBy(site => site.Arc).Select(site => $"{site.Row} {site.Arc:0.0} {site.name}"));
	}

	static async Task Look(GameObject prefab)
	{
		var building = Object.Instantiate(prefab).GetComponent<Building>();
		await Awaitable.WaitForSecondsAsync(.4f);
		BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
		try
		{
			var actions = new BuildingActionProvider().ActionsFor(building.gameObject);
			log.AppendLine($"{prefab.name}: {string.Join(", ", actions.Select(a => a.Label))}");
			actions.First(a => a.Label == "Inside").Execute(new Menu());
			await Awaitable.WaitForSecondsAsync(.8f);
			await Shoot("in-" + prefab.name);
			Object.Destroy(GameObject.Find("House interior") ?? Object.FindAnyObjectByType<HouseInterior>()?.gameObject);
		}
		catch (Exception e) { log.AppendLine($"FAILED {prefab.name}: {e}"); }
		await Awaitable.WaitForSecondsAsync(.5f);
		Object.Destroy(building.gameObject);
	}

	static void Note(string text, string trace, LogType kind)
	{
		if (kind is LogType.Error or LogType.Exception)
			log.AppendLine($"{kind}: {text} {trace.Split('\n').FirstOrDefault()}");
	}

	static async Task Shoot(string name)
	{
		await Awaitable.NextFrameAsync();
		await Awaitable.EndOfFrameAsync();
		var picture = ScreenCapture.CaptureScreenshotAsTexture();
		File.WriteAllBytes($"Temp/plots-{name}.png", picture.EncodeToPNG());
		Object.Destroy(picture);
	}
}
