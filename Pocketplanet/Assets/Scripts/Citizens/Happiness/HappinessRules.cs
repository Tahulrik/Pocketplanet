namespace Citizens
{
	/// <summary>
	/// Every number about happiness. Whatever happens to somebody changes their happiness once, and they keep the change.
	/// It never changes by time alone, and nothing is taken back because its source is gone.
	/// </summary>
	internal static class HappinessRules
	{
		/// <summary>Joys that come again and again lift nobody above this, or everybody would end at the top.</summary>
		internal const int EverydayLimit = 30;
		/// <summary>The first trip to space is the only thing that lifts somebody past 100.</summary>
		internal const int SpaceLimit = CityScale.Highest + 30;

		internal const int Chat = 3;
		internal const float SecondsBetweenChats = 180f;
		internal const int NewHome = 10;

		internal const int Fainted = -10;
		internal const int Robbed = -10;
		internal const int LostHome = -15;
		internal const int LostJob = -5;

		/// <summary>A lasting problem that was gone for this long counts again when it comes back.</summary>
		internal const float SecondsToGetOverIt = 120f;
		internal const float SecondsWithoutFood = 60f;
		internal const int NoFood = 10;
		internal const int Burning = 10;
		internal const int NoUtilities = 5;
		internal const int Sheltered = 4;
		internal const int ShelteredWithoutFood = 15;
		internal const int NearbyDestruction = 5;
		internal const float NearbyDistance = 2.5f;
	}
}
