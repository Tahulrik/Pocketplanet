using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Selects the tallest and widest buildings and a citizen in Play Mode, close by and zoomed out. Pictures go to Temp/round-*.png.
public static class RoundMenuCheck
{
	static readonly List<string> log = new();
	static string prefix;

	static WorldTapSelector Selector => Object.FindAnyObjectByType<WorldTapSelector>();
	static CameraController Rig => GameHandler.Instance.CameraController;

	public static Task<string> Run() => Play("");

	public static async Task<string> RunLandscape()
	{
		UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1600, 900, "Landscape check");
		await Task.Delay(500);
		try { return await Play("wide-"); }
		finally { UnityEditor.PlayModeWindow.SetCustomRenderingResolution(1080, 1920, "Portrait"); }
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
		for (float end = Time.realtimeSinceStartup + 15f; Time.realtimeSinceStartup < end && Object.FindAnyObjectByType<Building_Normal_Residence>() == null;)
			await Awaitable.NextFrameAsync();
		await Awaitable.WaitForSecondsAsync(3f);
		var buildings = Object.FindObjectsByType<Building>().Where(one => one.isActiveAndEnabled && one is not Bridge && one.GetComponent<RowDepthStyle>() != null).ToArray();
		var tallest = buildings.OrderByDescending(one => WorldPicker.VisibleBounds(one.gameObject).size.magnitude).OfType<Building_Normal_Residence>().First();
		var widest = buildings.First(one => one.name.Contains("Hospital"));
		log.Add($"tallest {tallest.name} of {buildings.Length}");
		if (buildings.Length < 15)
			return;
		tallest.Health = tallest.MaxHealth * .75f;
		widest.Health = widest.MaxHealth * .35f;
		await Show("tower", tallest);
		await Zoomed("tower", tallest);
		await Show("wide", widest);
		await Zoomed("wide", widest);
		BuildRowSelection.Active.Select(tallest.GetComponent<RowDepthStyle>().Row);
		await Awaitable.WaitForSecondsAsync(6f);
		var person = Object.FindObjectsByType<CitizenBehaviour>().FirstOrDefault(one => one is Citizen_Civilian && WorldPicker.IsPickable(one.gameObject));
		if (person == null)
			log.Add("nobody outside");
		else
		{
			person.stats.Health = person.stats.MaxHealth * .55f;
			await Show("citizen", person);
		}
	}

	static async Task Show(string name, Component target)
	{
		Selector.Selection.Clear();
		if (target.TryGetComponent<RowDepthStyle>(out var row))
			BuildRowSelection.Active.Select(row.Row);
		Rig.FocusOn(target.transform);
		await Awaitable.WaitForSecondsAsync(2f);
		Selector.Selection.Select(target.gameObject);
		await Awaitable.WaitForSecondsAsync(1.2f);
		await Picture(name);
	}

	static async Task Zoomed(string name, Component target)
	{
		foreach (float share in new[] { .5f, 1f })
		{
			Selector.Selection.Clear();
			await Awaitable.WaitForSecondsAsync(1f);
			Rig.FrameSelection(target.transform.position, Mathf.Lerp(Camera.main.orthographicSize, Rig.WidestSelectionOrtho * .99f, share));
			await Awaitable.WaitForSecondsAsync(2f);
			Selector.Selection.Select(target.gameObject);
			await Awaitable.WaitForSecondsAsync(1.2f);
			await Picture($"{name}-out{share * 100:0}");
		}
	}

	static async Task Picture(string name)
	{
		ScreenCapture.CaptureScreenshot($"Temp/round-{prefix}{name}.png");
		log.Add($"{name}: ortho {Camera.main.orthographicSize:0.0}");
		await Awaitable.WaitForSecondsAsync(.3f);
	}
}
