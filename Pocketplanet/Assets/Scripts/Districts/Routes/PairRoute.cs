using System;
using System.Collections.Generic;
using Buildings;
using Citizens;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>
/// One ship or plane that goes back and forth between two terminals. It runs like a train on a circle of twice
/// the course, with a terminal at the start and one halfway.
/// </summary>
internal sealed class PairRoute : ITransitCarrier
{
    const float AtTerminal = 1e-3f;
    const float ReplacementSeconds = 20f;
    const float FlungApart = .25f;
    const float NumbersPerUnit = 10f;

    readonly PlanetFrame frame;
    readonly RideList rides;
    readonly Dictionary<Terminal, TransitStop> stops = new();
    readonly List<Terminal> closed = new();
    readonly float firstStreet;
    readonly float secondStreet;
    readonly float speed;
    readonly int plainSeats;
    bool isClosing;
    float replacedAt;

    internal PairRoute(Terminal first, Terminal second, Course course, TransitSettings settings, PlanetFrame frame,
        Predicate<CitizenBehaviour> mayRide)
    {
        this.frame = frame;
        Course = course;
        First = first;
        Second = second;
        speed = settings.Speed;
        plainSeats = settings.Windows;
        firstStreet = Reach.ArcOf(first);
        secondStreet = Reach.ArcOf(second);
        Network = new TransitNetwork(2f * course.Length, settings);
        stops.Add(first, Network.AddStop(0f, firstStreet));
        stops.Add(second, Network.AddStop(course.Length, secondStreet));
        rides = new RideList(Network, mayRide, PlaceOf);
    }

    /// <summary>Follows from where the two terminals stand, so it is the same after loading.</summary>
    internal int Number => Mathf.RoundToInt((firstStreet + secondStreet) * NumbersPerUnit);

    public TransitNetwork Network { get; }
    internal Course Course { get; }
    internal Terminal First { get; }
    internal Terminal Second { get; }
    internal IReadOnlyList<SubwayRide> Rides => rides.All;
    internal TransitTrain Vehicle => Network.Trains.Count > 0 ? Network.Trains[0] : null;

    /// <summary>With a terminal gone the last trip is still finished, so nobody is left on the way.</summary>
    internal bool IsOver => isClosing && Time.time >= replacedAt && Network.Trains.Count == 0 && rides.All.Count == 0;

    public bool Board(CitizenBehaviour person, TravelPlan plan) => rides.Board(person, plan);

    internal bool Uses(Terminal terminal) => stops.ContainsKey(terminal);

    internal TransitStop StopOf(Terminal terminal) => stops.GetValueOrDefault(terminal);

    /// <summary>How far the ship or plane still is from a terminal along the course.</summary>
    internal float DistanceTo(Terminal terminal)
    {
        float travelled = Course.Fold(Vehicle.Arc);
        return terminal == First ? travelled : Course.Length - travelled;
    }

    /// <summary>The last stretch before a terminal, where the full-size ship is shown.</summary>
    internal float ApproachTo(Terminal terminal) => terminal == First ? Course.FirstApproach : Course.SecondApproach;

    /// <summary>Whether it sails or flies from the first terminal to the second.</summary>
    internal bool IsOutbound => Vehicle is { } vehicle && vehicle.Arc <= Course.Length == vehicle.Direction > 0;

    internal bool IsHeadingFor(Terminal terminal) => Vehicle is { At: null } && IsOutbound == (terminal != First);

    /// <summary>The direction in which it leaves this terminal.</summary>
    internal Vector2 WayOutOf(Terminal terminal) =>
        terminal == First ? Course.At(1f) - Course.At(0f) : Course.At(Course.Length - 1f) - Course.At(Course.Length);

    /// <summary>Where it is right now, or null while it stands at a terminal or falls.</summary>
    internal Vector2? Underway => Vehicle is { At: null } && Fall == null ? Place : null;

    /// <summary>Where it is on its course, also at a terminal. Null when there is none.</summary>
    internal Vector2? Place => Vehicle is { } vehicle ? frame.Center + Course.At(Course.Fold(vehicle.Arc)) : null;

