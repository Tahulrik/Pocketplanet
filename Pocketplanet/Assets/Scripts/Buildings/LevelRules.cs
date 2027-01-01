namespace Buildings
{
	/// <summary>Everything to tune about the three levels of stations and landmarks. Lists start at level 1.</summary>
	internal static class LevelRules
	{
		internal const int Highest = 3;
		internal const int HealthPerLevel = 100;

		internal const int SeatsPerLevel = 2;
		internal const int MostExtraCarriages = 2;
		internal static readonly float[] StairSeconds = { 1.6f, 1.1f, .6f };

		internal static readonly float[] FactoryRange = { 8f, 10f, 12f };
		internal static readonly int[] FactoryShops = { 4, 5, 6 };
		internal static readonly int[] FactoryVans = { 1, 2, 3 };

		/// <summary>How far a crew goes on foot.</summary>
		internal static readonly float[] StationRange = { 3f, 5f, 7f };
		/// <summary>The share of any damage that its walls keep out.</summary>
		internal static readonly int[] StationProtection = { 0, 20, 30 };
		internal static readonly int[] StationModules = { 0, 2, 3 };
		internal const int MostOfOneModule = 2;
		internal const int HelipadLevel = 3;

		static readonly float[] WorkSeconds = { 0f, 90f, 150f };

		internal static T At<T>(T[] perLevel, int level) => perLevel[level - 1];

		internal static int PriceOf(int level) => level < Highest ? UpgradePrice.SecondLevel : UpgradePrice.ThirdLevel;

		internal static float SecondsFor(int level) => At(WorkSeconds, level);
	}
}
