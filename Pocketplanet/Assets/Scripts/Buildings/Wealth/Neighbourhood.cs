using System.Collections.Generic;
using Citizens;
using UnityEngine;

namespace Buildings
{
	internal readonly struct WealthOutlook
	{
		public readonly int Supporters;
		public readonly float? Happiness;

		public WealthOutlook(int supporters, float? happiness)
		{
			Supporters = supporters;
			Happiness = happiness;
		}

		public bool Meets(WealthNeeds needs) => Supporters >= needs.Supporters && Happiness >= needs.Happiness;
	}

	// A snapshot of the city. Residents are asked for their happiness once per home.
	internal sealed class Neighbourhood
	{
		readonly struct Mood
		{
			public readonly int Total;
			public readonly int People;

			public Mood(int total, int people)
			{
				Total = total;
				People = people;
			}

			public static Mood operator +(Mood a, Mood b) => new(a.Total + b.Total, a.People + b.People);
		}

		readonly Dictionary<Building, Mood> moods = new();
		public Building[] Buildings { get; private set; } = System.Array.Empty<Building>();

		public void Refresh()
		{
			Buildings = Object.FindObjectsByType<Building>();
			moods.Clear();
			foreach (var building in Buildings)
				if (building is Building_Normal_Residence)
					moods[building] = MoodOf(building);
		}

		public WealthOutlook OutlookFor(Building building)
		{
			int supporters = 0;
			moods.TryGetValue(building, out var mood);
			foreach (var other in Buildings)
			{
				if (other == building || !WealthRules.Supports(other, building) || !InRange(other, building) || !IsActive(other))
					continue;
				supporters++;
				if (building is not Building_Normal_Residence)
					mood += moods[other];
			}
			return new WealthOutlook(supporters, mood.People == 0 ? null : (float)mood.Total / mood.People);
		}

		public static bool IsActive(Building building) => building != null && building.IsOperational && !building.IsOnFire;

		static bool InRange(Building a, Building b) =>
			((Vector2)(a.transform.position - b.transform.position)).sqrMagnitude <= WealthRules.Range * WealthRules.Range;

		static Mood MoodOf(Building home)
		{
			var mood = new Mood();
			foreach (var person in home.Inhabitants)
				if (person != null && person.TryGetComponent<Citizen_Civilian>(out var resident) && resident.mood != null)
					mood += new Mood(resident.mood.Happiness, 1);
			return mood;
		}
	}
}
