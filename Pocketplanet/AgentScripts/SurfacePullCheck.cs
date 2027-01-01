using System;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Lean.Touch;
using PocketPlanet.Planet;
using UnityEngine;

// Pulls the view through the surface both ways, first too short and then firmly, and reports where it rests and how open the ground is.
public static class SurfacePullCheck
{
	const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
	static readonly StringBuilder log = new();
	static LeanTouch touch;
	static Vector2 size;
	static float open, biggestStep, last;
	static CameraController Rig => GameHandler.Instance.CameraController;
	static PlanetFrame Frame => PlanetHost.Active.Planet.Frame;
	static float Height => Frame.ToCoord(Camera.main.transform.position).Height;
	static float Sunk => (float)typeof(GameHandler).Assembly.GetType("PlanetDistricts").GetProperty("DepthProgress", Any).GetValue(null);

	public static async Task<string> Run()
	{
		if (!Application.isPlaying)
			return "Play Mode required";
		log.Clear();
		UnityEditor.PlayModeWindow.GetRenderingResolution(out uint wide, out uint high);
		size = new Vector2(wide, high);
		touch = LeanTouch.Instances[0];
		touch.enabled = false;
		LeanTouch.Instances.Add(touch);
		try
		{
			Rig.FocusOn(Frame.ToWorld(new PlanetCoord(5, 0)));
			await Awaitable.WaitForSecondsAsync(2.5f);
			log.AppendLine($"      view height {2 * Camera.main.orthographicSize:0.00}");

			await Pull(.2f, "pull-short-down");
			Expect(open < .01f, $"a short pull down never opens the ground: {open:0.00}");
			await Settle();
			Expect(Mathf.Abs(Height) < .02f && Sunk < .01f, $"and springs back to the street: {Height:0.00}");

			await Pull(.27f);
			await Settle();
			Expect(Mathf.Abs(Height + .6f) < .25f && Sunk > .99f, $"a firm pull down opens the ground: {Height:0.00}, open {Sunk:0.00}");
			Expect(biggestStep < .12f, $"without a jump: {biggestStep:0.000} in one frame at most");

			Rig.FocusOn(Frame.ToWorld(new PlanetCoord(5, -.6f)));
			await Awaitable.WaitForSecondsAsync(2.5f);
			await Pull(-.2f, "pull-short-up");
			Expect(Sunk > .99f, $"a short pull up keeps the ground open: {Sunk:0.00}");
			await Settle();
			Expect(Mathf.Abs(Height + .6f) < .02f, $"and springs back down: {Height:0.00}");

			await Pull(-.5f);
			await Settle();
			Expect(Mathf.Abs(Height) < .02f && Sunk < .01f, $"a firm pull up ends at the street: {Height:0.00}, open {Sunk:0.00}");
			Expect(biggestStep < .12f, $"without a jump: {biggestStep:0.000} in one frame at most");
			await Pull(-.3f);
			await Settle();
			Expect(Height > .5f, $"the next one goes into the sky: {Height:0.00}");
			await Pull(.9f);
			await Settle();
			Expect(Mathf.Abs(Height) < .02f && Sunk < .01f, $"a long drag down from the sky ends at the street: {Height:0.00}");
		}
		catch (Exception problem) { log.AppendLine("STOPPED " + problem); }
		finally
		{
			LeanTouch.Instances.Remove(touch);
			touch.enabled = true;
		}
		return log.ToString();
	}

	// A positive share pulls the view down by that much of the screen's height.
	static async Task Pull(float share, string picture = null)
	{
		open = biggestStep = 0;
		last = Height;
		var path = new StringBuilder();
		var from = size / 2 - Vector2.up * size.y * share / 2;
		const int Frames = 36;
		for (int i = 0; i <= Frames; i++)
		{
			await Step(true, from + Vector2.up * size.y * share * i / Frames);
			if (i % 4 == 0) path.Append($" {Height:0.00}");
		}
		for (int i = 0; i < 20; i++)
			await Step(true, from + Vector2.up * size.y * share);
		log.AppendLine($"      pull {share}:{path}, held at {Height:0.00}, open {Sunk:0.00}");
		if (picture != null)
		{
			ScreenCapture.CaptureScreenshot($"Temp/{picture}.png");
			await Step(true, from + Vector2.up * size.y * share);
		}
		await Step(false, from + Vector2.up * size.y * share);
		await Step(false);
	}

	static async Task Settle()
	{
		for (float end = Time.unscaledTime + 1; Time.unscaledTime < end;)
			await Step(false);
	}

	static async Task Step(bool down, params Vector2[] fingers)
	{
		void Call(string method, params object[] with) => typeof(LeanTouch).GetMethod(method, Any).Invoke(touch, with);
		Call("BeginFingers");
		for (int i = 0; i < fingers.Length; i++)
			Call("AddFinger", 81 + i, fingers[i], 1f, down);
		Call("EndFingers");
		Call("UpdateEvents");
		await Awaitable.EndOfFrameAsync();
		open = Mathf.Max(open, Sunk);
		biggestStep = Mathf.Max(biggestStep, Mathf.Abs(Height - last));
		last = Height;
		await Awaitable.NextFrameAsync();
	}

	static void Expect(bool met, string what) => log.AppendLine((met ? "ok    " : "FAIL  ") + what);
}
