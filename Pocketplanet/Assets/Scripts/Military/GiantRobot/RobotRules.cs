namespace Military
{
	/// <summary>Everything to tune about the giant robot. Strength is in health, of which Blockzilla has 100.</summary>
	internal static class RobotRules
	{
		internal const float Health = 180f;
		internal const float MendedPerSecond = 1.5f;
		/// <summary>The share of its health it needs before it leaves its hangar.</summary>
		internal const float ReadyShare = .6f;

		internal const float Blow = 9f;
		internal const float BlowInterval = 2.8f;
		/// <summary>How far from the middle of the monster it fights.</summary>
		internal const float Reach = 1.35f;
		internal const float OutOfReach = 1.9f;

		internal const float FlightSpeed = 3.5f;
		internal const float ClimbSpeed = 1.5f;
		internal const float Cruise = 2.2f;

		/// <summary>An arrival about every 25 minutes of play.</summary>
		internal const float ArrivalCheckSeconds = 60f;
		internal const float ArrivalChance = 1f / 25f;
		internal const int SmallestCity = 5;
	}
}
