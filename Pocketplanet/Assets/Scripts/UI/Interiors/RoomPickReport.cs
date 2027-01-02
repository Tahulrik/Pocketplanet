using System.Linq;
using Buildings;

/// <summary>What the pop-up of a room says about the picks of the player.</summary>
internal static class RoomPickReport
{
	const string Adds = "It adds to what this room gives already";

	public static string ChoiceIn(IPickRoom room) => room is HomeRoom
		? $"{Adds}. People keep the happiness after one visit"
		: $"{Adds}. Every worker restocks 1 item in {ShopStock.SecondsPerItem:0} s. Customers get the happiness once";

	public static string Of(IPickRoom room)
	{
		var gives = room.Choices.Where(pick => room.Given(pick) > 0).Select(pick => Gain(pick, room.Given(pick)));
		return string.Join("   ·   ", gives.DefaultIfEmpty("Nothing extra yet"));
	}

	public static string Gain(RoomPick pick, int amount) => pick switch
	{
		RoomPick.People => $"Room for {amount} more",
		RoomPick.Stock => $"Stock +{amount}",
		RoomPick.Workers => $"Workers +{amount}",
		_ => $"Happiness +{amount}"
	};
}
