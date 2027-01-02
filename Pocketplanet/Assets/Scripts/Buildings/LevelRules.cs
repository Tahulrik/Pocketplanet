namespace Buildings
{
	/// <summary>Everything to tune about the three levels of stations, landmarks, plants and the bank. Lists start at level 1.</summary>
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

		/// <summary>How long a power or water plant runs on after its worker left.</summary>
		internal static readonly float[] PlantReserve = { Citizens.Jobs.JobRules.UnattendedSeconds, 300f, float.PositiveInfinity };
		/// <summary>The share of its damage that a fire still does, by the best water plant.</summary>
		internal static readonly float[] FireShare = { 1f, .75f, .5f };

		internal static readonly int[] BankRoom = { Treasury.BankRoom, 150, 200 };
		/// <summary>Points a day for every ten saved.</summary>
		internal static readonly int[] InterestPerTen = { 0, 1, 2 };
		internal static readonly int[] MostInterest = { 0, 3, 5 };

		static readonly float[] WorkSeconds = { 0f, 90f, 150f };

		internal static T At<T>(T[] perLevel, int level) => perLevel[level - 1];

		internal static int PriceOf(int level) =>
			UpgradePrice.Today(level < Highest ? UpgradePrice.SecondLevel : UpgradePrice.ThirdLevel);

		internal static float SecondsFor(int level) => At(WorkSeconds, level);
	}
}
