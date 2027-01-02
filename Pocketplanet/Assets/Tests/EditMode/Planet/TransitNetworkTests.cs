using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class TransitNetworkTests
    {
        const float Circumference = 48f;
        const float Tick = 0.05f;

        static TransitNetwork Network(params float[] arcs) => Network(new TransitSettings(), arcs);

        static TransitNetwork Network(TransitSettings settings, params float[] arcs)
        {
            var network = new TransitNetwork(Circumference, settings);
            foreach (var arc in arcs)
                network.AddStop(arc);
            return network;
        }

        static TransitStop At(TransitNetwork network, float arc) => network.Stops.Single(s => s.Arc == arc);

        static TransitTrip Go(TransitNetwork network, float from, float to, int size = 1) =>
            network.Begin("someone", size, At(network, from), At(network, to));

        static void Run(TransitNetwork network, float seconds)
        {
            for (float t = 0f; t < seconds; t += Tick)
                network.Advance(Tick);
        }

        static bool RunUntil(TransitNetwork network, System.Func<bool> done, float limit = 120f)
        {
            for (float t = 0f; t < limit && !done(); t += Tick)
                network.Advance(Tick);
            return done();
        }

        static int Taken(TransitTrain train) => train.Seats.Count(s => s != null);

        static TransitTrain Carrying(TransitNetwork network, TransitTrip trip) =>
            network.Trains.Single(t => t.Seats.Contains(trip));

        [Test]
        public void OneStop_HasNoTrains()
        {
            var network = Network(5f);
            Run(network, 10f);
            Assert.IsEmpty(network.Trains);
        }

        [Test]
        public void TwoStops_ShuttleTheShortWay()
        {
            var network = Network(46f, 2f);
            Assert.AreEqual(2, network.Trains.Count);
            Assert.IsFalse(network.IsLoop);
            for (float t = 0f; t < 60f; t += Tick)
            {
                network.Advance(Tick);
                foreach (var train in network.Trains)
                    Assert.LessOrEqual(ArcRange.Distance(train.Arc, 0f, Circumference), 2.001f);
            }
        }

        [Test]
        public void ThreeStops_CircleInBothDirections()
        {
            var network = Network(4f, 20f, 36f);
            Assert.IsTrue(network.IsLoop);
            var visited = new[] { new HashSet<TransitStop>(), new HashSet<TransitStop>() };
            RunUntil(network, () =>
            {
                for (int i = 0; i < 2; i++)
                    if (network.Trains[i].At != null)
                        visited[i].Add(network.Trains[i].At);
                return false;
            }, 60f);
            CollectionAssert.AreEquivalent(new[] { 1, -1 }, network.Trains.Select(t => t.Direction));
            Assert.IsTrue(visited.All(v => v.Count == 3));
        }

        [Test]
        public void EmptyTrain_LeavesAfterSixSeconds()
        {
            var network = Network(0f, 12f);
            Run(network, 5.8f);
            Assert.IsTrue(network.Trains.All(t => t.At != null));
            Run(network, 0.4f);
            Assert.IsTrue(network.Trains.All(t => t.At == null));
        }

        [Test]
        public void FullTrain_StillWaitsForTheTimer()
        {
            var network = Network(0f, 12f);
            for (int i = 0; i < 6; i++)
                Go(network, 0f, 12f);
            var train = network.Trains.Single(t => t.At == At(network, 0f));
            Run(network, 2f);
            Assert.AreEqual(6, Taken(train));
            Run(network, 3.8f);
            Assert.IsNotNull(train.At);
            Run(network, 0.4f);
            Assert.IsNull(train.At);
        }

        [Test]
        public void SeventhPassenger_TakesTheNextTrain()
        {
            var network = Network(0f, 12f);
            var trips = Enumerable.Range(0, 7).Select(_ => Go(network, 0f, 12f)).ToList();
            Run(network, 6.5f);
            Assert.IsTrue(trips.Take(6).All(t => t.Stage == TripStage.Riding));
            Assert.AreEqual(TripStage.Waiting, trips[6].Stage);
            Assert.IsTrue(RunUntil(network, () => trips[6].Stage == TripStage.Done));
        }

        [Test]
        public void PairWithOneWindowFree_BothWait_AndNobodyOvertakes()
        {
            var network = Network(0f, 12f);
            for (int i = 0; i < 5; i++)
                Go(network, 0f, 12f);
            var pair = Go(network, 0f, 12f, 2);
            var behind = Go(network, 0f, 12f);
            Run(network, 6.5f);
            Assert.AreEqual(TripStage.Waiting, pair.Stage);
            Assert.AreEqual(TripStage.Waiting, behind.Stage);
            Assert.IsTrue(RunUntil(network, () => pair.Stage == TripStage.Riding));
            Assert.AreEqual(2, Carrying(network, pair).Seats.Count(s => s == pair));
        }

        [Test]
        public void PassengerTheOtherWay_IsNotHeldUpByAFullTrain()
        {
            var network = Network(4f, 20f, 36f);
            var crowd = Enumerable.Range(0, 7).Select(_ => Go(network, 4f, 20f)).ToList();
            var other = Go(network, 4f, 36f);
            Assert.IsTrue(RunUntil(network, () => other.Stage == TripStage.Riding));
            Assert.AreEqual(TripStage.Waiting, crowd[6].Stage);
        }

        [Test]
        public void RiderKeepsTheirWindowUntilTheirStop()
        {
            var network = Network(0f, 10f, 20f, 30f);
            var trips = new[] { Go(network, 0f, 20f), Go(network, 0f, 10f), Go(network, 0f, 20f) };
            Assert.IsTrue(RunUntil(network, () => trips.All(t => t.Stage == TripStage.Riding)));
            var train = Carrying(network, trips[2]);
            var window = train.Seats.ToList().IndexOf(trips[2]);
            while (trips[2].Stage == TripStage.Riding)
            {
                Assert.AreEqual(window, train.Seats.ToList().IndexOf(trips[2]));
                Assert.AreEqual(train.Arc, trips[2].Arc);
                network.Advance(Tick);
            }
            Assert.AreEqual(20f, trips[2].Arc);
        }

        [Test]
        public void Trip_FinishesOnceAtItsDestination()
        {
            var network = Network(0f, 12f);
            var trip = Go(network, 0f, 12f);
            var finished = 0;
            trip.Finished += _ => finished++;
            Run(network, 60f);
            Assert.AreEqual(1, finished);
            Assert.AreEqual(12f, trip.Arc);
        }

        [Test]
        public void LeaveEarly_WhileRiding_FinishesAtTheNextStop()
        {
            var network = Network(0f, 10f, 20f, 30f);
            var trip = Go(network, 0f, 20f);
            RunUntil(network, () => trip.Stage == TripStage.Riding && Carrying(network, trip).At == null);
            trip.LeaveEarly();
            Assert.AreEqual(TripStage.Riding, trip.Stage);
            Assert.IsTrue(RunUntil(network, () => trip.Stage == TripStage.Done));
            Assert.AreEqual(10f, trip.Arc);
        }

        [Test]
        public void LeaveEarly_WhileWaiting_FinishesAtOnce()
        {
            var network = Network(0f, 12f);
            var trip = Go(network, 0f, 12f);
            trip.LeaveEarly();
            Assert.AreEqual(TripStage.Done, trip.Stage);
            Assert.AreEqual(0f, trip.Arc);
        }

        [Test]
        public void NewStopBetweenTwo_IsServedByATrainOnItsWay()
        {
            var network = Network(0f, 20f);
            var train = network.Trains.Single(t => t.At == At(network, 0f));
            Run(network, 6.5f);
            var added = network.AddStop(10f);
            RunUntil(network, () => train.At != null);
            Assert.AreSame(added, train.At);
        }

        [Test]
        public void RemovedDestination_FinishesAtTheNextStop()
        {
            var network = Network(0f, 10f, 20f, 30f);
            var trip = Go(network, 0f, 20f);
            RunUntil(network, () => trip.Stage == TripStage.Riding && Carrying(network, trip).At == null);
            network.RemoveStop(At(network, 20f));
            Assert.IsTrue(RunUntil(network, () => trip.Stage == TripStage.Done));
            Assert.AreEqual(10f, trip.Arc);
        }

        [Test]
        public void WaitingTrip_DestinationRemoved_Finishes()
        {
            var network = Network(4f, 20f, 36f);
            network.Advance(6.1f);
            var trip = Go(network, 4f, 20f);
            Run(network, 1.7f);
            Assert.AreEqual(TripStage.Waiting, trip.Stage);
            network.RemoveStop(At(network, 20f));
            Assert.AreEqual(TripStage.Done, trip.Stage);
            Assert.IsEmpty(At(network, 4f).Queue);
        }

        [Test]
        public void DropToOneStop_ReleasesThePlatformAndTheStairs()
        {
            var network = Network(0f, 12f);
            network.Advance(6.1f);
            var waiting = Go(network, 0f, 12f);
            Run(network, 1.7f);
            var onStairs = Go(network, 0f, 12f);
            network.RemoveStop(At(network, 12f));
            Assert.AreEqual(TripStage.Done, waiting.Stage);
            Assert.AreEqual(TripStage.Done, onStairs.Stage);
            Run(network, 20f);
            Assert.IsEmpty(network.Trains);
        }

        [Test]
        public void StopRemovedUnderAStandingTrain_ItsPassengersStillArrive()
        {
            var network = Network(0f, 10f, 20f, 30f);
            var trip = Go(network, 0f, 20f);
            RunUntil(network, () => trip.Stage == TripStage.Riding);
            network.RemoveStop(At(network, 0f));
            Assert.IsTrue(RunUntil(network, () => trip.Stage == TripStage.Done));
            Assert.AreEqual(20f, trip.Arc);
        }

        [Test]
        public void CancelledTrip_FreesItsWindowAndTheQueue()
        {
            var network = Network(0f, 12f);
            var pair = Go(network, 0f, 12f, 2);
            RunUntil(network, () => pair.Stage == TripStage.Riding);
            var train = Carrying(network, pair);
            pair.Resize(1);
            Assert.AreEqual(1, Taken(train));
            pair.Cancel();
            Assert.AreEqual(0, Taken(train));
            var waiting = Go(network, 12f, 0f);
            waiting.Cancel();
            Run(network, 10f);
            Assert.AreEqual(TripStage.Done, waiting.Stage);
            Assert.IsEmpty(At(network, 12f).Queue);
        }

        [Test]
        public void TwoToThreeStops_BothDirectionsAreServed([Values(0f, 3f, 6.5f, 8f, 11f)] float when)
        {
            var network = Network(4f, 20f);
            Run(network, when);
            network.AddStop(36f);
            AssertAllArrive(network, 4f, 20f, 36f);
        }

        [Test]
        public void ThreeToTwoStops_WaitingPeopleStillGetATrain([Values(0f, 3f, 6.5f, 8f, 11f, 17f)] float when)
        {
            var network = Network(4f, 20f, 36f);
            Run(network, when);
            network.RemoveStop(At(network, 36f));
            AssertAllArrive(network, 4f, 20f);
        }

        [Test]
        public void AfterRebuilding_TrainsNeverRunOnTopOfEachOther()
        {
            for (int seed = 0; seed < 150; seed++)
            {
                var random = new System.Random(seed);
                var network = Network(0f, 9f);
                for (int i = 0; i < 3; i++)
                {
                    Run(network, random.Next(20));
                    network.AddStop(12f + 11f * i + random.Next(10));
                }
                while (network.Stops.Count > 2)
                {
                    Run(network, random.Next(20));
                    network.RemoveStop(network.Stops[2]);
                }
                AssertTrainsStayApart(network);
            }
        }

        [Test]
        public void OneTrainInALoop_ServesBothDirections() =>
            AssertAllArrive(Network(new TransitSettings { Trains = 1 }, 4f, 20f, 36f), 4f, 20f, 36f);

        [Test]
        public void LastStopRemoved_FinishesEveryTripWhereTheTrainIs()
        {
            var network = Network(0f, 12f);
            var trip = Go(network, 0f, 12f);
            Run(network, 7f);
            Assert.AreEqual(TripStage.Riding, trip.Stage);
            network.RemoveStop(At(network, 0f));
            network.RemoveStop(At(network, 12f));
            Assert.AreEqual(TripStage.Done, trip.Stage);
            Assert.That(trip.Arc, Is.InRange(1f, 11f));
            Assert.IsEmpty(network.Trains);
        }

        [Test]
        public void OneLongAdvance_EqualsManyShortOnes()
        {
            var results = new[] { 100f, 0.02f }.Select(step =>
            {
                var network = Network(1f, 14f, 33f);
                var trips = new[] { Go(network, 1f, 14f), Go(network, 14f, 33f), Go(network, 33f, 14f), Go(network, 1f, 33f, 2) };
                for (int i = 0; i < 100f / step - 0.5f; i++)
                    network.Advance(step);
                return (trips: trips.Select(t => (t.Stage, t.Arc)).ToArray(), trains: network.Trains.Select(t => t.At?.Arc).ToArray(),
                    clocks: network.Trains.Select(t => t.At != null ? t.Countdown : t.Arc).ToArray());
            }).ToArray();
            CollectionAssert.AreEqual(results[0].trips, results[1].trips);
            CollectionAssert.AreEqual(results[0].trains, results[1].trains);
            for (int i = 0; i < 2; i++)
                Assert.AreEqual(results[0].clocks[i], results[1].clocks[i], 0.1f);
        }

        [Test]
        public void FiveWindowsPerCarriage_SeatsTen()
        {
            var network = Network(new TransitSettings { WindowsPerCarriage = 5 }, 0f, 12f);
            for (int i = 0; i < 12; i++)
                Go(network, 0f, 12f);
            Run(network, 2f);
            Assert.AreEqual(10, network.Trains.Max(Taken));
        }

        [Test]
        public void AddedCarriage_KeepsRidersInTheirWindows()
        {
            var network = Network(0f, 12f);
            for (int i = 0; i < 7; i++)
                Go(network, 0f, 12f);
            Run(network, 2f);
            var train = network.Trains.Single(t => Taken(t) == 6);
            var before = train.Seats.ToArray();
            network.FitSeats(9);
            Assert.AreEqual(3, train.Carriages);
            CollectionAssert.AreEqual(before, train.Seats.Take(6));
            Run(network, 0.1f);
            Assert.AreEqual(7, Taken(train));
        }

        [Test]
        public void ARemovedCarriage_StaysUntilItIsEmpty_AndTakesNobodyNew()
        {
            var network = Network(0f, 12f);
            network.FitSeats(9);
            for (int i = 0; i < 8; i++)
                Go(network, 0f, 12f);
            Run(network, 2f);
            var train = network.Trains.Single(t => Taken(t) == 8);
            network.FitSeats(6);
            Assert.AreEqual(8, Taken(train));
            Assert.AreEqual(3, train.Carriages);
            Go(network, 0f, 12f);
            Run(network, 1.8f);
            Assert.LessOrEqual(Taken(train), 8);
            Assert.IsTrue(RunUntil(network, () => Taken(train) == 0));
            network.FitSeats(6);
            Assert.AreEqual(2, train.Carriages);
        }

        [Test]
        public void EveryStop_HasStairsOfItsOwn()
        {
            var network = Network(0f, 12f);
            float before = network.TripSeconds(At(network, 0f), At(network, 12f));
            At(network, 12f).StairSeconds -= 1f;
            Assert.AreEqual(before - 1f, network.TripSeconds(At(network, 0f), At(network, 12f)), .001f);
        }

        [Test]
        public void ImpossibleTrip_IsRefused()
        {
            var network = Network(0f, 12f);
            Assert.IsNull(Go(network, 0f, 0f));
            Assert.IsNull(Go(network, 0f, 12f, 7));
            Assert.IsNull(network.Begin("someone", 1, At(network, 0f), new TransitNetwork(Circumference, new TransitSettings()).AddStop(3f)));
        }

        [Test]
        public void HandlerThatStartsAndEndsTrips_DoesNoHarm()
        {
            var network = Network(0f, 12f);
            var first = Go(network, 0f, 12f);
            TransitTrip next = null;
            first.Finished += _ =>
            {
                next = Go(network, 12f, 0f);
                network.RemoveStop(At(network, 0f));
            };
            Run(network, 60f);
            Assert.AreEqual(TripStage.Done, next.Stage);
        }

        [Test]
        public void Estimates_MatchTheTimetable()
        {
            var network = Network(0f, 12f, 24f, 36f);
            Assert.AreEqual(2f, network.RideSeconds(At(network, 0f), At(network, 12f)), 1e-3f);
            Assert.AreEqual(10f, network.RideSeconds(At(network, 0f), At(network, 24f)), 1e-3f);
            Assert.AreEqual(16f, network.AverageWait(At(network, 0f), At(network, 12f)), 1e-3f, "Half of one lap: 8 s of travel and four stops");
        }

        [Test]
        public void TwoTrainsLeavingTheSameWay_TheFirstToLeaveFillsFirst()
        {
            var network = Network(4f, 20f, 36f);
            Run(network, 18f);
            network.RemoveStop(At(network, 20f));
            Run(network, 2f);
            var trips = Enumerable.Range(0, 7).Select(_ => Go(network, 4f, 36f)).ToList();
            RunUntil(network, () => trips.Any(t => t.Stage == TripStage.Done));
            Assert.IsTrue(trips.Take(6).All(t => t.Stage == TripStage.Done || t.IsGoingUp));
        }

        [Test]
        public void StopsOnTopOfEachOther_AreRefused()
        {
            var network = Network(10f, 30f);
            Assert.IsNull(network.AddStop(10f));
            Assert.IsNull(network.AddStop(58.0001f));
            Assert.AreEqual(2, network.Stops.Count);
        }

        [Test]
        public void OnlyOneOfTwoThatCancelEachOther_IsAnnounced()
        {
            var network = Network(0f, 12f);
            var trips = new[] { Go(network, 0f, 12f), Go(network, 0f, 12f) };
            var announced = 0;
            trips[0].Finished += _ => { announced++; trips[1].Cancel(); };
            trips[1].Finished += _ => { announced++; trips[0].Cancel(); };
            network.RemoveStop(At(network, 12f));
            Assert.AreEqual(1, announced);
        }

        [Test]
        public void LeaveEarly_WhileTheTrainStands_StepsOffHere()
        {
            var network = Network(0f, 12f);
            var trip = Go(network, 0f, 12f);
            RunUntil(network, () => trip.Stage == TripStage.Riding);
            trip.LeaveEarly();
            Assert.AreEqual(TripStage.Stairs, trip.Stage);
            Assert.IsTrue(RunUntil(network, () => trip.Stage == TripStage.Done));
            Assert.AreEqual(0f, trip.Arc);
        }

        [Test]
        public void Exit_IsWhereTheyWillReallyComeUp()
        {
            var network = Network(0f, 10f, 20f, 30f);
            var trip = Go(network, 0f, 20f);
            Assert.AreEqual(20f, trip.Exit.Arc);
            RunUntil(network, () => trip.Stage == TripStage.Riding && Carrying(network, trip).At == null);
            Assert.AreEqual(20f, trip.Exit.Arc);
            trip.LeaveEarly();
            Assert.AreEqual(10f, trip.Exit.Arc);
            RunUntil(network, () => trip.IsGoingUp);
            Assert.AreEqual(10f, trip.Exit.Arc);
        }

        [Test]
        public void RandomBuildingAndCancelling_LosesNobody([Range(0, 19)] int seed)
        {
            var random = new System.Random(seed);
            var network = Network(new TransitSettings { Trains = 1 + seed % 4 });
            var trips = new List<TransitTrip>();
            var finished = new List<TransitTrip>();
            var cancelled = new List<TransitTrip>();
            for (int i = 0; i < 400; i++)
            {
                Disturb(network, random, trips, finished, cancelled);
                network.Advance((float)random.NextDouble() * (i % 50 == 0 ? 40f : 1f));
                AssertConsistent(network, trips);
            }
            RunUntil(network, () => trips.All(t => t.Stage == TripStage.Done), 600f);
            CollectionAssert.AllItemsAreUnique(finished);
            CollectionAssert.AreEquivalent(trips.Except(cancelled), finished);
        }

        static void Disturb(TransitNetwork network, System.Random random, List<TransitTrip> trips,
            List<TransitTrip> finished, List<TransitTrip> cancelled)
        {
            var stops = network.Stops;
            var roll = random.Next(100);
            if (roll < 6 && stops.Count < 7)
                network.AddStop((float)random.NextDouble() * Circumference);
            else if (roll < 11 && stops.Count > 0)
                network.RemoveStop(stops[random.Next(stops.Count)]);
            else if (roll < 60 && stops.Count > 1)
            {
                var trip = network.Begin("someone", random.Next(1, 3), stops[random.Next(stops.Count)], stops[random.Next(stops.Count)]);
                if (trip == null)
                    return;
                trip.Finished += finished.Add;
                trips.Add(trip);
            }
            else if (roll < 70 && trips.Count > 0)
            {
                var trip = trips[random.Next(trips.Count)];
                if (roll < 64)
                    trip.LeaveEarly();
                else if (roll < 67)
                    trip.Resize(1);
                else if (trip.Stage != TripStage.Done)
                {
                    trip.Cancel();
                    cancelled.Add(trip);
                }
            }
        }

        static void AssertConsistent(TransitNetwork network, List<TransitTrip> trips)
        {
            foreach (var trip in trips.Where(t => t.Stage != TripStage.Done))
            {
                Assert.AreEqual(trip.Stage == TripStage.Riding ? trip.Size : 0, network.Trains.Sum(t => t.Seats.Count(s => s == trip)));
                Assert.AreEqual(trip.Stage == TripStage.Waiting ? 1 : 0, network.Stops.Sum(s => s.Queue.Count(q => q == trip)));
            }
            Assert.IsTrue(network.Trains.All(t => t.Seats.All(s => s == null || s.Stage == TripStage.Riding)));
            Assert.IsTrue(network.Stops.Count < 2 || network.Trains.Count >= 1);
        }

        static void AssertAllArrive(TransitNetwork network, params float[] arcs)
        {
            var trips = (from a in arcs from b in arcs where a != b select Go(network, a, b)).ToList();
            Assert.IsTrue(RunUntil(network, () => trips.All(t => t.Stage == TripStage.Done), 200f));
            CollectionAssert.AreEqual(trips.Select(t => t.To.Arc), trips.Select(t => t.Arc));
        }

        static void AssertTrainsStayApart(TransitNetwork network)
        {
            for (float t = 0f; t < 60f; t += Tick)
            {
                network.Advance(Tick);
                var (a, b) = (network.Trains[0], network.Trains[1]);
                if (a.At == null && b.At == null && a.Direction == b.Direction)
                    Assert.Greater(ArcRange.Distance(a.Arc, b.Arc, Circumference), 2f);
            }
        }
    }
}
