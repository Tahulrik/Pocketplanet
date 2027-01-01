using System;
using Buildings;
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

		public int Happiness => Mathf.RoundToInt(Average);
		internal int? Fixed { get; set; }
		internal bool IsKnown => Fixed.HasValue || average.HasValue;
		internal float Average => Fixed ?? average ?? CityScale.Start;

		void OnEnable() => Building.OnDestroyed += MournFor;
		void OnDisable() => Building.OnDestroyed -= MournFor;

		/// <summary>Something happened to the whole city. See PersonMood.Feel.</summary>
		internal void Feel(int change, int limit = CityScale.Highest)
		{
			if (change != 0)
				ForEverybody(mood => mood.Feel(change, limit, shows: false));
		}

		/// <summary>A bank day on or over budget.</summary>
		internal void FeelBudget(int change) => ForEverybody(mood => mood.FeelBudget(change));

		static void ForEverybody(Action<PersonMood> feel)
		{
			foreach (var person in WorldObjects.People)
				if (person is Citizen_Civilian && person != null && person.mood != null)
					feel(person.mood);
		}

		internal void LoseJobsAt(Building place)
		{
			foreach (var person in WorldObjects.People)
				if (person is Citizen_Civilian { Job: { } job } && person != null && job.Place == place)
					person.mood.Feel(HappinessRules.LostJob);
		}

		void MournFor(GameObject destroyed)
		{
			if (!destroyed.TryGetComponent<Building>(out var building) || building.IsAbandoned)
				return;
			LoseJobsAt(building);
			bool isDemolition = building.Health > 0;
			if (isDemolition)
				return;
			foreach (var person in WorldObjects.People)
				if (person is Citizen_Civilian && person != null && person.HomeBuilding != building
					&& (IsNear(person, building) || person.HomeBuilding != null && IsNear(person.HomeBuilding, building)))
					person.mood.SeeDestruction();
		}

		static bool IsNear(Component one, Component other) => ((Vector2)(one.transform.position - other.transform.position)).sqrMagnitude
			<= HappinessRules.NearbyDistance * HappinessRules.NearbyDistance;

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
