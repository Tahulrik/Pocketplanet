using System.Collections.Generic;
using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>One spaceplane and its pad: who boards, when it flies, and how everyone gets home.</summary>
internal sealed class Spaceport
{
    internal const int Seats = 4;
    internal const int Boost = 30;
    const float BoardingSeconds = 40f;
    const float StaySeconds = 40f;
    const float RestSeconds = 20f;
    const float LandingBurn = .35f;

    enum Stage
    {
        Home,
        Boarding,
        Climbing,
        Docked,
        Landing
    }

    readonly Building_PublicService_MissileSilo silo;
    readonly OrbitFleet orbit;
    readonly PlanetFrame frame;
    readonly SpaceplaneModel plane;
    readonly List<BoardPlane> bookings = new();
    List<SpaceTrip> passengers = new();
    Stage stage = Stage.Home;
    SpaceStation station;
    Berth berth;
    RocketCourse course;
    float clock = RestSeconds;
    float flight;
    bool closed;

    internal Spaceport(Building_PublicService_MissileSilo silo, OrbitFleet orbit, PlanetFrame frame, int slot)
    {
        this.silo = silo;
        this.orbit = orbit;
        this.frame = frame;
        plane = new SpaceplaneModel(silo.Facade, silo.GetComponent<RowDepthStyle>(), slot);
    }

    internal bool Expects(BoardPlane booking) => stage == Stage.Boarding && bookings.Contains(booking);

    internal bool Accepts(CitizenBehaviour person) =>
        !closed && silo.IsOperational && !silo.IsOnFire && !silo.IsUnderRepair && IsOpenForBooking && Reach.SameLand(person, silo);

    /// <summary>On its way to or from the station.</summary>
    internal bool InTheAir => stage is Stage.Climbing or Stage.Landing;

    bool IsOpenForBooking => stage == Stage.Boarding ? bookings.Count < Seats
        : stage == Stage.Home && clock >= RestSeconds && NextStation != null;

    /// <summary>Only for someone the port accepts. The first booking keeps a wing for the whole trip.</summary>
    internal BoardPlane Book(Citizen_Civilian person)
    {
        if (stage == Stage.Home)
        {
            station = NextStation;
            berth = station.Reserve();
            stage = Stage.Boarding;
            clock = 0;
        }
        var booking = new BoardPlane(person, silo, this);
        bookings.Add(booking);
        return booking;
    }

    internal void Tick(float seconds)
    {
        switch (stage)
        {
            case Stage.Home:
                clock += seconds;
                break;
            case Stage.Boarding:
                Board(seconds);
                break;
            case Stage.Climbing:
                Climb(seconds);
                break;
            case Stage.Docked:
                Stay(seconds);
                break;
            case Stage.Landing:
                Descend(seconds);
                break;
        }
    }

    void Board(float seconds)
    {
        bookings.RemoveAll(booking => !booking.Holds);
        if (bookings.Count == 0 || berth.Lost || !silo.IsOperational || silo.IsOnFire)
        {
            CancelBoarding();
            return;
        }
        int waiting = Waiting;
        if (waiting == 0 || silo.IsUnderRepair)
            return;
        clock += seconds;
        if (waiting == bookings.Count || clock >= BoardingSeconds)
            Depart();
    }

    int Waiting
    {
        get
        {
            int people = 0;
            foreach (var booking in bookings)
                if (booking.IsWaiting)
                    people++;
            return people;
        }
    }

    SpaceStation NextStation => orbit.Stations.WithFreeBerth(frame.ToCoord(plane.PadCentre).Arc);

    // Everyone inside or on the way finds that the port no longer expects them, and leaves.
    void CancelBoarding()
    {
        bookings.Clear();
        ReleaseBerth();
        stage = Stage.Home;
        clock = RestSeconds;
    }

