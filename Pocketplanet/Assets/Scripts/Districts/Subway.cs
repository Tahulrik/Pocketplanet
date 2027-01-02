using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>Runs the trains between the stations that stand, and carries the people who ride them.</summary>
internal sealed class Subway : ITransitCarrier
{
    const float Depth = 1.9f;
    readonly PlanetFrame frame;
    readonly RideList rides;
    readonly Dictionary<SubwayStation, TransitStop> stops = new();
    readonly List<SubwayStation> closed = new();

    internal TransitSettings Settings { get; } = new();
    public TransitNetwork Network { get; }
    internal IReadOnlyList<SubwayRide> Rides => rides.All;

    internal Subway(IPlanet planet, System.Predicate<CitizenBehaviour> mayRide)
    {
        frame = planet.Frame;
        Network = new TransitNetwork(planet.Frame.Circumference, Settings);
        rides = new RideList(Network, mayRide, PlaceOf);
    }

    internal TransitStop StopOf(SubwayStation station) => stops.GetValueOrDefault(station);

    public bool Board(CitizenBehaviour person, TravelPlan plan) => rides.Board(person, plan);

    internal void Tick(float seconds)
    {
        CloseStops();
        OpenStops();
        FitStations();
        rides.Advance(seconds);
    }

    Vector2 PlaceOf(TransitTrip trip) => frame.ToWorld(new PlanetCoord(trip.Arc, -Depth));

    void FitStations()
    {
        foreach (var (station, stop) in stops)
            stop.StairSeconds = station.StairSeconds;
        Network.FitSeats((Settings.Carriages + ExtraCarriages) * Settings.WindowsPerCarriage);
    }

    /// <summary>All trains share one tunnel, so every station that grew adds to them, until they are at their longest.</summary>
    internal int ExtraCarriages
    {
        get
        {
            int extra = 0;
            foreach (var station in stops.Keys)
                extra += station.ExtraCarriages;
            return Mathf.Min(extra, LevelRules.MostExtraCarriages);
        }
    }

    void OpenStops()
    {
        for (int i = 0; i < SubwayStation.All.Count; i++)
        {
            var station = SubwayStation.All[i];
            if (!station.Open || stops.ContainsKey(station))
                continue;
            var stop = Network.AddStop(Reach.ArcOf(station));
            if (stop != null)
                stops.Add(station, stop);
        }
    }

    void CloseStops()
    {
        closed.Clear();
        foreach (var station in stops.Keys)
            if (station == null || !station.Open || !Reach.StandsAt(station, stops[station].Street))
                closed.Add(station);
        foreach (var station in closed)
        {
            Network.RemoveStop(stops[station]);
            stops.Remove(station);
        }
    }
}
