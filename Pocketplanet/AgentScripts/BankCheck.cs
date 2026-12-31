using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Buildings;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static class BankCheck
{
	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		var bank = Object.FindAnyObjectByType<Building_Normal_Service_Bank>();
		var game = GameHandler.Instance;
		var days = game.CPRData.GetComponent<BankEventHandler>();
		Check(days.SimulateDay(days.DayCount), "Load the complete mock statement");
		BuildRowSelection.Active.Select(bank.GetComponent<RowDepthStyle>().Row);
		game.CameraController.FocusOn(bank.transform);
		await Awaitable.WaitForSecondsAsync(2);
		var selector = Object.FindAnyObjectByType<WorldTapSelector>();
		var tap = new LeanFinger { ScreenPosition = Camera.main.WorldToScreenPoint(WorldPicker.VisibleBounds(bank.gameObject).center), TapCount = 1 };
		selector.SendMessage("OnTap", tap);
		Check(selector.Selection.Current == bank.gameObject,
			$"Bank picked at {tap.ScreenPosition}, GUI={tap.IsOverGui}, actual={selector.Selection.Current}, mode={game.CameraController.CurrentCameraState}");
		await Awaitable.WaitForSecondsAsync(.7f);
		await Tap("Inside");
		Check(BankDialog.IsOpen, "Bank opens");
		Expect("Money in circulation");
		await Capture("city");
		var points = game.gamePoints;
		var balance = game.CPRData.currentBalance;
		await Tap("Account tab");
		Expect("Month 14", "Day 411", "36.000,00 kr.", "2.578,22 kr.", "-40.133,31 kr.", "-37.555,09 kr.");
		Check(!Find("Next month").interactable, "Latest month");
		await Capture("account");
		var closingBalances = new[] {
			"73.555,09", "222.570,85", "258.491,90", "256.961,38", "354.753,23", "405.113,99",
			"452.910,54", "503.188,29", "408.501,37", "400.721,55", "455.498,59", "429.092,41", "-326.277,41"
		};
		foreach (string closing in closingBalances)
		{
			await Tap("Previous month");
			Expect(closing + " kr.");
		}
		Expect("Month 1", "Day 1", "Day 22");
		Check(!Find("Previous month").interactable, "Earliest month");
		await Tap("Next month");
		Expect("Month 2", "755.369,82 kr.");
		await Capture("surplus");
		await Tap("City tab");
		Expect("Money in circulation");
		Check(points == game.gamePoints && balance == game.CPRData.currentBalance, "Browsing is read-only");
		selector.SendMessage("OnTap", new LeanFinger { StartedOverGui = true, TapCount = 1 });
		await Tap("Close bank");
		Check(!BankDialog.IsOpen, "Bank closes");
		tap.TapCount = 2;
		selector.SendMessage("OnTap", tap);
		Check(!BankDialog.IsOpen, "Dismissal does not count towards a double tap");
		tap.ScreenPosition = Camera.main.WorldToScreenPoint(WorldPicker.VisibleBounds(bank.gameObject).center);
		tap.TapCount = 1;
		selector.SendMessage("OnTap", tap);
		tap.TapCount = 2;
		selector.SendMessage("OnTap", tap);
		Check(BankDialog.IsOpen, "Double tap opens bank");
		bank.gameObject.SetActive(false);
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
		bank.gameObject.SetActive(true);
		Check(!BankDialog.IsOpen, "Target loss closes dialog");
		return "Bank passed";
	}

	static void Expect(params string[] values)
	{
		var labels = Object.FindAnyObjectByType<BankDialog>().GetComponentsInChildren<Text>().Select(t => t.text).ToArray();
		foreach (var value in values)
			Check(labels.Contains(value), $"Missing {value} in {string.Join(" | ", labels)}");
	}

	static Button Find(string name) => Object.FindObjectsByType<Button>().First(b => b.name == name);

	static async Task Tap(string name)
	{
		var button = Find(name);
		var data = new PointerEventData(EventSystem.current) { position = button.transform.position };
		var hits = new List<RaycastResult>();
		EventSystem.current.RaycastAll(data, hits);
		Check(button.interactable && hits.Count > 0 && hits[0].gameObject == button.gameObject,
			$"Hit {name} at {data.position} ({string.Join(", ", hits.Select(hit => hit.gameObject.name))})");
		ExecuteEvents.Execute(button.gameObject, data, ExecuteEvents.pointerClickHandler);
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
	}

	static async Task Capture(string name)
	{
		ScreenCapture.CaptureScreenshot($"Temp/bank-{name}.png");
		await Awaitable.WaitForSecondsAsync(.35f);
	}

	static void Check(bool success, string message)
	{
		if (!success)
			throw new Exception(message);
	}
}
