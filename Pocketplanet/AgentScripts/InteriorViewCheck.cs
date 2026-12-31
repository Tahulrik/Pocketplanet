using System;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Buildings;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Zooms, drags and leaves a building with replayed fingers. Reports how the rooms moved and saves captures to Temp.
public static class InteriorViewCheck
{
	const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Instance;
	static readonly StringBuilder log = new();
	static LeanTouch touch;
	static (Vector3 position, float size) opened;

	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		log.Clear();
		var game = GameHandler.Instance;
		var house = Object.Instantiate(game.LargeHouses[0]).GetComponent<Building_Normal_Residence>();
		await Awaitable.WaitForSecondsAsync(.6f);
		BuildRowSelection.Active.Select(house.GetComponent<RowDepthStyle>().Row);
		game.CameraController.FocusOn(house.transform);
		await Awaitable.WaitForSecondsAsync(2);
		await Settle();
		var city = (Camera.main.transform.position, Camera.main.orthographicSize);
		var row = BuildRowSelection.ActiveRow;
		touch = LeanTouch.Instances[0];
		touch.enabled = false;
		LeanTouch.Instances.Add(touch);
		try
		{
			await Enter(house);
			await Capture("whole");
			var centre = new Vector2(Screen.width, Screen.height) / 2;
			float span = Mathf.Min(Screen.width, Screen.height);

			float size = Camera.main.orthographicSize;
			var start = Camera.main.transform.position;
			await Fingers(centre, null, centre + Vector2.up * span * .15f, null);
			Expect(HouseInterior.IsOpen && Vector3.Distance(start, Camera.main.transform.position) > .01f, "One finger moves the whole building");
			Expect(!GameObject.Find("Room details"), "Letting go of a drag selects nothing");
			await Capture("moved");

			await Fingers(centre + Vector2.left * span * .1f, centre + Vector2.right * span * .1f,
				centre + Vector2.left * span * .22f, centre + Vector2.right * span * .22f);
			Expect(HouseInterior.IsOpen && Camera.main.orthographicSize < size * .55f, "Spreading fingers zooms in");
			await Capture("zoomed");
			start = Camera.main.transform.position;
			await Fingers(centre, null, centre + new Vector2(-.25f, .3f) * span, null);
			Expect(Vector3.Distance(start, Camera.main.transform.position) > .01f, "One finger drags the zoomed rooms");
			await Capture("dragged");

			foreach (int direction in new[] { 1, -1 })
			{
				if (!HouseInterior.IsOpen)
					await Enter(house);
				var side = Vector2.right * span * .1f;
				var way = Vector2.up * (direction * Screen.height * .2f);
				await Fingers(centre - side, centre + side, centre - side + way, centre + side + way);
				await Awaitable.WaitForSecondsAsync(.8f);
				Expect(!HouseInterior.IsOpen, "Layer swipe leaves, direction " + direction);
				Expect(BuildRowSelection.ActiveRow == row, "Leaving keeps the layer");
				Expect(Vector3.Distance(city.position, Camera.main.transform.position) < .02f
					&& Mathf.Approximately(city.orthographicSize, Camera.main.orthographicSize), "The city view is as it was");
				log.AppendLine($"  now {Camera.main.transform.position:F4} {Camera.main.orthographicSize:F4}, before {city.position:F4} {city.orthographicSize:F4}, at opening {opened.position:F4} {opened.size:F4}");
			}
			await Enter(house);
			await Fingers(centre + Vector2.left * span * .3f, centre + Vector2.right * span * .3f,
				centre + Vector2.left * span * .15f, centre + Vector2.right * span * .15f);
			await Awaitable.WaitForSecondsAsync(.8f);
			Expect(!HouseInterior.IsOpen, "Pinching the whole building leaves");
		}
		finally
		{
			LeanTouch.Instances.Remove(touch);
			touch.enabled = true;
			Object.Destroy(house.gameObject);
		}
		return log.ToString();
	}

	// Cinemachine still glides for a while after the rig has arrived.
	static async Task Settle()
	{
		var before = Vector3.positiveInfinity;
		for (int i = 0; i < 20 && Vector3.Distance(before, Camera.main.transform.position) > .001f; i++)
		{
			before = Camera.main.transform.position;
			await Awaitable.WaitForSecondsAsync(.25f);
		}
	}

	static async Task Enter(Building house)
	{
		opened = (Camera.main.transform.position, Camera.main.orthographicSize);
		Expect(HouseInterior.Open(house), "Opens");
		await Awaitable.WaitForSecondsAsync(.8f);
	}

	static async Task Fingers(Vector2 a, Vector2? b, Vector2 toA, Vector2? toB)
	{
		const int Frames = 20;
		for (int i = 0; i <= Frames + 1; i++)
		{
			float t = Mathf.Min(i, Frames) / (float)Frames;
			await Step(Vector2.Lerp(a, toA, t), b is { } from ? Vector2.Lerp(from, toB.Value, t) : null, i <= Frames);
		}
		await Step(null, null, false);
		await Step(null, null, false);
	}

	static async Task Step(Vector2? a, Vector2? b, bool down)
	{
		Call("BeginFingers");
		if (a is { } first)
			Call("AddFinger", 41, first, 1f, down);
		if (b is { } second)
			Call("AddFinger", 42, second, 1f, down);
		Call("EndFingers");
		Call("UpdateEvents");
		await Awaitable.NextFrameAsync();
	}

	static void Call(string method, params object[] values) => typeof(LeanTouch).GetMethod(method, Hidden).Invoke(touch, values);

	static void Expect(bool met, string what) => log.AppendLine((met ? "ok    " : "FAIL  ") + what);

	static async Task Capture(string name)
	{
		ScreenCapture.CaptureScreenshot($"Temp/interior-view-{name}.png");
		await Awaitable.NextFrameAsync();
		await Awaitable.NextFrameAsync();
	}
}
