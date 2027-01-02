using PocketPlanet.Planet;
using Saving;
using UnityEngine;
using UnityEngine.UI;

/// <summary>A plus beside the number of citizens when the city grew in the last minute, and a minus when people left.</summary>
internal sealed class PopulationSign
{
	const float Seconds = 60;
	const float Size = 42;
	const float Gap = 14;

	readonly Trend trend = new(Seconds, 1);
	readonly Text number;
	readonly Image sign;
	float lastSample = -1;

	internal PopulationSign(Text number)
	{
		this.number = number;
		sign = HouseWidgets.Panel(number.transform, "Population change", 0, 0, Size, Size, Color.white, PixelIcon.Plus);
		sign.enabled = false;
	}

	internal void Follow(CityFinances city)
	{
		if (city.LastSample == lastSample)
			return;
		lastSample = city.LastSample;
		// The people of a saved city were there before.
		if (!CitySaver.IsLoading)
			trend.Add(lastSample, city.Population);
		Show(trend.Direction);
	}

	void Show(TrendDirection direction)
	{
		sign.enabled = direction != TrendDirection.Steady;
		sign.sprite = direction == TrendDirection.Falling ? PixelIcon.Minus : PixelIcon.Plus;
		sign.rectTransform.anchoredPosition = new Vector2(number.preferredWidth / 2 + Gap + Size / 2, 0);
	}
}
