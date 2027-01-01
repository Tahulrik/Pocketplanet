using System;
using Buildings;
using Citizens;
using PocketPlanet.Planet;

/// <summary>Planes that fly over the surface between airports. What can happen to them in the air is up to <see cref="Airliner"/>.</summary>
internal sealed class Flights : PairService
{
    internal Flights(IPlanet planet, Predicate<CitizenBehaviour> mayRide) : base(planet, mayRide) { }

    protected override TransitSettings Settings { get; } = new()
    {
        Speed = 9f, StopSeconds = 10f, StairSeconds = 1f, Trains = 1, Carriages = 1, WindowsPerCarriage = 5
    };

    protected override bool Serves(Terminal terminal) => terminal is Airport;

    protected override Course Chart(Terminal from, Terminal to) =>
        FlightPath.Between(Planet.Frame, Reach.ArcOf(from), Reach.ArcOf(to));

    protected override void Opened(PairRoute route) => Airliner.Launch(route, Planet.Frame);
}
