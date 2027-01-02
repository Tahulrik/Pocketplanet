using Buildings;
using UnityEngine;

namespace Saving
{
	/// <summary>The level of a station or landmark in a saved city.</summary>
	internal static class SavedLevel
	{
		const string Key = "level";

		public static void Write(SavedValues to, int level) => to.Set(Key, level);

		public static bool TryRead(SavedValues from, out int level)
		{
			level = from.Has(Key) ? Mathf.Clamp(from.Whole(Key), 1, LevelRules.Highest) : 0;
			return level > 0;
		}

		/// <summary>For one saved before its size was worth a level.</summary>
		public static void AddHealthOfOneLevel(SavedValues from)
		{
			from.Set("extraHealth", from.Number("extraHealth") + LevelRules.HealthPerLevel);
			if (from.Has("health"))
				from.Set("health", from.Number("health") + LevelRules.HealthPerLevel);
		}
	}
}
