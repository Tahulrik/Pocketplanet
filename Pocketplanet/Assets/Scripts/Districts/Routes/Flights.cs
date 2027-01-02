using System;
using Buildings;
using Citizens;
using PocketPlanet.Planet;

/// <summary>Planes that fly over the surface between airports. What can happen to them in the air is up to <see cref="Airliner"/>.</summary>
internal sealed class Flights : PairService
{
    internal Flights(IPlanet planet, Predicate<CitizenBehaviour> mayRide) : base(planet, mayRide) { }

    protected override TransitSettings Settings => Timetable;
    internal static TransitSettings Timetable { get; } = new()
    {
        Speed = 6.25f, StopSeconds = 10f, StairSeconds = 1f, Trains = 1, Carriages = 1, WindowsPerCarriage = 5
    };

    protected override float ShortestCourse => 3f;

    protected override bool Serves(Terminal terminal) => terminal is Airport;

    protected override Course Chart(Terminal from, Terminal to) =>
        FlightPath.Between(Planet.Frame, StandOf(from), StandOf(to));

    // Arcs grow to the left for someone standing on the planet.
    PlanetCoord StandOf(Terminal airport)
    {
        var stand = airport.BoardingArea.Berth;
        return new PlanetCoord(ArcRange.Wrap(Reach.ArcOf(airport) - stand.x, Planet.Frame.Circumference), stand.y);
    }

    protected override void Opened(PairRoute route) => Airliner.Launch(route, Planet.Frame);
}
