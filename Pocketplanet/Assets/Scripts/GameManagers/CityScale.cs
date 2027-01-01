using UnityEngine;

/// <summary>The scale that happiness and wealth share, from the very worst to the very best, with zero in the middle.</summary>
internal static class CityScale
{
	internal const int Lowest = -100;
	internal const int Highest = 100;
	internal const int Start = 10;
	internal const int BadFrom = -20;
	internal const int GoodFrom = 20;

	/// <summary>How bad or good something looks, from -1 to 1. Nothing shows between the start and the first bad values.</summary>
	internal static float Look(float value, float best) => value < BadFrom
		? -Mathf.InverseLerp(BadFrom, Lowest, value)
		: Mathf.InverseLerp(Start, best, value);

	internal static string Signed(float value)
	{
		int whole = Mathf.RoundToInt(value);
		return whole > 0 ? $"+{whole}" : whole < 0 ? $"−{-whole}" : "0";
	}
}
