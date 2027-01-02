using System.Collections.Generic;
using Citizens;
using Saving;
using UnityEngine;

namespace Buildings
{
	/// <summary>Lets every building follow the wealth of the people in the city.</summary>
	internal sealed class WealthGrowth : MonoBehaviour
	{
		const float Interval = 1;
		Building[] buildings = System.Array.Empty<Building>();
		BankEventHandler bank;
		float elapsed;
		float? fixedPoints;

		internal float? Fixed
		{
			get => fixedPoints;
			set
			{
				fixedPoints = value;
				Advance(0);
			}
		}

		/// <summary>The average of all homes and of all workplaces with levels, on the CityScale. Nothing while there are none.</summary>
		internal float? Average { get; private set; }

		internal IReadOnlyList<Building> Buildings => buildings;

		bool IsOverBudget => bank != null && bank.Current is { Remaining: < 0 };

		void Start() => bank = FindAnyObjectByType<BankEventHandler>();

		void Update()
		{
			if (CitySaver.IsLoading)
				return;
			elapsed += Time.deltaTime;
			if (elapsed < Interval)
				return;
			Advance(elapsed);
			elapsed = 0;
		}

		/// <summary>The average right now, for the moment after opening when none is known yet.</summary>
		internal float Measure()
		{
			buildings = FindObjectsByType<Building>();
			Average = Survey();
			return Average ?? CityScale.Start;
		}

		void Advance(float seconds)
		{
			buildings = FindObjectsByType<Building>();
			foreach (var building in buildings)
				if (fixedPoints is { } points)
					building.Wealth.Pretend(points);
				else
					building.Wealth.StopPretending();
			Average = Survey();
			bool recovers = !IsOverBudget;
			foreach (var building in buildings)
				if (building.Ready)
					Advance(building, seconds, recovers);
		}

		void Advance(Building building, float seconds, bool recovers)
		{
			if (fixedPoints == null)
				building.Wealth.Follow(WealthStanding.Of(building) is { } level ? WealthStanding.PointsOf(level)
					: Average ?? CityScale.Start, seconds, recovers);
		}

		float? Survey()
		{
			float total = 0;
			int count = 0;
			foreach (var building in buildings)
			{
				if (!building.Ready || WealthStanding.Of(building) == null)
					continue;
				total += building.Wealth.Value;
				count++;
			}
			return count > 0 ? total / count : null;
		}

		public static string Describe(Building building)
		{
			var wealth = building.Wealth;
			string people = building is Building_Normal_Residence && WealthStanding.Of(building) is { } level ? $"Wealth level {level} · " : "";
			string change = wealth.IsRising ? " · Rising" : wealth.IsFalling ? " · Falling" : "";
			return $"{people}{wealth.Level} {CityScale.Signed(wealth.Value)}{change}";
		}
	}
}
