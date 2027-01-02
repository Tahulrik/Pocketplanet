using System.Collections.Generic;
using UnityEngine;

namespace PocketPlanet.Planet
{
    /// <summary>
    /// Trains that run on a fixed timer between stops around the planet, and the people using them.
    /// Two stops share one tunnel; from three on the tunnels form a loop.
    /// </summary>
    public class TransitNetwork
    {
        const float Tolerance = 1e-4f;

        readonly TransitSettings settings;
        readonly TransitLine line;
        readonly List<TransitTrain> trains = new List<TransitTrain>();
        readonly List<TransitTrain> standing = new List<TransitTrain>();
        readonly List<TransitTrip> onStairs = new List<TransitTrip>();
        readonly Queue<TransitTrip> finished = new Queue<TransitTrip>();
        bool isAdvancing;

        public TransitNetwork(float circumference, TransitSettings settings)
        {
            this.settings = settings;
            Seats = settings.Windows;
            line = new TransitLine(circumference);
        }

        public IReadOnlyList<TransitStop> Stops => line.Stops;
        public IReadOnlyList<TransitTrain> Trains => trains;
        public bool IsLoop => line.IsLoop;
        /// <summary>How many people fit on every train.</summary>
        public int Seats { get; private set; }

        /// <summary>Changes the trains that run too. Seats that go are only closed until whoever sits there has left.</summary>
        public void FitSeats(int seats)
        {
            Seats = seats;
            foreach (var train in trains)
                train.Fit(seats);
        }

        /// <summary>Null when there is already a stop at that place.</summary>
        public TransitStop AddStop(float arc, float? street = null, int? places = null)
        {
            var stop = line.Add(arc, street, places ?? settings.WaitingPlaces);
            if (stop == null)
                return null;
            stop.StairSeconds = settings.StairSeconds;
            AdaptTrains();
            return stop;
        }

        public void RemoveStop(TransitStop stop)
        {
            if (!line.Remove(stop))
                return;
            ReleasePeopleAt(stop);
            AdaptTrains();
            RaiseFinished();
        }

        /// <summary>Null when that trip can't be made, or the waiting room is full.</summary>
        public TransitTrip Begin(object party, int size, TransitStop from, TransitStop to)
        {
            if (from == to || size < 1 || size > Seats || !line.Contains(from) || !line.Contains(to)
                || !from.Room.HasRoom(size))
                return null;
            var trip = new TransitTrip(this, party, size, from, to, from.StairSeconds);
            onStairs.Add(trip);
            return trip;
        }

        public int DirectionTo(TransitStop from, TransitStop to) => line.DirectionTo(from, to);

        public float RideSeconds(TransitStop from, TransitStop to) =>
            line.Ahead(from.Arc, to.Arc, DirectionTo(from, to)) / settings.Speed
            + line.StopsBetween(from, to) * settings.StopSeconds;

        public float AverageWait(TransitStop from, TransitStop to)
        {
            var distance = line.IsLoop ? line.Circumference : 2f * line.Ahead(from.Arc, to.Arc, DirectionTo(from, to));
            var round = distance / settings.Speed + line.Stops.Count * settings.StopSeconds;
            if (!line.IsLoop)
                return round / settings.Trains / 2f;
            return settings.Trains == 1 ? round : round / TrainsHeading(DirectionTo(from, to)) / 2f;
        }

        /// <summary>From the street at one stop to the street at the other, on an average day.</summary>
        public float TripSeconds(TransitStop from, TransitStop to) =>
            from.StairSeconds + to.StairSeconds + AverageWait(from, to) + QueueSeconds(from, to) + RideSeconds(from, to);

        // Every full load ahead in the line means waiting for one more departure.
        float QueueSeconds(TransitStop from, TransitStop to)
        {
            var ahead = 0;
            foreach (var trip in from.Waiting)
                if (DirectionTo(from, trip.To) == DirectionTo(from, to))
                    ahead += trip.Size;
            return ahead / Seats * 2f * AverageWait(from, to);
        }

        public void Advance(float seconds)
        {
            isAdvancing = true;
            try
            {
                BoardWaiting();
                while (seconds > 0f)
                {
                    var step = Mathf.Min(seconds, UntilNextEvent());
                    Elapse(step);
                    MoveAlongStairs();
                    MoveTrains();
                    BoardWaiting();
                    seconds -= step;
                }
            }
            finally
            {
                isAdvancing = false;
            }
            RaiseFinished();
        }

        internal void Finish(TransitTrip trip)
        {
            Remove(trip);
            finished.Enqueue(trip);
            if (!isAdvancing)
                RaiseFinished();
        }

        internal void Discard(TransitTrip trip) => Remove(trip);

        internal void LeaveTrain(TransitTrip trip)
        {
            trip.LeavesAtNextStop = true;
            if (trip.Train.At != null)
                LetPeopleOff(trip.Train);
        }

        void Remove(TransitTrip trip)
        {
            onStairs.Remove(trip);
            trip.From.Waiting.Remove(trip);
            trip.Train?.Release(trip);
            trip.End();
        }

        void RaiseFinished()
        {
            while (finished.Count > 0)
                finished.Dequeue().RaiseFinished();
        }

        float UntilNextEvent()
        {
            var soonest = float.PositiveInfinity;
            foreach (var trip in onStairs)
                soonest = Mathf.Min(soonest, trip.StairsLeft);
            foreach (var train in trains)
                soonest = Mathf.Min(soonest, train.UntilNextEvent(settings.Speed));
            return Mathf.Max(0f, soonest);
        }

        void Elapse(float seconds)
        {
            foreach (var trip in onStairs)
                trip.StairsLeft -= seconds;
            foreach (var train in trains)
                train.Elapse(seconds, settings.Speed, line.Circumference);
        }

