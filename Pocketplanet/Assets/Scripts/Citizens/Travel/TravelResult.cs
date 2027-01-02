namespace Citizens
{
	internal enum TravelResult
	{
		OnTheWay,
		/// <summary>There is a way, but every waiting room on it is full.</summary>
		TurnedAway,
		Unreachable
	}
}
