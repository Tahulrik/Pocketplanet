using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;

/// <summary>Every way to travel further than on foot, and how they fit together.</summary>
internal sealed class Transit
{
    const float WalkSpeed = .667f;

    readonly Evacuation emergency;
    readonly PairService[] services;
    readonly List<ITransitCarrier> carriers = new();
    readonly List<TransitNetwork> networks = new();
    readonly TravelPlanner planner;
    readonly LandGroups lands;
    readonly LandGroups continents;

    internal Subway Subway { get; }
    internal Flights Flights { get; }
    internal Shipping Shipping { get; }

    internal Transit(IPlanet planet, Evacuation emergency)
    {
        this.emergency = emergency;
        Subway = new Subway(planet, MayRide);
        Flights = new Flights(planet, MayRide);
        Shipping = new Shipping(planet, MayRide);
        services = new PairService[] { Shipping, Flights };
        planner = new TravelPlanner(Reach.Land, networks);
        lands = new LandGroups(Reach.Land.LandAt);
        continents = new LandGroups(Reach.Land.ContinentAt);
    }

    // Crews are needed in an emergency, and criminals don't care about one.
    internal bool MayRide(CitizenBehaviour person) => person is not (Citizen_Civilian or Citizen_Guest) || !emergency.StopsTraffic || emergency.NeededOnDuty(person);

    internal bool Connects(float from, float to) => lands.Connected(from, to);

    /// <summary>Whether rides alone join the continents, without any bridge.</summary>
    internal bool Joins(float from, float to) => continents.Connected(from, to);

    internal float Seconds(float from, float to) => planner.Plan(from, to, WalkSpeed, true).Seconds;

    internal TravelPlan Plan(CitizenBehaviour person, float from, float to, float unitsPerSecond,
        IReadOnlyCollection<TransitStop> avoid = null) =>
        planner.Plan(from, to, unitsPerSecond, MayRide(person), avoid);

    internal bool Board(CitizenBehaviour person, TravelPlan plan)
    {
        foreach (var carrier in carriers)
            if (carrier.Network == plan.Network)
                return carrier.Board(person, plan);
        return false;
    }

    internal PairRoute RouteOf(Terminal terminal)
    {
        foreach (var service in services)
            if (service.RouteOf(terminal) is { } route)
                return route;
        return null;
    }

    internal void Tick(float seconds)
    {
        Subway.Tick(seconds);
        foreach (var service in services)
            service.Tick(seconds);
        CollectCarriers();
        lands.Rebuild(networks);
        continents.Rebuild(networks);
    }

    void CollectCarriers()
    {
        carriers.Clear();
        carriers.Add(Subway);
        foreach (var service in services)
            carriers.AddRange(service.Routes);
        networks.Clear();
        foreach (var carrier in carriers)
            networks.Add(carrier.Network);
    }
}
