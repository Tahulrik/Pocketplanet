using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Shows how happy and how wealthy the city is under the planet panel, and whether each is rising or falling.</summary>
internal sealed class CityVitals : MonoBehaviour
{
	const float Interval = .5f;
	const float TrendSeconds = 20;
	const float HappinessStep = 1;
	const float WealthStep = .12f;
	const float Gap = 12;
	const float HappyFrom = CityScale.GoodFrom;
	const float SadBelow = CityScale.BadFrom;

	readonly Trend happinessTrend = new(TrendSeconds, HappinessStep);
	readonly Trend wealthTrend = new(TrendSeconds, WealthStep);
	CityMood mood;
	WealthGrowth wealth;
	VitalChip happinessChip;
	VitalChip wealthChip;
	float nextRefresh;

	void Start()
	{
		mood = GetComponent<CityMood>();
		wealth = GetComponent<WealthGrowth>();
		var hud = FindAnyObjectByType<CityHudLayout>();
		if (hud == null || mood == null || wealth == null)
		{
			enabled = false;
			return;
		}
		var strip = hud.AddStrip("Vitals", new Vector2(2 * VitalChip.Width + Gap, VitalChip.Height));
		float side = (VitalChip.Width + Gap) / 2;
		happinessChip = new VitalChip(strip, "Happiness", -side, PixelIcon.Content);
		wealthChip = new VitalChip(strip, "Wealth", side, PixelIcon.Coins);
		Refresh();
	}

	void Update()
	{
		if (Time.unscaledTime >= nextRefresh)
			Refresh();
	}

	void Refresh()
	{
		nextRefresh = Time.unscaledTime + Interval;
		ShowHappiness(mood.Average);
		ShowWealth(wealth.Average);
	}

	void ShowHappiness(float happiness)
	{
		if (mood.IsKnown)
			happinessTrend.Add(Time.time, happiness);
		happinessChip.Icon = happiness >= HappyFrom ? PixelIcon.Happy : happiness < SadBelow ? PixelIcon.Sad : PixelIcon.Content;
		happinessChip.Show($"Mood {CityScale.Signed(happiness)}", happiness / CityScale.Highest, happinessTrend.Direction);
	}

	void ShowWealth(float? average)
	{
		if (average is not { } points)
		{
			wealthChip.Show("No wealth", 0, TrendDirection.Steady);
			return;
		}
		wealthTrend.Add(Time.time, points);
		wealthChip.Show($"Wealth {CityScale.Signed(points)}", points / CityScale.Highest, wealthTrend.Direction);
	}
}
