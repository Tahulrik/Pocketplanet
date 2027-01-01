using System.Linq;
using PocketPlanet.Planet;
using UnityEngine;

namespace Buildings
{
	/// <summary>Lets the street look as wealthy as the buildings along it.</summary>
	[RequireComponent(typeof(WealthGrowth))]
	internal sealed class StreetWealth : MonoBehaviour
	{
		const float Interval = 1;
		const float Smoothing = 20;
		WealthGrowth growth;
		PlanetView view;
		float next;
		int shown;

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
			var planet = PlanetHost.Active.Planet;
			var places = growth.Buildings.Where(building => building != null && building.Ready)
				.Select(building => (Arc: planet.Frame.ToCoord(building.transform.position).Arc,
					Wealth: Mathf.Round(building.Wealth.Value * Smoothing) / Smoothing / (int)WealthLevel.Wealthy))
				.OrderBy(place => place.Arc).ToArray();
			int state = places.Aggregate(places.Length, (hash, place) => hash * 397 ^ place.GetHashCode());
			if (state == shown)
				return;
			shown = state;
			view.ShowWealth(WealthAlongStreet.Spread(places, planet.Surface.Profile.SampleCount, planet.Frame.Circumference));
		}
	}
}
