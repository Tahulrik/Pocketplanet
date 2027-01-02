using System.Reflection;
using System.Threading.Tasks;
using Buildings;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

public static class WealthCheck
{
	const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		foreach (var path in new[] { "SmallHouses/Building_Small_001", "Special/Building_Normal_Store_Donut" })
		{
			var building = Object.Instantiate(Resources.Load<GameObject>("Buildings/" + path)).GetComponent<Building>();
			await Awaitable.WaitForSecondsAsync(.6f);
			BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
			if (!HouseInterior.Open(building))
				return "Could not open " + path;
			var wealth = typeof(Building).GetProperty("Wealth", Any).GetValue(building);
			string name = path.Substring(path.IndexOf('/') + 1);
			for (int level = 0; level <= 4; level++)
			{
				wealth.GetType().GetProperty("Value").SetValue(wealth, level * 50f - 100);
				await Awaitable.WaitForSecondsAsync(1f);
				ScreenCapture.CaptureScreenshot($"Temp/wealth-{name}-{level}.png");
				await Awaitable.WaitForSecondsAsync(.3f);
			}
			Object.Destroy(Object.FindAnyObjectByType<HouseInterior>().gameObject);
			await Awaitable.WaitForSecondsAsync(.3f);
			building.Kill();
			await Awaitable.WaitForSecondsAsync(.3f);
		}
		return "Captured";
	}

	public static string Survey()
	{
		var growth = typeof(Building).Assembly.GetType("Buildings.WealthGrowth").GetMethod("Describe", BindingFlags.Static | BindingFlags.Public);
		var text = $"t {Time.time:0}\n";
		foreach (var building in Object.FindObjectsByType<Building>())
		{
			var wealth = typeof(Building).GetProperty("Wealth", Any).GetValue(building);
			text += $"{building.name}: {wealth.GetType().GetProperty("Value").GetValue(wealth):0.00} {growth.Invoke(null, new object[] { building })}\n";
		}
		return text;
	}

	public static async Task<string> Info()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		var building = GameObject.Find("Building_Normal_Store_Hardware");
		BuildRowSelection.Active.Select(building.GetComponent<RowDepthStyle>().Row);
		GameHandler.Instance.CameraController.FocusOn(building.transform);
		await Awaitable.WaitForSecondsAsync(1.5f);
		Object.FindAnyObjectByType<WorldTapSelector>().Selection.Select(building);
		await Awaitable.WaitForSecondsAsync(1f);
		foreach (var action in new BuildingActionProvider().ActionsFor(building))
			if (action.Label == "Info")
				action.Execute(Object.FindAnyObjectByType<ArcMenuView>());
		await Awaitable.WaitForSecondsAsync(.4f);
		ScreenCapture.CaptureScreenshot("Temp/wealth-info.png");
		await Awaitable.WaitForSecondsAsync(.3f);
		return "Captured";
	}
}
