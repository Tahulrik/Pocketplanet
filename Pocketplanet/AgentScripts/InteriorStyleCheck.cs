using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Buildings;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Walks through the menus inside a house and the bank in Play Mode. Pictures go to Temp/inside-*.png.
public static class InteriorStyleCheck
{
	static readonly List<string> log = new();
	static string prefix;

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
		var game = GameHandler.Instance;
		game.AddGamePoints(3);
		var house = Object.Instantiate(game.LargeHouses[0]).GetComponent<Building_Normal_Residence>();
		await Awaitable.WaitForSecondsAsync(1);
		log.Add("house opens " + HouseInterior.Open(house));
		await Awaitable.WaitForSecondsAsync(1);
		await Tap("People");
		await Picture("roster");
		if (Object.FindObjectsByType<Button>().Any(button => button.name == "Member"))
		{
			await Tap("Member");
			await Picture("person");
			await Tap("Close details");
		}
		await Tap("Living room");
		await Picture("room");
		await Tap("Kitchen");
		await Picture("kitchen");
		game.SpendGamePoint(game.gamePoints);
		await Awaitable.WaitForSecondsAsync(.2f);
		await Picture("no-points");
		await Tap("Close details");
		await Tap("City");
		await Awaitable.WaitForSecondsAsync(1);

		var bank = Object.FindAnyObjectByType<Building_Normal_Service_Bank>();
		log.Add("bank opens " + CityInterior_Open(bank.gameObject));
		await Awaitable.WaitForSecondsAsync(.3f);
		await Picture("bank");
		await Tap("Account tab");
		await Picture("bank-account");
		await Tap("Close bank");
	}

	static bool CityInterior_Open(GameObject target) => (bool)typeof(GameHandler).Assembly.GetType("CityInterior")
		.GetMethod("Open").Invoke(null, new object[] { target });

	static async Task Tap(string name)
	{
		var button = Object.FindObjectsByType<Button>().First(one => one.name == name);
		var data = new PointerEventData(EventSystem.current) { position = button.transform.position };
		var hits = new List<RaycastResult>();
		EventSystem.current.RaycastAll(data, hits);
		if (hits.Count == 0 || hits[0].gameObject != button.gameObject)
			log.Add($"{name} NOT HIT, {(hits.Count > 0 ? hits[0].gameObject.name : "nothing")} is in front");
		ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
		await Awaitable.WaitForSecondsAsync(.2f);
	}

	static async Task Picture(string name)
	{
		ScreenCapture.CaptureScreenshot($"Temp/inside-{prefix}{name}.png");
		await Awaitable.WaitForSecondsAsync(.3f);
	}
}