    /// <summary>Null while nothing is wrong with it.</summary>
    internal EngineTrouble Trouble { get; private set; }

    /// <summary>Null unless it is coming down.</summary>
    internal CrashDive Fall { get; private set; }

    internal float Travelled => Course.Fold(Vehicle.Arc);
    float Pace => Trouble == null || Vehicle == null ? 1f : Trouble.Pace(Underway != null);
    internal float SecondsLeft => (IsOutbound ? Course.Length - Travelled : Travelled) / (speed * Pace);

    internal Vector2 PlaceIn(float seconds) =>
        frame.Center + Course.At(Travelled + (IsOutbound ? 1f : -1f) * seconds * speed * Pace);

    internal void Damage() => Trouble ??= new EngineTrouble();

    internal void BringDown()
    {
        if (Underway is not { } place)
            return;
        var ahead = Course.DirectionAt(Travelled) * (IsOutbound ? speed : -speed);
        Fall = new CrashDive(frame, place, Vector2.Dot(ahead, Vector2.Perpendicular((place - frame.Center).normalized)));
    }

    /// <summary>Flings everyone aboard to the ground, fainted. The terminals get a new one after a while.</summary>
    void Wreck(float arc)
    {
        float below = Reach.Land.Shore(arc);
        var aboard = new List<CitizenBehaviour>();
        foreach (var ride in rides.All)
            if (ride.Trip.Stage == TripStage.Riding)
                foreach (var rider in ride.Riders)
                    if (rider.Exists)
                        aboard.Add(rider.Person);
        isClosing = true;
        replacedAt = Time.time + ReplacementSeconds;
        foreach (var stop in stops.Values)
            Network.RemoveStop(stop);
        var ground = Reach.Land.Within(below, FlungApart * aboard.Count / 2f);
        for (int i = 0; i < aboard.Count; i++)
            Fling(aboard[i], ArcRange.Wrap(ground.Start + ground.Length * (i + 1) / (aboard.Count + 1), frame.Circumference));
    }

    void Fling(CitizenBehaviour person, float arc)
    {
        Vector3 ground = frame.ToWorld(new PlanetCoord(arc, 0f));
        ground.z = person.transform.position.z;
        person.transform.position = ground;
        person.stats.TakeDamage(person.stats.MaxHealth);
    }

    internal void Tick(float seconds)
    {
        if (Fall != null)
        {
            FallFurther(seconds);
            return;
        }
        CloseStops();
        FitSeats();
        rides.Advance(seconds * Pace);
        Repair(seconds);
    }

    void FallFurther(float seconds)
    {
        Fall.Tick(seconds);
        if (!Fall.HasLanded)
            return;
        var place = Fall.Coord;
        Fall = null;
        Wreck(place.Arc);
        CrashSite.Burn(frame.ToWorld(place));
    }

    void Repair(float seconds)
    {
        Trouble?.Tick(Underway != null, seconds);
        if (Trouble is { IsRepaired: true })
            Trouble = null;
    }

    // Both terminals add to the one vessel they share.
    void FitSeats()
    {
        int extra = 0;
        foreach (var terminal in stops.Keys)
            extra += terminal.ExtraSeats;
        Network.FitSeats(plainSeats + extra);
    }

    void CloseStops()
    {
        closed.Clear();
        foreach (var terminal in stops.Keys)
            if (terminal == null || !terminal.Open || !Reach.StandsAt(terminal, stops[terminal].Street))
                closed.Add(terminal);
        foreach (var terminal in closed)
        {
            isClosing = true;
            Network.RemoveStop(stops[terminal]);
            stops.Remove(terminal);
        }
    }

    Vector2 PlaceOf(TransitTrip trip)
    {
        float travelled = Course.Fold(trip.Arc);
        if (travelled < AtTerminal)
            return frame.ToWorld(new PlanetCoord(firstStreet, 0f));
        if (travelled > Course.Length - AtTerminal)
            return frame.ToWorld(new PlanetCoord(secondStreet, 0f));
        return frame.Center + Course.At(travelled);
    }
}
