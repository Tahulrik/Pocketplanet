using System;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Ships that sail over the planet's map between harbors.</summary>
internal sealed class Shipping : PairService
{
    readonly SeaChart chart;
    readonly float waterRadius;

    internal Shipping(IPlanet planet, Predicate<CitizenBehaviour> mayRide) : base(planet, mayRide)
    {
        chart = new SeaChart(planet.BlockMap, planet.Biomes);
        waterRadius = planet.Frame.Radius - planet.BlockMap.BlockSize / 2f;
    }

    protected override TransitSettings Settings { get; } = new()
    {
        Speed = 1.6f, StopSeconds = 8f, StairSeconds = 1f, Trains = 1, Carriages = 1, WindowsPerCarriage = 4
    };

    protected override bool Serves(Terminal terminal) => terminal is Harbor;

    protected override Course Chart(Terminal from, Terminal to) => chart.Find(WaterBeside(from), WaterBeside(to));

    Vector2 WaterBeside(Terminal harbor)
    {
        var profile = Planet.Surface.Profile;
        var quay = harbor.ReservedRange(Planet);
        float beside = (quay.Length + Planet.BlockMap.BlockSize) / 2f;
        return Planet.Frame.Outward(quay.Center + Beaches.SeaSide(profile, quay) * beside) * waterRadius;
    }
}
