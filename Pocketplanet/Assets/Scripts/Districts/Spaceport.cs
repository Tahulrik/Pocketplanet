using System.Collections.Generic;
using Buildings;
using Citizens;
using Citizens.Actions;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>One spaceplane and its pad: who sits in it, its fixed timetable, and how everyone gets home.</summary>
internal sealed class Spaceport
{
    internal const int Seats = 4;
    internal const int Boost = 30;
    const float PadSeconds = 40f;
    const float StaySeconds = 40f;
    const float ReplacementSeconds = 20f;
    const float LandingBurn = .35f;
    const float PlaneRadius = .3f;
    const float DockingSpeed = 1.5f;

    enum Stage
    {
        Home,
        Climbing,
        Docked,
        Landing,
        Wrecked
    }

    readonly Building_PublicService_MissileSilo silo;
    readonly OrbitFleet orbit;
    readonly PlanetFrame frame;
    readonly int slot;
    SpaceplaneModel plane;
    SpaceplaneCrash crash;
    readonly SpaceLounge lounge;
    readonly List<BoardPlane> seated = new();
    readonly System.Predicate<BoardPlane> hasLeft;
    readonly List<CitizenBehaviour> riders = new();
    List<SpaceTrip> passengers = new();
    Stage stage = Stage.Home;
    SpaceStation station;
    Berth berth;
    RocketCourse course;
    Vector2 place;
    float clock;
    float flight;
    float glide;
    int boost;
    bool closed;

    internal Spaceport(Building_PublicService_MissileSilo silo, SpaceLounge lounge, OrbitFleet orbit, PlanetFrame frame, int slot)
    {
        this.silo = silo;
        this.lounge = lounge;
        hasLeft = booking => !booking.IsWaiting || !lounge.Expects(booking);
        this.orbit = orbit;
        this.frame = frame;
        this.slot = slot;
        plane = NewPlane();
    }

    SpaceplaneModel NewPlane() => new(silo.Facade, silo.GetComponent<RowDepthStyle>(), slot);

    internal IReadOnlyList<SpaceTrip> Passengers => passengers;

    /// <summary>Nobody boards before the plane knows its station. Crew only board for their own. Visitors leave a seat to everyone
    /// who waits up there for a way home.</summary>
    internal bool HasSeatFor(BoardPlane booking)
    {
        if (closed || stage != Stage.Home || berth == null || seated.Count >= Seats)
            return false;
        if (booking.Job != null)
            return silo.StationOf(booking.Job) == station;
        return station.Welcomes && seated.Count + station.Cabin.Waiting(silo) < Seats;
    }

    internal bool LeavesBefore(Spaceport other) => clock > other.clock;

    internal void Board(BoardPlane booking) => seated.Add(booking);

    internal void Tick(float seconds)
    {
        seated.RemoveAll(hasLeft);
        switch (stage)
        {
            case Stage.Home:
                WaitOnPad(seconds);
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
            case Stage.Wrecked:
                AwaitReplacement(seconds);
                break;
        }
        if (InTheAir && orbit.Monster.Grabs(plane.Centre))
        {
            MonsterWatch.Explode(plane.Centre);
            Wreck();
        }
        if (stage != Stage.Wrecked)
            ShowRiders();
    }

    // At the station and on its pad, the plane is as safe as they are.
    internal bool InTheAir => stage is Stage.Climbing or Stage.Landing;

    internal bool TryHit(MeteorPath meteor)
    {
        if (closed || !InTheAir || !meteor.Meets(plane.Centre, PlaneRadius))
            return false;
        Wreck();
        return true;
    }

    void Wreck()
    {
        crash = orbit.Wreckage.BringDown(plane, passengers, glide);
        ReleaseBerth();
        clock = 0;
        stage = Stage.Wrecked;
    }

    void AwaitReplacement(float seconds)
    {
        if (!crash.Landed)
            return;
        clock += seconds;
        if (clock < ReplacementSeconds)
            return;
        crash = null;
        plane = NewPlane();
        clock = 0;
        stage = Stage.Home;
    }

