using Saving;
using UnityEngine;

namespace Buildings
{
	internal sealed partial class BuildingWealth
	{
		const string Saved = "wealthPoints";
		const string SavedPush = "wealthPush";
		const string SavedLevel = "wealth";

		public static bool IsIn(SavedValues from) => from.Has(Saved) || from.Has(SavedLevel);

		public void Save(SavedValues to)
		{
			to.Set(Saved, real ?? Value);
			to.Set(SavedPush, push);
		}

		public void Load(SavedValues from)
		{
			Value = Read(from) ?? Value;
			push = from.Number(SavedPush);
		}

		static float? Read(SavedValues from)
		{
			if (from.Has(Saved))
				return Mathf.Clamp(from.Number(Saved), CityScale.Lowest, CityScale.Highest);
			return from.Has(SavedLevel) ? FromLevels(from.Number(SavedLevel)) : null;
		}

		// Older saves counted levels from 0 to 4. This gives the points that look the same.
		internal static float FromLevels(float levels) => levels < OrdinaryLook
			? Mathf.Lerp(CityScale.Lowest, CityScale.BadFrom, levels / OrdinaryLook)
			: Mathf.Lerp(CityScale.Start, CityScale.Highest, levels / OrdinaryLook - 1);
	}
}
