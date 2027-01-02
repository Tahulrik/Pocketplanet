using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Buildings;
using Citizens;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;
using Object = UnityEngine.Object;

// Double-taps a train and people in the street, and checks that the camera keeps following. Captures go to Temp.
public static class FollowCheck
{
	const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
	static readonly StringBuilder log = new();
	static LeanTouch touch;
	static CameraController Rig => GameHandler.Instance.CameraController;
	static PlanetFrame Frame => PlanetHost.Active.Planet.Frame;
	static WorldTapSelector Selector => Object.FindAnyObjectByType<WorldTapSelector>();

	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		log.Clear();
		touch = LeanTouch.Instances[0];
		touch.enabled = false;
		LeanTouch.Instances.Add(touch);
		try
		{
			await People();
			await Trains();
		}
		catch (Exception problem) { log.AppendLine("STOPPED " + problem); }
		finally
		{
			LeanTouch.Instances.Remove(touch);
			touch.enabled = true;
		}
		return log.ToString();
	}

	static async Task People()
	{
		log.AppendLine($"time scale {Time.timeScale}");
		foreach (var person in Object.FindObjectsByType<Citizen_Civilian>())
			person.CurrentAction?.StopAction();
		for (int i = 0; i < 40 && !Object.FindObjectsByType<CitizenBehaviour>().Any(p => !p.inBuilding); i++)
			await Awaitable.WaitForSecondsAsync(.5f);
		int tried = 0;
		foreach (var person in Object.FindObjectsByType<CitizenBehaviour>().Where(p => !p.inBuilding && WorldPicker.IsPickable(p.gameObject)))
		{
			if (tried++ == 5)
				break;
			Rig.FocusOn(person.transform);
			await Awaitable.WaitForSecondsAsync(1.8f);
			Vector2 at = WorldPicker.VisibleBounds(person.gameObject).center;
			if (WorldPicker.Pick(at, 0) != person.gameObject)
			{
				log.AppendLine($"  skipped {person}, inside {person.inBuilding}, under the finger: {WorldPicker.Pick(at, 0)}");
				continue;
			}
			await DoubleTap(at);
			await Report(person.gameObject, "person");
			return;
		}
		log.AppendLine("no person could be tapped");
	}

	static async Task Trains()
	{
		var prefab = Resources.LoadAll<GameObject>("Buildings").First(p => p.name == "SubwayStation");
		var city = typeof(GameHandler).Assembly.GetType("PlanetDistricts").GetProperty("Current", Any).GetValue(null);
		object Of(object target, string name) => target.GetType().GetProperty(name, Any).GetValue(target);
		var network = (TransitNetwork)Of(Of(city, "Subway"), "Network");
		for (float arc = 0; arc < Frame.Circumference && network.Stops.Count < 2; arc += Frame.Circumference / 12)
		{
			Object.Instantiate(prefab, Frame.ToWorld(new PlanetCoord(arc, 0)), Frame.UprightRotation(arc));
			await Awaitable.WaitForSecondsAsync(.5f);
		}
		for (int i = 0; i < 20 && network.Trains.Count == 0; i++)
			await Awaitable.WaitForSecondsAsync(.5f);
		log.AppendLine($"{network.Stops.Count} stops, {network.Trains.Count} trains");
		var train = network.Trains[0];
		Rig.FocusOn(Frame.ToWorld(new PlanetCoord(train.Arc, -1.6f)));
		await Awaitable.WaitForSecondsAsync(2);
		for (int i = 0; i < 40 && train.At == null; i++)
			await Awaitable.WaitForSecondsAsync(.25f);
		Rig.FocusOn(Frame.ToWorld(new PlanetCoord(train.Arc, -1.6f)));
		await Awaitable.WaitForSecondsAsync(1.8f);
		await DoubleTap(Frame.ToWorld(new PlanetCoord(train.Arc, train.Direction > 0 ? -1.45f : -1.95f)));
		await Report(Selector.Selection.Current, "train");
		for (int i = 0; i < 80 && train.At != null; i++)
			await Awaitable.WaitForSecondsAsync(.25f);
		log.AppendLine($"train on its way: {train.At == null}");
		await Report(Selector.Selection.Current, "train later");
	}

	static async Task Report(GameObject expected, string what)
	{
		await Awaitable.WaitForSecondsAsync(1);
		var chosen = Selector.Selection.Current;
		var follow = (Transform)typeof(CameraController).GetField("followTarget", Any).GetValue(Rig);
		Expect(chosen != null && chosen == expected && follow == chosen.transform, $"{what} is followed: {chosen}");
		if (chosen == null)
			return;
		var from = chosen.transform.position;
		await Awaitable.WaitForSecondsAsync(1.5f);
		Vector2 screen = Camera.main.WorldToViewportPoint(chosen.transform.position);
		Expect(Mathf.Abs(screen.x - .5f) < .15f && screen.y > .1f && screen.y < .9f, $"{what} stays in view at {screen} after moving {Vector3.Distance(from, chosen.transform.position):0.00}");
		ScreenCapture.CaptureScreenshot($"Temp/follow-{what.Replace(' ', '-')}.png");
		await Awaitable.WaitForSecondsAsync(.2f);
	}

	static async Task DoubleTap(Vector2 world)
	{
		LeanTouch.InactiveFingers.Clear();
		Vector2 finger = Camera.main.WorldToScreenPoint(world);
		for (int tap = 0; tap < 2; tap++)
		{
			await Step(finger, true);
			await Step(finger, true);
			await Step(finger, false);
			await Step(null, false);
		}
	}

	static async Task Step(Vector2? finger, bool down)
	{
		void Call(string method, params object[] with) => typeof(LeanTouch).GetMethod(method, Any).Invoke(touch, with);
		Call("BeginFingers");
		if (finger is { } point)
			Call("AddFinger", 51, point, 1f, down);
		Call("EndFingers");
		Call("UpdateEvents");
		await Awaitable.NextFrameAsync();
	}

	static void Expect(bool met, string what) => log.AppendLine((met ? "ok    " : "FAIL  ") + what);
}
