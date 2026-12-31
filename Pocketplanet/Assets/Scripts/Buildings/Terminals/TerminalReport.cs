using PocketPlanet.Planet;

namespace Buildings
{
	internal static class TerminalReport
	{
		internal static string Describe(Terminal terminal)
		{
			var route = terminal.Route;
			if (route == null)
				return terminal.NoPartner;
			if (route.Vehicle == null)
				return $"A new {terminal.Vehicle.ToLowerInvariant()} is on its way";
			int aboard = 0, waiting = 0;
			foreach (var ride in route.Rides)
			{
				if (ride.Trip.Stage == TripStage.Riding)
					aboard += ride.Riders.Count;
				else if (!ride.Trip.IsGoingUp)
					waiting += ride.Riders.Count;
			}
			int seats = route.Vehicle.Seats.Count;
			return $"{terminal.Vehicle} · {aboard} / {seats} aboard · {waiting} waiting";
		}
	}
}