    void Depart()
    {
        foreach (var booking in bookings)
        {
            if (!booking.IsWaiting)
                continue;
            var person = booking.Self;
            booking.StopAction();
            passengers.Add(new SpaceTrip(person));
        }
        bookings.Clear();
        course = new DockCourse(frame, frame.ToCoord(station.BerthPoint(berth)), frame.ToCoord(plane.PadCentre).Arc);
        plane.LiftOff();
        AudioManager.Active?.At(Cue.Launch, plane.Centre, .49f);
        flight = 0;
        stage = Stage.Climbing;
    }

    void Climb(float seconds)
    {
        if (berth.Lost)
        {
            TurnBack();
            return;
        }
        flight = Mathf.Min(1, flight + seconds / course.Seconds);
        Fly(seconds, Mathf.Clamp01(flight * 10) * Mathf.Clamp01((1 - flight) * 10));
        if (flight < 1)
            return;
        clock = 0;
        stage = Stage.Docked;
        berth.Visitors = Aboard;
    }

    void Stay(float seconds)
    {
        if (berth.Lost)
        {
            TurnBack();
            return;
        }
        berth.Visitors = Aboard;
        plane.Fly(station.BerthPoint(berth), frame.UprightRotation(station.Arc), 1, 0, seconds);
        clock += seconds;
        if (clock < StaySeconds)
            return;
        berth.Visitors = 0;
        stage = Stage.Landing;
    }

    void TurnBack()
    {
        Escape(0);
        stage = Stage.Landing;
    }

    void Descend(float seconds)
    {
        flight = Mathf.Max(0, flight - seconds / course.Seconds);
        Fly(seconds, Mathf.Clamp01((LandingBurn - flight) * 10));
        if (flight > 0)
            return;
        plane.Settle();
        foreach (var passenger in passengers)
            passenger.End(Boost);
        passengers.Clear();
        ReleaseBerth();
        clock = 0;
        stage = Stage.Home;
    }

    // The nose points along the way up, also on the way down, so it lands on its tail.
    void Fly(float seconds, float burn)
    {
        const float nearby = .01f;
        var pad = frame.ToCoord(plane.PadCentre);
        var below = frame.ToWorld(course.At(pad, Mathf.Max(0, flight - nearby)));
        var above = frame.ToWorld(course.At(pad, Mathf.Min(1, flight + nearby)));
        plane.Fly(frame.ToWorld(course.At(pad, flight)), Quaternion.LookRotation(Vector3.forward, above - below), flight, burn, seconds);
    }

    int Aboard
    {
        get
        {
            int people = 0;
            foreach (var passenger in passengers)
                if (passenger.Exists)
                    people++;
            return people;
        }
    }

    void Escape(int boost)
    {
        if (passengers.Count > 0)
            orbit.Escape(new EscapeCapsule(frame, frame.ToCoord(plane.Centre), frame.ToCoord(silo.transform.position), passengers, boost));
        passengers = new List<SpaceTrip>();
    }

    void ReleaseBerth()
    {
        if (berth == null)
            return;
        berth.Visitors = 0;
        station.Release(berth);
        berth = null;
    }

    /// <summary>The silo is gone. Whoever was up already keeps the boost.</summary>
    internal void Close()
    {
        if (closed)
            return;
        closed = true;
        bookings.Clear();
        Escape(stage is Stage.Docked or Stage.Landing ? Boost : 0);
        ReleaseBerth();
        if (stage is Stage.Climbing or Stage.Docked or Stage.Landing)
            plane.Remove();
        stage = Stage.Home;
    }

    internal string Describe() => stage switch
    {
        Stage.Boarding => $"Spaceplane boarding {Waiting} / {Seats}",
        Stage.Climbing => $"Spaceplane flying up · {Aboard} on board",
        Stage.Docked => $"Spaceplane at the station · {Aboard} visiting",
        Stage.Landing => "Spaceplane flying home",
        _ => NextStation != null ? "Spaceplane ready" : "Spaceplane needs a free habitation wing"
    };
}
