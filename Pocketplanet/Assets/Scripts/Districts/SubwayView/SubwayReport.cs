using PocketPlanet.Planet;

/// <summary>What a subway station says about the line.</summary>
internal static class SubwayReport
{
    internal static string Describe(Subway subway)
    {
        int stations = subway.Network.Stops.Count;
        if (stations < 2)
            return "Build one more station to start the trains";
        int riding = 0, waiting = 0;
        foreach (var ride in subway.Rides)
        {
            if (ride.Trip.Stage == TripStage.Riding)
                riding += ride.Riders.Count;
            else if (!ride.Trip.IsGoingUp)
                waiting += ride.Riders.Count;
        }
        return $"{stations} stations · {riding} riding · {waiting} waiting";
    }
}
