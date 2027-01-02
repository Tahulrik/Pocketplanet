using System;
using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>A train at a stop or on its way to the next one, with a list of windows.</summary>
    public class TransitTrain
    {
        readonly int windowsPerCarriage;
        TransitTrip[] seats;
        int open;
        TransitStop behind;

        internal TransitTrain(int seats, int windowsPerCarriage, int direction)
        {
            this.windowsPerCarriage = windowsPerCarriage;
            this.seats = new TransitTrip[seats];
            open = seats;
            Direction = direction;
        }

        public float Arc { get; private set; }
        public int Direction { get; internal set; }
        public TransitStop At { get; private set; }
        public float Countdown { get; private set; }
        public int Carriages => seats.Length / windowsPerCarriage;
        public IReadOnlyList<TransitTrip> Seats => seats;

        internal TransitStop Next { get; private set; }
        internal float Remaining { get; private set; }
        internal int StopsSinceTurn { get; set; }
        internal float UntilNextEvent(float speed) => At != null ? Countdown : Remaining / speed;

        /// <summary>Call it again until it fits: seats too many stay as long as somebody sits in one of them.</summary>
        internal void Fit(int count)
        {
            open = count;
            if (seats.Length != count && IsEmptyFrom(count))
                Array.Resize(ref seats, count);
        }

        bool IsEmptyFrom(int first)
        {
            for (int i = first; i < seats.Length; i++)
                if (seats[i] != null)
                    return false;
            return true;
        }

        internal void Arrive(TransitStop stop)
        {
            Arc = stop.Arc;
            At = stop;
            Next = null;
        }

        internal void Hold(float seconds) => Countdown = seconds;

        internal void Depart(TransitLine line)
        {
            behind = At;
            At = null;
            Next = null;
            Retarget(line);
        }

        /// <summary>Picks the nearest stop ahead. The stop already aimed for wins unless another comes first.</summary>
        internal void Retarget(TransitLine line)
        {
            if (!line.Contains(Next))
            {
                Next = null;
                Remaining = float.PositiveInfinity;
            }
            foreach (var stop in line.Stops)
            {
                if (stop == Next)
                    continue;
                var distance = line.Ahead(Arc, stop.Arc, Direction);
                if (stop == behind && distance <= 0f)
                    distance = line.Circumference;
                if (distance >= Remaining)
                    continue;
                Next = stop;
                Remaining = distance;
            }
        }

        internal void Elapse(float seconds, float speed, float circumference)
        {
            if (At != null)
            {
                Countdown -= seconds;
                return;
            }
            Remaining -= seconds * speed;
            Arc = ArcRange.Wrap(Next.Arc - Direction * Mathf.Max(0f, Remaining), circumference);
        }

        internal bool TryBoard(TransitTrip trip)
        {
            if (FreeSeats() < trip.Size)
                return false;
            var left = trip.Size;
            for (int i = 0; i < open && left > 0; i++)
            {
                if (seats[i] != null)
                    continue;
                seats[i] = trip;
                left--;
            }
            trip.Board(this);
            return true;
        }

        internal void Fit(TransitTrip trip) => Release(trip, trip.Size);

        internal void Release(TransitTrip trip, int keep = 0)
        {
            for (int i = 0; i < seats.Length; i++)
                if (seats[i] == trip && keep-- <= 0)
                    seats[i] = null;
        }

        int FreeSeats()
        {
            var free = 0;
            for (int i = 0; i < open; i++)
                if (seats[i] == null)
                    free++;
            return free;
        }
    }
}