        void MoveAlongStairs()
        {
            for (int i = 0; i < onStairs.Count;)
            {
                var trip = onStairs[i];
                if (trip.StairsLeft > Tolerance)
                {
                    i++;
                    continue;
                }
                onStairs.RemoveAt(i);
                if (trip.IsGoingUp)
                    Finish(trip);
                else
                    Queue(trip);
            }
        }

        static void Queue(TransitTrip trip)
        {
            trip.Stage = TripStage.Waiting;
            trip.From.Waiting.Add(trip);
        }

        void MoveTrains()
        {
            for (int i = trains.Count - 1; i >= 0; i--)
            {
                var train = trains[i];
                if (train.UntilNextEvent(settings.Speed) > Tolerance)
                    continue;
                if (train.At != null)
                    Depart(train);
                else
                    Arrive(train, i);
            }
        }

        void Depart(TransitTrain train)
        {
            standing.Remove(train);
            train.Depart(line);
        }

        void Arrive(TransitTrain train, int index)
        {
            train.Arrive(train.Next);
            LetPeopleOff(train);
            if (!line.IsOpen)
            {
                trains.RemoveAt(index);
                return;
            }
            train.StopsSinceTurn++;
            train.Direction = DirectionFrom(train, index);
            Stand(train);
        }

        void LetPeopleOff(TransitTrain train)
        {
            foreach (var trip in train.Seats)
            {
                if (trip == null || !(trip.LeavesAtNextStop || trip.To == train.At || !line.IsOpen))
                    continue;
                train.Release(trip);
                trip.Alight(train.At.StairSeconds);
                onStairs.Add(trip);
            }
        }

        void BoardWaiting()
        {
            foreach (var train in standing)
                Board(train);
        }

        void Board(TransitTrain train)
        {
            var queue = train.At.Waiting;
            for (int i = 0; i < queue.Count;)
            {
                var trip = queue[i];
                if (DirectionTo(train.At, trip.To) != train.Direction)
                {
                    i++;
                    continue;
                }
                if (!train.TryBoard(trip))
                    return;
                queue.RemoveAt(i);
            }
        }

        int DirectionFrom(TransitTrain train, int index)
        {
            if (!line.IsLoop)
                return DirectionTo(train.At, line.Other(train.At));
            if (settings.Trains > 1)
                return LoopDirection(index);
            if (train.StopsSinceTurn < line.Stops.Count)
                return train.Direction;
            train.StopsSinceTurn = 0;
            return -train.Direction;
        }

        static int LoopDirection(int index) => index % 2 == 0 ? 1 : -1;

        int TrainsHeading(int direction) => direction > 0 ? (settings.Trains + 1) / 2 : settings.Trains / 2;

        // Trains stand in the order they leave. One leaving the same way as another follows it a full timer later.
        void Stand(TransitTrain train)
        {
            var countdown = settings.StopSeconds;
            foreach (var other in standing)
                if (other.At == train.At && other.Direction == train.Direction)
                    countdown = Mathf.Max(countdown, other.Countdown + settings.StopSeconds);
            train.Hold(countdown);
            standing.Add(train);
        }

        void ReleasePeopleAt(TransitStop stop)
        {
            for (int i = onStairs.Count - 1; i >= 0; i--)
                if (!line.IsOpen || Uses(onStairs[i], stop))
                    Release(onStairs[i]);
            foreach (var other in line.Stops)
                ReleaseQueue(other, stop);
            ReleaseQueue(stop, stop);
            foreach (var train in trains)
                foreach (var trip in train.Seats)
                    if (trip?.To == stop)
                        trip.LeavesAtNextStop = true;
        }

        void ReleaseQueue(TransitStop at, TransitStop removed)
        {
            for (int i = at.Waiting.Count - 1; i >= 0; i--)
                if (!line.IsOpen || Uses(at.Waiting[i], removed))
                    Release(at.Waiting[i]);
        }

        // Their events wait until the network has settled, so nobody reacts to a half-changed one.
        void Release(TransitTrip trip)
        {
            Remove(trip);
            finished.Enqueue(trip);
        }

        static bool Uses(TransitTrip trip, TransitStop stop) => trip.From == stop || trip.To == stop;

        void AdaptTrains()
        {
            for (int i = trains.Count - 1; i >= 0; i--)
                Adapt(trains[i], i);
            if (line.IsOpen)
                while (trains.Count < settings.Trains)
                    AddTrain();
        }

        void Adapt(TransitTrain train, int index)
        {
            if (line.Stops.Count == 0)
            {
                ReleaseRiders(train);
                standing.Remove(train);
                trains.RemoveAt(index);
            }
            else if (train.At == null)
                train.Retarget(line);
            else if (!line.Contains(train.At))
                Depart(train);
            else if (line.IsOpen)
                Redirect(train, DirectionFrom(train, index));
            else
            {
                LetPeopleOff(train);
                standing.Remove(train);
                trains.RemoveAt(index);
            }
        }

        // Turning around starts the timer again, or it could leave right behind a train that just left.
        void Redirect(TransitTrain train, int direction)
        {
            LetPeopleOff(train);
            if (direction == train.Direction)
                return;
            train.Direction = direction;
            standing.Remove(train);
            Stand(train);
        }

        void ReleaseRiders(TransitTrain train)
        {
            foreach (var trip in train.Seats)
                if (trip != null)
                    Release(trip);
        }

        void AddTrain()
        {
            var index = trains.Count;
            var train = new TransitTrain(Seats, settings.WindowsPerCarriage, LoopDirection(index));
            train.Arrive(line.Stops[index * line.Stops.Count / settings.Trains % line.Stops.Count]);
            train.Direction = DirectionFrom(train, index);
            Stand(train);
            trains.Add(train);
        }
    }
}
