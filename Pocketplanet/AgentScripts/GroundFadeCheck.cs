using System;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;

// Zooms in from the whole planet in every way a player can and reports how far the ground faded. Then pans down.
public static class GroundFadeCheck
{
	const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
	static readonly StringBuilder log = new();
	static LeanTouch touch;
	static float most;
	static string where;
	static CameraController Rig => GameHandler.Instance.CameraController;
	static PlanetFrame Frame => PlanetHost.Active.Planet.Frame;
	static object Below => Get(Get(typeof(GameHandler).Assembly.GetType("PlanetDistricts"), "Current"), "Below");

	static object Get(object target, string name)
	{
		var type = target as Type ?? target.GetType();
		object from = target is Type ? null : target;
		return type.GetProperty(name, Any)?.GetValue(from) ?? type.GetField(name, Any)?.GetValue(from);
	}

	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		log.Clear();
		touch = LeanTouch.Instances[0];
		touch.enabled = false;
		LeanTouch.Instances.Add(touch);
		var centre = new Vector2(Screen.width, Screen.height) / 2;
		try
		{
			for (int round = 0; round < 2; round++)
			{
				string after = round == 0 ? "" : " after visiting the subway";
				await Planet();
				await Watch("pinch in" + after, () => Pinch(centre, .06f, .4f));
				await Planet();
				await Watch("slow pinch in and out" + after, async () => { await Pinch(centre, .06f, .3f, 90); await Pinch(centre, .3f, .12f, 90); });
				await Planet();
				await Watch("double tap" + after, () => DoubleTap(centre + Vector2.up * Screen.width * .3f));
				await Planet();
				await Watch("focus" + after, () => { Rig.FocusOn(Frame.ToWorld(new PlanetCoord(5, 0))); return Task.CompletedTask; });
				await Watch("drag down from the sky" + after, () => Drag(centre, .3f, () => Rig.FocusOn(Frame.ToWorld(new PlanetCoord(5, 2)))));
				await Watch("sideways drag" + after, () => Slide(centre));
				Rig.FocusOn(Frame.ToWorld(new PlanetCoord(5, -1.6f)));
				await Awaitable.WaitForSecondsAsync(2);
				log.AppendLine($"      at the subway the ground is open: {(float)Get(Below, "Sunk"):0.00}");
			}
		}
		catch (Exception problem) { log.AppendLine("STOPPED " + problem); }
		finally
		{
			LeanTouch.Instances.Remove(touch);
			touch.enabled = true;
		}
		return log.ToString();
	}

	static async Task Planet()
	{
		typeof(CameraController).GetMethod("SetZoomLevel", Any).Invoke(Rig, new object[] { .1f });
		typeof(CameraController).GetMethod("CancelMotion", Any).Invoke(Rig, null);
		await Awaitable.WaitForSecondsAsync(1.5f);
	}

	static async Task Watch(string what, Func<Task> act)
	{
		most = 0;
		where = "";
		await act();
		for (float end = Time.time + 2; Time.time < end;)
			await Frames();
		log.AppendLine($"{(most < .01f ? "ok    " : "FADES ")}{what}: {most:0.00} {where} (ends at zoom {Rig.CurrentZoomAmount:0.00}, height {Get(Below, "Height"):0.00})");
	}

	static async Task Frames()
	{
		await Awaitable.EndOfFrameAsync();
		float opacity = (float)Get(Get(Below, "map"), "Opacity");
		if (opacity > most)
		{
			most = opacity;
			where = $"first seen at zoom {Rig.CurrentZoomAmount:0.00}, camera {Frame.ToCoord(Camera.main.transform.position).Height:0.00}, panned {Get(Rig, "PannedHeight"):0.00}, {Rig.CurrentCameraState}";
		}
		await Awaitable.NextFrameAsync();
	}

	static async Task Pinch(Vector2 centre, float from, float to, int frames = 30)
	{
		for (int i = 0; i <= frames + 1; i++)
		{
			var side = Vector2.right * Screen.width * Mathf.Lerp(from, to, i / (float)frames);
			await Step(i <= frames, centre - side, centre + side);
		}
		await Step(false);
	}

	static async Task Drag(Vector2 centre, float share, Action first)
	{
		first();
		await Awaitable.WaitForSecondsAsync(1.8f);
		for (int n = 0; n < 3; n++)
		{
			for (int i = 0; i <= 21; i++)
				await Step(i <= 20, centre + Vector2.up * Screen.height * share * (Mathf.Min(i, 20) / 20f - .5f));
			await Step(false);
			if (Frame.ToCoord(Camera.main.transform.position).Height < .1f)
				break;
		}
	}

	static async Task Slide(Vector2 centre)
	{
		Rig.FocusOn(Frame.ToWorld(new PlanetCoord(5, 0)));
		await Awaitable.WaitForSecondsAsync(1.8f);
		for (int i = 0; i <= 31; i++)
			await Step(i <= 30, centre + Vector2.right * Screen.width * .45f * Mathf.Min(i, 30) / 30f);
		await Step(false);
	}

	static async Task DoubleTap(Vector2 at)
	{
		for (int tap = 0; tap < 2; tap++)
		{
			await Step(true, at);
			await Step(true, at);
			await Step(false, at);
			await Step(false);
		}
	}

	static async Task Step(bool down, params Vector2[] fingers)
	{
		void Call(string method, params object[] with) => typeof(LeanTouch).GetMethod(method, Any).Invoke(touch, with);
		Call("BeginFingers");
		for (int i = 0; i < fingers.Length; i++)
			Call("AddFinger", 61 + i, fingers[i], 1f, down);
		Call("EndFingers");
		Call("UpdateEvents");
		await Frames();
	}
}
