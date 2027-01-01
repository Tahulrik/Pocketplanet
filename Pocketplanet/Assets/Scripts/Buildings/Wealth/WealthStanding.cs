using Citizens;
using Citizens.Jobs;
using UnityEngine;

namespace Buildings
{
	/// <summary>Turns the levels of people and workplaces into the wealth of buildings.</summary>
	internal static class WealthStanding
	{
		static readonly float[] Points = { -10f, CityScale.Start, 55f, CityScale.Highest };

		public static float PointsOf(int level) => Points[level];

		/// <summary>A home stands for its wealthiest resident. Null for a building that says nothing about wealth itself.</summary>
		public static int? Of(Building building) => building is Building_Normal_Residence home
			? Wealthiest(home)
			: WorkLevel.Known(building);

		/// <summary>How far a home and its rooms can be upgraded. Null while nobody lives there.</summary>
		public static int? HomeLimit(Building_Normal_Residence home) =>
			LabourMarket.StaffNeeded ? Wealthiest(home) : LevelRules.Highest;

		static int? Wealthiest(Building home)
		{
			int? highest = null;
			foreach (var someone in home.Inhabitants)
				if (someone != null && someone.TryGetComponent<Citizen_Civilian>(out var resident))
					highest = Mathf.Max(highest ?? 0, resident.Wealth.Level);
			return highest;
		}
	}
}
