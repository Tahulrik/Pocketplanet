using System.Linq;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class WaitingRoomTests
    {
        const float WalkSpeed = 0.667f;

        // Two continents of 20 units with seas of 4: land 0-20 and 24-44 of 48.
        static readonly LandMap Land = LandMapTests.Map(
            new string('L', 40) + new string('~', 8) + new string('L', 40) + new string('~', 8));

        static TransitNetwork Network(params float[] arcs)
        {
            var network = new TransitNetwork(48f, new TransitSettings());
            foreach (var arc in arcs)
                network.AddStop(arc);
            return network;
        }

        static TransitStop At(TransitNetwork network, float arc) => network.Stops.Single(stop => stop.Arc == arc);

        static void Fill(TransitNetwork network, TransitStop from, TransitStop to)
        {
            for (int i = from.Room.Taken; i < from.Room.Places; i++)
                Assert.IsNotNull(network.Begin(i, 1, from, to));
        }

        [Test]
        public void ASubwayStop_HoldsTwoFullTrains()
        {
            var stop = Network(18f, 26f).Stops[0];
            Assert.AreEqual(12, stop.Room.Places);
        }

        [Test]
        public void AFullStop_RefusesUntilATrainHasLoaded()
        {
            var network = Network(18f, 26f);
            TransitStop from = At(network, 18f), to = At(network, 26f);
            Fill(network, from, to);
            Assert.IsNull(network.Begin("late", 1, from, to));
            network.Advance(20f);
            Assert.IsNotNull(network.Begin("later", 1, from, to));
        }

        [Test]
        public void PeopleArriving_TakeNoPlace()
        {
            var network = Network(18f, 26f);
            TransitStop from = At(network, 18f), to = At(network, 26f);
            var trip = network.Begin("someone", 2, from, to);
            Assert.AreEqual(2, from.Room.Taken);
            for (int i = 0; i < 2000 && trip.Stage != TripStage.Done; i++)
            {
                network.Advance(0.05f);
                Assert.AreEqual(0, to.Room.Taken);
            }
            Assert.AreEqual(TripStage.Done, trip.Stage);
            Assert.AreEqual(0, from.Room.Taken);
        }

        [Test]
        public void LeavingShrinkingAndCancelling_FreePlaces()
        {
            var network = Network(18f, 26f);
            TransitStop from = At(network, 18f), to = At(network, 26f);
            var pair = network.Begin("pair", 2, from, to);
            var other = network.Begin("other", 1, from, to);
            pair.Resize(1);
            Assert.AreEqual(2, from.Room.Taken);
            pair.LeaveEarly();
            other.Cancel();
            Assert.AreEqual(0, from.Room.Taken);
        }

        [Test]
        public void ARemovedStop_LeavesNobodyInTheOther()
        {
            var network = Network(18f, 26f);
            TransitStop from = At(network, 18f), to = At(network, 26f);
            network.Begin("someone", 1, from, to);
            network.RemoveStop(to);
            Assert.AreEqual(0, from.Room.Taken);
        }

        [Test]
        public void APairInLine_IsNotOvertakenBySomeoneAlone()
        {
            var room = new WaitingRoom(3);
            room.Enter(2);
            Assert.IsFalse(room.Admits("pair", 2, 0f));
            room.LineUp("pair", 0f);
            Assert.IsFalse(room.Admits("alone", 1, 0.5f));
            room.LineUp("pair", 0.5f);
            room.Leave(1);
            Assert.IsTrue(room.Admits("pair", 2, 1f));
        }

        [Test]
        public void SomeoneWhoLeavesTheLine_HoldsNobodyUp()
        {
            var room = new WaitingRoom(1);
            room.LineUp("gone", 0f);
            Assert.IsTrue(room.Admits("alone", 1, 1.5f));
            room.LineUp("gone", 2f);
            room.StepOut("gone");
            Assert.IsTrue(room.Admits("alone", 1, 2f));
        }

        [Test]
        public void AnAvoidedStop_IsReplacedByAnother()
        {
            var network = Network(2f, 18f, 26f);
            var plan = new TravelPlanner(Land, network).Plan(17f, 27f, WalkSpeed, true, new[] { At(network, 18f) });
            Assert.IsTrue(plan.Possible);
            Assert.AreEqual(2f, plan.Board.Arc);
        }

        [Test]
        public void WithTheOnlyHarborFull_NobodyRidesInCirclesToIt()
        {
            var ship = new TransitNetwork(48f, new TransitSettings());
            var harbor = ship.AddStop(0f, 19f);
            ship.AddStop(24f, 25f);
            var subway = Network(12f, 18.5f);
            var planner = new TravelPlanner(Land, ship, subway);
            Assert.IsTrue(planner.Plan(19f, 30f, WalkSpeed, true).Possible);
            Assert.IsFalse(planner.Plan(19f, 30f, WalkSpeed, true, new[] { harbor }).Possible);
        }
    }
}
