namespace Citizens
{
	/// <summary>
	/// Every number about happiness. Each good thing is a buff that somebody keeps until something bad happens.
	/// Bad things cost a set amount once. Happiness never changes by time alone.
	/// </summary>
	internal static class HappinessRules
	{
		/// <summary>Only somebody who has been to the space station can be happier than 100.</summary>
		internal const int SpaceLimit = CityScale.Highest + 30;

		internal const int Chat = 3;
		internal const float SecondsBetweenChats = 180f;
		internal const int Satellite = 3;
		internal const int Fireworks = 5;
		/// <summary>How much of a setback a new home makes up for.</summary>
		internal const int NewHome = 10;

		internal const int Robbed = 10;
		internal const int LostHome = 15;
		internal const int LostJob = 5;
		/// <summary>Lasts for as long as nobody in a home has work of its level, or somebody lives in a worse home than the one they lost.</summary>
		internal const int HomeTrouble = 40;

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
