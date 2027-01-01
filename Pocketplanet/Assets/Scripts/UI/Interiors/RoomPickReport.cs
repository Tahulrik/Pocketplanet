using System.Collections.Generic;
using Buildings;
using Citizens;

/// <summary>What the pop-up of a home room says about the picks of the player.</summary>
internal static class RoomPickReport
{
	public const string Choice = "It adds to what this room gives already. People keep the happiness after one visit";

	public static string Of(HomeRoom room)
	{
		var gives = new List<string>();
		if (room.Places > 0)
			gives.Add(People(room.Places));
		if (room.Bonus > 0)
			gives.Add($"Happiness +{room.Bonus}");
		return gives.Count > 0 ? string.Join("   ·   ", gives) : "Nothing extra yet";
	}

	public static string People(int count) => $"Room for {count} more";
}
