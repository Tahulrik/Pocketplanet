using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Buildings
{
	/// <summary>Every home there is, by plot and level. Homes with the same plot and level only look different.</summary>
	internal static class HomeCatalog
	{
		static readonly BuildingSize[] Levels = { BuildingSize.Small, BuildingSize.Medium, BuildingSize.Large };
		static ILookup<(PlotSize, BuildingSize), Building_Normal_Residence> homes;

		static ILookup<(PlotSize, BuildingSize), Building_Normal_Residence> Homes => homes ??=
			Resources.LoadAll<Building_Normal_Residence>("Buildings").OrderBy(home => home.name, System.StringComparer.Ordinal)
				.ToLookup(home => (PlotRules.SizeOf(home), home.buildingSize));

		public static IReadOnlyList<Building_Normal_Residence> Looks(PlotSize plot, BuildingSize level) => Homes[(plot, level)].ToArray();

		public static IReadOnlyList<Building_Normal_Residence> Looks(Building_Normal_Residence home) =>
			Looks(PlotRules.SizeOf(home), home.buildingSize);

		public static Building_Normal_Residence Find(string name) =>
			Homes.SelectMany(home => home).FirstOrDefault(home => home.name == name);

		public static int LevelOf(Building_Normal_Residence home) => System.Array.IndexOf(Levels, home.buildingSize) + 1;

		/// <summary>The same plot one level higher, or null at the top. It keeps the number of its look.</summary>
		public static Building_Normal_Residence Above(Building_Normal_Residence home) => Beside(home, 1);

		public static Building_Normal_Residence AnyLook(Building_Normal_Residence home)
		{
			var looks = Looks(home);
			return looks[Random.Range(0, looks.Count)];
		}

		public static Building_Normal_Residence Below(Building_Normal_Residence home) => Beside(home, -1);

		static Building_Normal_Residence Beside(Building_Normal_Residence home, int steps)
		{
			int level = LevelOf(home) - 1 + steps;
			if (level < 0 || level >= Levels.Length)
				return null;
			var looks = Looks(PlotRules.SizeOf(home), Levels[level]);
			return looks.Count == 0 ? null : looks[NumberOf(home) % looks.Count];
		}

		static int NumberOf(Building_Normal_Residence home)
		{
			var picture = home.Facade.sprite;
			return Mathf.Max(0, Looks(home).ToList().FindIndex(look => look.Facade.sprite == picture));
		}
	}
}
