using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Taps a house, shops, a station and a plant in Play Mode, with and without power. Pictures go to Temp/needs-*.png.
public static class NeedIconsCheck
{
	const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
	static readonly List<string> log = new();
	static string prefix;

	static WorldTapSelector Selector => Object.FindAnyObjectByType<WorldTapSelector>();

	public static Task<string> Run() => Play("");

	public static async Task<string> RunLandscape()
	{
		UnityEditor.PlayModeWindow.GetRenderingResolution(out uint width, out uint height);
		UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1600, 900, "Landscape check");
		await Task.Delay(500);
		try { return await Play("wide-"); }
		finally { UnityEditor.PlayModeWindow.SetCustomRenderingResolution(width, height, "Portrait"); }
	}

	static async Task<string> Play(string name)
	{
		if (!Application.isPlaying)
			return "skipped: not playing";
		prefix = name;
		log.Clear();
		try { await Steps(); }
		catch (Exception problem) { log.Add("STOPPED " + problem); }
		log.Add("done");
		return string.Join("\n", log);
	}

	static async Task Steps()
	{
		GameHandler.Instance.AddGamePoints(20);
		for (float end = Time.realtimeSinceStartup + 15f; Time.realtimeSinceStartup < end && Object.FindAnyObjectByType<Building_Normal_Residence>() == null;)
			await Awaitable.NextFrameAsync();
		await Awaitable.WaitForSecondsAsync(1f);
		var buildings = Object.FindObjectsByType<Building>().Where(one => one.isActiveAndEnabled).ToArray();
		log.Add(string.Join(", ", buildings.Select(one => one.name)));
		await Show("home", buildings.OfType<Building_Normal_Residence>().First(), true);
		await Show("shop", buildings.OfType<Building_Normal_Service>().First(), true);
		await Show("plant", buildings.OfType<UtilityPlant>().First(one => one.Service == UtilityKind.Power), true);
		var shops = buildings.OfType<Building_Normal_Service>().ToArray();
		Time.timeScale = 6f;
		for (float end = Time.realtimeSinceStartup + 40f; Time.realtimeSinceStartup < end && !(buildings.OfType<UtilityPlant>().All(AtWork) && shops.Any(AtWork));)
			await Awaitable.NextFrameAsync();
		Time.timeScale = 1f;
		await Show("working", shops.FirstOrDefault(AtWork) ?? shops[0], true);
		await Show("goods", shops.OfType<Building_Normal_Service_Store>().First(one => one.name.Contains("Electric")), true);
		foreach (var plant in buildings.OfType<UtilityPlant>().Where(one => one.Service == UtilityKind.Power))
			plant.gameObject.SetActive(false);
		await Show("dark", buildings.OfType<Building_Normal_Service>().First(), true);
	}

	static bool AtWork(Building place)
	{
		var staff = typeof(Building).GetProperty("Staff", Hidden).GetValue(place);
		return staff != null && (bool)staff.GetType().GetProperty("AnyoneAtWork").GetValue(staff);
	}

	static async Task Show(string name, Building building, bool info)
	{
		Selector.Selection.Clear();
		BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
		GameHandler.Instance.CameraController.FocusOn(building.transform);
		await Awaitable.WaitForSecondsAsync(2f);
		Selector.Selection.Select(building.gameObject);
		await Awaitable.WaitForSecondsAsync(1f);
		await Picture(name);
		var needs = (System.Collections.IEnumerable)typeof(Building).Assembly.GetType("Buildings.BuildingNeeds").GetMethod("Of", Hidden).Invoke(null, new object[] { building });
		log.Add(name + ": " + string.Join(", ", needs.Cast<object>().Select(one =>
			one.GetType().GetProperty("Kind").GetValue(one) + " " + one.GetType().GetProperty("Level").GetValue(one))));
		if (!info)
			return;
		var button = Selector.transform.Find("ArcMenuCanvas/ArcMenu").GetComponentsInChildren<Button>().First(one => one.name == "Info");
		button.onClick.Invoke();
		await Awaitable.WaitForSecondsAsync(.3f);
		await Picture(name + "-info");
	}

	static async Task Picture(string name)
	{
		ScreenCapture.CaptureScreenshot($"Temp/needs-{prefix}{name}.png");
		await Awaitable.WaitForSecondsAsync(.3f);
	}
}
