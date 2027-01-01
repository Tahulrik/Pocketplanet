using PocketPlanet.Planet;
using UnityEngine;

namespace Citizens
{
	internal sealed class CityMood : MonoBehaviour
	{
		const float Interval = .5f;
		/// <summary>The land is at its best from here on.</summary>
		const float LandBest = 60;

		ManualMoodSource planet;
		float elapsed;
		float? average;

		public int BudgetMorale { get; set; }
		public int Happiness => Mathf.RoundToInt(Average);
		internal int? Fixed { get; set; }
		internal bool IsKnown => Fixed.HasValue || average.HasValue;
		internal float Average => Fixed ?? average ?? CityScale.Start + BudgetMorale;

		void Start()
		{
			if (PlanetHost.Active != null)
				planet = PlanetHost.Active.GetComponent<ManualMoodSource>();
		}

		void Update()
		{
			elapsed += Time.deltaTime;
			if (elapsed < Interval)
				return;
			elapsed = 0;
			Refresh();
		}

		void Refresh()
		{
			Survey();
			if (planet != null)
				planet.SetMood(CityScale.Look(Average, LandBest));
		}

		// Without civilians the last average stays, so losing the last of them never brightens the planet.
		void Survey()
		{
			int total = 0;
			int count = 0;
			foreach (var person in WorldObjects.People)
			{
				if (person is not Citizen_Civilian || person == null || person.mood == null)
					continue;
				total += person.mood.Happiness;
				count++;
			}
			if (count > 0)
				average = (float)total / count;
		}
	}
}