    // It leaves on time, empty or full. Trouble starts the wait again, so people can come back.
    void WaitOnPad(float seconds)
    {
        if (!lounge.CanFly || berth is { Lost: true })
        {
            ReleaseBerth();
            clock = 0;
        }
        if (!lounge.CanFly || silo.IsUnderRepair)
            return;
        bool overdue = clock >= PadSeconds;
        if (berth == null)
        {
            berth = ReserveBerth();
            // A plane that waited for a wing takes its passengers aboard first.
            if (overdue)
                return;
        }
        clock = Mathf.Min(PadSeconds, clock + seconds);
        if (berth != null && clock >= PadSeconds)
            Depart();
    }

    Berth ReserveBerth()
    {
        station = orbit.Stations.NextFor(silo, frame.ToCoord(plane.PadCentre).Arc, station);
        return station?.Reserve();
    }

    void ShowRiders()
    {
        riders.Clear();
        foreach (var booking in seated)
            riders.Add(booking.Self);
        foreach (var passenger in passengers)
            if (passenger.Exists)
                riders.Add(passenger.Self);
        if (stage == Stage.Docked)
        {
            station.ShowVisitors(berth, riders);
            riders.Clear();
        }
        plane.Seat(riders);
    }

    void Depart()
    {
        foreach (var booking in seated)
        {
            booking.StopAction();
            passengers.Add(new SpaceTrip(booking.Self, silo, booking.Job));
        }
        seated.Clear();
        course = new DockCourse(frame, frame.ToCoord(station.BerthPoint(berth)), frame.ToCoord(plane.PadCentre).Arc);
        plane.LiftOff();
        glide = 0;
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
        CityAudio.Current?.At(CityCue.Dock, plane.Centre, .23f, 1.5f, CityLayer.Orbit);
        place = plane.Centre;
        for (int i = passengers.Count - 1; i >= 0; i--)
            if (station.TryKeep(passengers[i]))
                passengers.RemoveAt(i);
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
        place = Vector2.MoveTowards(place, station.BerthPoint(berth), DockingSpeed * seconds);
        plane.Fly(place, frame.UprightRotation(station.Arc), 1, 0, seconds);
        clock += seconds;
        if (clock < StaySeconds)
            return;
        station.ClearVisitors(berth);
        berth.Visitors = 0;
        boost = VisitBoost;
        station.Cabin.TakeHome(silo, passengers, Seats);
        stage = Stage.Landing;
    }

    // Counted when they leave the station, so a garden lost during the visit no longer helps.
    int VisitBoost => Boost + station.VisitBoost;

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
            passenger.End(boost);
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
        var next = course.At(pad, flight);
        if (seconds > 0)
            glide = ArcRange.SignedDelta(frame.ToCoord(plane.Centre).Arc, next.Arc, frame.Circumference) / seconds;
        plane.Fly(frame.ToWorld(next), Quaternion.LookRotation(Vector3.forward, above - below), flight, burn, seconds);
        if (burn > 0)
            AudioManager.Active?.Fly(plane.Centre, burn, rocket: true);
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
        seated.Clear();
        if (stage == Stage.Wrecked)
            return;
        Escape(stage switch
        {
            Stage.Docked => VisitBoost,
            Stage.Landing => boost,
            _ => 0
        });
        ReleaseBerth();
        if (stage != Stage.Home)
            plane.Remove();
        stage = Stage.Home;
    }

    internal string Describe() => stage switch
    {
        Stage.Climbing => $"Spaceplane flying up · {Aboard} on board",
        Stage.Docked => $"Spaceplane at the station · {Aboard} visiting",
        Stage.Landing => "Spaceplane flying home",
        Stage.Wrecked when !crash.Landed => "Spaceplane falling",
        Stage.Wrecked => $"New spaceplane in {Mathf.CeilToInt(ReplacementSeconds - clock)} s",
        _ => DescribeWait()
    };

    string DescribeWait()
    {
        if (!orbit.Stations.CanReceivePlanes)
            return "Spaceplane needs a habitation wing";
        if (!lounge.CanFly || silo.IsUnderRepair)
            return "Spaceplane grounded";
        return berth == null ? $"Spaceplane waits for a free wing · {seated.Count} / {Seats}"
            : $"Spaceplane leaves in {Mathf.CeilToInt(PadSeconds - clock)} s · {seated.Count} / {Seats}";
    }
}
