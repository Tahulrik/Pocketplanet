using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class TravelPlannerTests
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

        static TravelPlan Plan(TransitNetwork network, float from, float to, bool mayRide = true) =>
            new TravelPlanner(Land, network).Plan(from, to, WalkSpeed, mayRide);

        [Test]
        public void SameLandAndClose_Walks()
        {
            var plan = Plan(Network(2f, 18f), 4f, 6f);
            Assert.IsTrue(plan.Possible);
            Assert.IsFalse(plan.Rides);
            Assert.AreEqual(2f / WalkSpeed, plan.Seconds, 1e-3f);
        }

        [Test]
        public void OtherLandWithoutStops_IsImpossible()
        {
            var plan = Plan(Network(), 4f, 30f);
            Assert.IsFalse(plan.Possible);
            Assert.AreEqual(float.PositiveInfinity, plan.Seconds);
        }

        [Test]
        public void OtherLandWithAStopOnEachSide_Rides()
        {
            var network = Network(18f, 26f);
            var plan = Plan(network, 16f, 28f);
            Assert.IsTrue(plan.Possible && plan.Rides);
            Assert.AreEqual(18f, plan.Board.Arc);
            Assert.AreEqual(26f, plan.Exit.Arc);
            var expected = 4f / WalkSpeed + 3.2f + network.AverageWait(plan.Board, plan.Exit) + network.RideSeconds(plan.Board, plan.Exit);
            Assert.AreEqual(expected, plan.Seconds, 1e-3f);
        }

        [Test]
        public void SeveralStops_PicksTheQuickestPair()
        {
            var plan = Plan(Network(2f, 18f, 26f, 42f), 17f, 27f);
            Assert.AreEqual(18f, plan.Board.Arc);
            Assert.AreEqual(26f, plan.Exit.Arc);
        }

        [Test]
        public void OtherLandWithStopsOnOneSideOnly_IsImpossible() =>
            Assert.IsFalse(Plan(Network(2f, 18f), 4f, 30f).Possible);

        [Test]
        public void LongWalkOnOneLand_RidesWhenQuicker()
        {
            var plan = Plan(Network(1f, 19f), 0.5f, 19.5f);
            Assert.IsTrue(plan.Rides);
            Assert.Less(plan.Seconds, 19f / WalkSpeed);
        }

        [Test]
        public void MayNotRide_OnlyWalks()
        {
            Assert.IsFalse(Plan(Network(1f, 19f), 0.5f, 19.5f, false).Rides);
            Assert.IsFalse(Plan(Network(18f, 26f), 16f, 28f, false).Possible);
        }
    }
}
