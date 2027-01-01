using Buildings;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Time as a tester wants it. Players must never get this: it would finish every building and upgrade early.</summary>
internal static class TestTime
{
	/// <summary>Null is the normal speed, 0 is a pause.</summary>
	internal static float? Speed
	{
		get => Time.timeScale == 1f ? null : Time.timeScale;
		set => Time.timeScale = value ?? 1f;
	}

	/// <summary>The hour the sun is stopped at for the place the camera looks at, in the degrees of Daylight.</summary>
	internal static float? Hour
	{
		get => Sky.Held;
		set
		{
			if (value is { } hour)
				Sky.Hold(hour, Sky.transform.position + Camera.main.transform.up);
			else
				Sky.Release();
		}
	}

	static Daylight Sky => Daylight.For(PlanetHost.Active);
}
