using System;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;

// Replays sideways swipes that glide, holds that stop them, and layer switches where the fingers land and lift one after the other.
public static class GlideCheck
{
	const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
	static readonly StringBuilder log = new();
	static LeanTouch touch;
	static Vector2 centre, size;
	static CameraController Rig => GameHandler.Instance.CameraController;
	static PlanetCoord Camera => PlanetHost.Active.Planet.Frame.ToCoord(UnityEngine.Camera.main.transform.position);
	static float Turn => Rig.transform.eulerAngles.z;

	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		log.Clear();
		touch = LeanTouch.Instances[0];
		touch.enabled = false;
		LeanTouch.Instances.Add(touch);
		UnityEditor.PlayModeWindow.GetRenderingResolution(out uint wide, out uint high);
		size = new Vector2(wide, high);
		centre = size / 2;
		try
		{
			foreach (float height in new[] { 0f, 2f, -1.2f })
			{
				Rig.FocusOn(PlanetHost.Active.Planet.Frame.ToWorld(new PlanetCoord(5, height)));
				await Awaitable.WaitForSecondsAsync(2.5f);
				await Glides($"at {height}");
				await Awaitable.WaitForSecondsAsync(.5f);
				await Switches($"at {height}");
			}
			typeof(CameraController).GetMethod("SetZoomLevel", Any).Invoke(Rig, new object[] { .1f });
			Rig.CurrentCameraState = CameraState.PlanetView;
			await Awaitable.WaitForSecondsAsync(1);
			await Glides("from the planet", .2f);
		}
		catch (Exception problem) { log.AppendLine("STOPPED " + problem); }
		finally
		{
			LeanTouch.Instances.Remove(touch);
			touch.enabled = true;
		}
		return log.ToString();
	}

	static async Task Glides(string where, float above = 0)
	{
		foreach (int way in new[] { 1, -1 })
		{
			float height = Camera.Height;
			await Swipe(way, 8, above);
			float start = Turn;
			await Awaitable.WaitForSecondsAsync(.4f);
			float glided = Mathf.DeltaAngle(start, Turn);
			Expect(Mathf.Abs(glided) > 5, $"{where}: a swipe glides on by {glided:0.0} degrees in .4 s");
			await Step(centre);
			float held = Turn;
			float view = Camera.Arc;
			for (int i = 0; i < 30; i++)
				await Step(centre);
			Expect(Mathf.Abs(Mathf.DeltaAngle(held, Turn)) < .01f && Mathf.Abs(Camera.Arc - view) < .01f, $"{where}: a hold stops it, the view moved {Camera.Arc - view:0.000}");
			await Lift(centre);
			Expect(Mathf.Abs(Camera.Height - height) < .1f, $"{where}: height {height:0.00} -> {Camera.Height:0.00}");
		}
		await Swipe(1, 60, above);
		float slow = Turn;
		await Awaitable.WaitForSecondsAsync(.3f);
		Expect(Mathf.Abs(Mathf.DeltaAngle(slow, Turn)) < .01f, $"{where}: a slow drag does not glide");
	}

	static async Task Switches(string where)
	{
		foreach (int way in new[] { 1, -1 })
		{
			var row = BuildRowSelection.ActiveRow;
			float height = Camera.Height, turn = Turn, zoom = Rig.CurrentZoomAmount, landed = 0, most = 0;
			Vector2 left = centre + Vector2.left * size.x * .12f, right = centre + Vector2.right * size.x * .12f;
			var move = Vector2.up * (way * size.y * .012f);
			// One finger lands five frames early and stays ten frames longer.
			for (int i = 0; i < 40; i++)
			{
				if (i < 5) await Step(left + move * i);
				else if (i < 29) await Step(left + move * i, right + move * i);
				else if (i == 29) await StepLifting(left + move * i, right + move * i);
				else await Step(left + move * i);
				if (i == 5) landed = Mathf.Abs(Camera.Height - height);
				if (i > 5) most = Mathf.Max(most, Mathf.Abs(Camera.Height - height) - landed);
			}
			await Lift(left + move * 40);
			await Awaitable.WaitForSecondsAsync(.5f);
			Expect(BuildRowSelection.ActiveRow != row, $"{where}: two fingers switch {row} to {BuildRowSelection.ActiveRow}");
			Expect(most < .02f && Mathf.Abs(Camera.Height - height) < .01f && Mathf.Abs(Mathf.DeltaAngle(turn, Turn)) < .01f,
				$"{where}: the camera stays, height {height:0.00} -> {Camera.Height:0.00}, {landed:0.00} off as the second finger landed, then at most {most:0.00} more, turned {Mathf.DeltaAngle(turn, Turn):0.00}, zoom {zoom:0.00} -> {Rig.CurrentZoomAmount:0.00}");
		}
	}

	static async Task Swipe(int way, int frames, float above)
	{
		var at = centre + new Vector2(-way * .3f * size.x, above * size.y);
		for (int i = 0; i <= frames; i++)
			await Step(at + Vector2.right * (way * .6f * size.x * i / frames));
		await Send(new[] { at + Vector2.right * (way * .6f * size.x) }, 0);
		await Send(Array.Empty<Vector2>(), 0);
	}

	static Task Step(params Vector2[] fingers) => Send(fingers, fingers.Length);

	static Task StepLifting(Vector2 stays, Vector2 lifts) => Send(new[] { stays, lifts }, 1);

	static async Task Lift(Vector2 at)
	{
		await Send(new[] { at }, 0);
		await Send(Array.Empty<Vector2>(), 0);
	}

	static async Task Send(Vector2[] fingers, int down)
	{
		void Call(string method, params object[] with) => typeof(LeanTouch).GetMethod(method, Any).Invoke(touch, with);
		Call("BeginFingers");
		for (int i = 0; i < fingers.Length; i++)
			Call("AddFinger", 71 + i, fingers[i], 1f, i < down);
		Call("EndFingers");
		Call("UpdateEvents");
		await Awaitable.EndOfFrameAsync();
		await Awaitable.NextFrameAsync();
	}

	static void Expect(bool met, string what) => log.AppendLine((met ? "ok    " : "FAIL  ") + what);
}
