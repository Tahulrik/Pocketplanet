using System;
using Buildings;
using Citizens;
using PocketPlanet.Planet;

/// <summary>Ships that sail between harbors, along the rim and over the planet's map.</summary>
internal sealed class Shipping : PairService
{
    readonly SeaChart chart;

    internal Shipping(IPlanet planet, Predicate<CitizenBehaviour> mayRide) : base(planet, mayRide) =>
        chart = new SeaChart(planet.BlockMap, planet.Biomes, planet.Frame);

    protected override TransitSettings Settings => Timetable;
    internal static TransitSettings Timetable { get; } = new()
    {
        Speed = 1.6f, StopSeconds = 8f, StairSeconds = 1f, Trains = 1, Carriages = 1, WindowsPerCarriage = 4
    };

    protected override float ShortestCourse => 1.5f;

    protected override bool Serves(Terminal terminal) => terminal is Harbor;

    protected override Course Chart(Terminal from, Terminal to) =>
        MooringOf(from) is { } start && MooringOf(to) is { } end ? chart.Find(start, end) : null;

    Mooring? MooringOf(Terminal harbor) =>
        Mooring.Beside(Planet.Surface.Profile, harbor.ReservedRange(Planet), harbor.BoardingArea.Berth.x, ShipApproach.HalfLength);
}
