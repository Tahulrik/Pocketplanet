using Saving;
using UnityEngine;

namespace Buildings
{
	internal sealed partial class BuildingWealth
	{
		const string Saved = "wealthPoints";
		const string SavedGoal = "wealthPointsGoal";
		const string SavedLevel = "wealth";
		const string SavedLevelGoal = "wealthGoal";

		public static bool IsIn(SavedValues from) => from.Has(Saved) || from.Has(SavedLevel);

		public void Save(SavedValues to)
		{
			var (value, aim) = real ?? (Value, goal);
			to.Set(Saved, value);
			if (aim.HasValue)
				to.Set(SavedGoal, aim.Value);
		}

		public void Load(SavedValues from)
		{
			Value = Read(from, Saved, SavedLevel) ?? Value;
			goal = Read(from, SavedGoal, SavedLevelGoal);
		}

		static float? Read(SavedValues from, string points, string level)
		{
			if (from.Has(points))
				return Mathf.Clamp(from.Number(points), CityScale.Lowest, CityScale.Highest);
			return from.Has(level) ? FromLevels(from.Number(level)) : null;
		}

		// Older saves counted levels from 0 to 4. This gives the points that look the same.
		internal static float FromLevels(float levels) => levels < OrdinaryLook
			? Mathf.Lerp(CityScale.Lowest, CityScale.BadFrom, levels / OrdinaryLook)
			: Mathf.Lerp(CityScale.Start, CityScale.Highest, levels / OrdinaryLook - 1);
	}
}
