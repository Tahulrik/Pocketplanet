using System.Collections.Generic;
using Citizens;
using Citizens.Actions;
using Citizens.Jobs;
using PocketPlanet.Planet;
using UnityEngine;

/// <summary>The silo's waiting room, shared by its spaceplanes. A place is taken at the door, not when setting out.</summary>
internal sealed class SpaceLounge
{
    const int Loads = 2;

    readonly Building_PublicService_MissileSilo silo;
    readonly OrbitFleet orbit;
    readonly List<Spaceport> planes = new();
    readonly HashSet<BoardPlane> bookings = new();
    readonly List<BoardPlane> hall = new();
    readonly System.Predicate<BoardPlane> hasLeft;

    internal SpaceLounge(Building_PublicService_MissileSilo silo, OrbitFleet orbit)
    {
        this.silo = silo;
        this.orbit = orbit;
        hasLeft = booking => !Expects(booking);
    }

    internal WaitingRoom Room { get; } = new(Loads * Spaceport.Seats);

    internal bool CanFly => silo.IsOperational && !silo.IsOnFire && orbit.Stations.CanReceivePlanes;

    internal void Add(Spaceport plane) => planes.Add(plane);

    internal bool Expects(BoardPlane booking) => bookings.Contains(booking);

    internal bool Seats(BoardPlane booking) => hall.Contains(booking);

    // Also while the plane is away: whoever comes then waits for the next departure.
    internal bool Accepts(CitizenBehaviour person) =>
        IsOpen(person) && orbit.Stations.Welcomes && Reach.SameLand(person, silo);

    /// <summary>Crew may come from another continent, as to any other job.</summary>
    internal bool AcceptsCrew(Job job) => IsOpen(job.Person) && Reach.CanReach(job.Person, silo);

    bool IsOpen(CitizenBehaviour person) => CanFly && !silo.IsUnderRepair && Room.HasRoom(1) && MayFly(person);

    // A responder can use city transit to reach a shift, but cannot leave the planet.
    static bool MayFly(CitizenBehaviour person)
    {
        var emergency = PlanetDistricts.Current.Emergency;
        return !emergency.StopsTraffic && !emergency.NeededOnDuty(person);
    }

    /// <summary>Only for someone the lounge accepts.</summary>
    internal BoardPlane Book(Citizen_Civilian person, Job job = null)
    {
        var booking = new BoardPlane(person, silo, this, job);
        bookings.Add(booking);
        return booking;
    }

    internal void Enter(BoardPlane booking)
    {
        hall.Add(booking);
        Room.Enter(1);
    }

    // Everyone inside or on the way finds that they are no longer expected, and leaves.
    internal void Refresh()
    {
        bool welcome = orbit.Stations.Welcomes;
        bookings.RemoveWhere(booking => !booking.Holds || !MayFly(booking.Self) || booking.Job == null && !welcome);
        if (!CanFly)
            bookings.Clear();
        Room.Leave(hall.RemoveAll(hasLeft));
        for (int i = 0; i < hall.Count;)
        {
            if (NextPlane(hall[i]) is not { } plane)
            {
                i++;
                continue;
            }
            plane.Board(hall[i]);
            hall.RemoveAt(i);
            Room.Leave(1);
        }
    }

    Spaceport NextPlane(BoardPlane booking)
    {
        Spaceport next = null;
        foreach (var plane in planes)
            if (plane.HasSeatFor(booking) && (next == null || plane.LeavesBefore(next)))
                next = plane;
        return next;
    }

    internal void Close()
    {
        bookings.Clear();
        Room.Leave(hall.Count);
        hall.Clear();
    }
}
