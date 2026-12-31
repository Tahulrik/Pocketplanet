using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class PairTravelTests
    {
        const float WalkSpeed = 0.667f;

        // Three continents of 12 units with seas of 4: land 0-12, 16-28 and 32-44 of 48.
        static readonly LandMap Land = LandMapTests.Map(
            new string('L', 24) + new string('~', 8) + new string('L', 24) + new string('~', 8) + new string('L', 24) + new string('~', 8));

        static TransitSettings ShipSettings => new TransitSettings
        {
            Speed = 1.6f, StopSeconds = 8f, StairSeconds = 1f, Trains = 1, Carriages = 1, WindowsPerCarriage = 4
        };

        static TransitNetwork Ship(float from, float to, float length = 10f)
        {
            var network = new TransitNetwork(2f * length, ShipSettings);
            network.AddStop(0f, from);
            network.AddStop(length, to);
            return network;
        }

        static TransitNetwork Train(params float[] arcs)
        {
            var network = new TransitNetwork(48f, new TransitSettings());
            foreach (var arc in arcs)
                network.AddStop(arc);
            return network;
        }

        [Test]
        public void AShipThenATrain_ReachTheThirdContinent()
        {
            var ship = Ship(11f, 17f);
            var train = Train(27f, 33f);
            var planner = new TravelPlanner(Land, ship, train);
            var first = planner.Plan(5f, 40f, WalkSpeed, true);
            Assert.AreSame(ship, first.Network);
            Assert.AreEqual(11f, first.Board.Street);
            Assert.AreEqual(17f, first.Exit.Street);
            var second = planner.Plan(17f, 40f, WalkSpeed, true);
            Assert.AreSame(train, second.Network);
            Assert.Less(second.Seconds, first.Seconds);
        }

        [Test]
        public void ATrainAndAShip_TheQuickerOneWins()
        {
            var train = Train(11f, 17f);
            var plan = new TravelPlanner(Land, Ship(11f, 17f), train).Plan(10f, 18f, WalkSpeed, true);
            Assert.AreSame(train, plan.Network);
        }

        [Test]
        public void ALongQueue_MakesTheTripLonger()
        {
            var ship = Ship(11f, 17f);
            var from = ship.Stops[0].Street == 11f ? ship.Stops[0] : ship.Stops[1];
            var to = ship.Stops[0] == from ? ship.Stops[1] : ship.Stops[0];
            var alone = ship.TripSeconds(from, to);
            for (int i = 0; i < 12; i++)
                ship.Begin(i, 1, from, to);
            ship.Advance(1.5f);
            Assert.AreEqual(8, from.Waiting.Count);
            Assert.AreEqual(alone + 4f * ship.AverageWait(from, to), ship.TripSeconds(from, to), 1e-3f);
        }

        [Test]
        public void ContinentsJoinedInSteps_AreConnected()
        {
            var groups = new LandGroups(Land.LandAt);
            groups.Rebuild(new[] { Ship(11f, 17f), Train(27f, 33f) });
            Assert.IsTrue(groups.Connected(5f, 40f));
            groups.Rebuild(new[] { Ship(11f, 17f), Train(27f) });
            Assert.IsTrue(groups.Connected(5f, 20f));
            Assert.IsFalse(groups.Connected(5f, 40f));
        }

        [Test]
        public void WithTheGoalGoneAtSea_TheShipBringsEveryoneBack()
        {
            var ship = Ship(11f, 17f);
            var from = ship.Stops[0].Street == 11f ? ship.Stops[0] : ship.Stops[1];
            var to = ship.Stops[0] == from ? ship.Stops[1] : ship.Stops[0];
            var trip = ship.Begin("someone", 1, from, to);
            ship.Advance(10f);
            Assert.AreEqual(TripStage.Riding, trip.Stage);
            ship.RemoveStop(to);
            Assert.AreEqual(1, ship.Trains.Count);
            ship.Advance(30f);
            Assert.AreEqual(TripStage.Done, trip.Stage);
            Assert.AreEqual(11f, trip.Exit.Street);
            Assert.IsEmpty(ship.Trains);
        }
    }
}
