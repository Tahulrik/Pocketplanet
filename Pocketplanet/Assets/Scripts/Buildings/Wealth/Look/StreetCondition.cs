using System.Collections.Generic;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Lets roads and bridges look as wealthy and as happy as the buildings along them.</summary>
	[RequireComponent(typeof(WealthGrowth))]
	internal sealed class StreetCondition : MonoBehaviour
	{
		const float Interval = 1;
		const float HappiestFrom = 60;
		// A building that only feels or looks like the city does says little about its own street.
		const float CityWeight = .25f;
		// A short chat changes less than this, and nobody plants or tramples flowers for that.
		const int SmallestChange = 6;

		readonly List<(float Arc, float Value, float Weight)> wealth = new();
		readonly List<(float Arc, float Value, float Weight)> mood = new();
		readonly List<ArcRange> bridged = new();
		WealthGrowth growth;
		PlanetView view;
		byte[] shownWealth;
		byte[] shownMood;
		float next;

		void Start()
		{
			growth = GetComponent<WealthGrowth>();
			view = PlanetHost.Active != null ? PlanetHost.Active.GetComponentInChildren<PlanetView>() : null;
			enabled = view != null;
		}

		void Update()
		{
			if (Time.time < next)
				return;
			next = Time.time + Interval;
			Survey(PlanetHost.Active.Planet.Frame);
			Show(Along(wealth), Along(mood));
		}

		void Survey(PlanetFrame frame)
		{
			wealth.Clear();
			mood.Clear();
			bridged.Clear();
			foreach (var building in growth.Buildings)
			{
				if (building == null || !building.Ready && !building.IsAbandoned)
					continue;
				float arc = frame.ToCoord(building.transform.position).Arc;
				if (building is Bridge bridge)
				{
					if (bridge.Span > 0)
						bridged.Add(bridge.Sea);
				}
				else if (building.IsAbandoned)
					Add(arc, 0, 1, 0, 1);
				else
				{
					float? home = BuildingMood.Of(building);
					Add(arc, building.Wealth.Look / (int)WealthLevel.Wealthy, WeightOf(WealthStanding.Of(building).HasValue),
						MoodLook(home ?? GameHandler.Instance.Mood.Average), WeightOf(home.HasValue));
				}
			}
		}

		static float WeightOf(bool isItsOwn) => isItsOwn ? 1 : CityWeight;

		void Add(float arc, float riches, float wealthWeight, float happiness, float moodWeight)
		{
			wealth.Add((arc, riches, wealthWeight));
			mood.Add((arc, happiness, moodWeight));
		}

		static float MoodLook(float happiness) => (CityScale.Look(happiness, HappiestFrom) + 1) / 2;

		byte[] Along(List<(float Arc, float Value, float Weight)> places)
		{
			var planet = PlanetHost.Active.Planet;
			var street = StreetBlend.Spread(places, planet.Surface.Profile.SampleCount, planet.Frame.Circumference);
			foreach (var sea in bridged)
				StreetBlend.Bridge(street, sea);
			return street;
		}

		void Show(byte[] riches, byte[] happiness)
		{
			if (shownWealth != null && !StreetBlend.Differs(riches, shownWealth, SmallestChange) && !StreetBlend.Differs(happiness, shownMood, SmallestChange))
				return;
			shownWealth = riches;
			shownMood = happiness;
			view.ShowStreet(riches, happiness);
		}
	}
}
