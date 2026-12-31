using System.Linq;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class LandMapTests
    {
        const float Spacing = 0.5f;

        internal static LandMap Map(string rim) => new LandMap(new SurfaceProfile(
            rim.Select(c => new SurfaceSample(c == 'L' ? TerrainKind.Land : TerrainKind.Water, 0, false)).ToArray(), Spacing));

        [Test]
        public void DifferentContinents_AreNotTheSameLand()
        {
            var map = Map("LLLL~~~~LLLL~~~~");
            Assert.IsTrue(map.SameLand(0.25f, 1.75f));
            Assert.IsFalse(map.SameLand(0.25f, 4.25f));
            Assert.AreEqual(0f, map.Heading(0.25f, 4.25f));
            Assert.AreEqual(float.PositiveInfinity, map.Walk(0.25f, 4.25f));
        }

        [Test]
        public void LandAcrossArcZero_IsOneLand()
        {
            var map = Map("LL~~~~LL");
            Assert.IsTrue(map.SameLand(0.25f, 3.75f));
            Assert.AreEqual(1f, map.Heading(3.75f, 0.25f));
            Assert.AreEqual(-1f, map.Heading(0.25f, 3.75f));
            Assert.AreEqual(0.5f, map.Walk(3.75f, 0.25f), 1e-4f);
        }

        [Test]
        public void NaturalGround_IsNeverABridge()
        {
            var map = Map("LLLL~~~~LLLL~~~~");
            map.AddCrossing(new ArcRange(2f, 2f, 8f));
            Assert.AreEqual(1.25f, map.Ashore(1.25f), 1e-4f);
            Assert.AreEqual(1.75f, map.Ashore(2.25f), 1e-4f);
            Assert.AreEqual(4.25f, map.Ashore(3.75f), 1e-4f);
        }

        [TestCase("LLLLLLLL~~~~", 2f, 1f, 1f, 2f)]
        [TestCase("LLLLLLLL~~~~", 1f, 3f, 0f, 4f)]
        [TestCase("LL~~~~LL", 0.25f, 5f, 3f, 2f)]
        [TestCase("LLLL~~~~", 2.25f, 1f, 0.75f, 1.25f)]
        [TestCase("LLLLLLLL", 0.5f, 1f, 3.5f, 2f)]
        public void GroundWithinWalkingDistance_EndsAtTheShore(string rim, float arc, float distance, float start, float length)
        {
            var ground = Map(rim).Within(arc, distance);
            Assert.AreEqual(start, ground.Start, 1e-3f);
            Assert.AreEqual(length, ground.Length, 1e-3f);
        }

        [Test]
        public void LongContinent_WalksTheLongWay()
        {
            var map = Map("LLLLLLLLLLLLLL~~~~");
            Assert.AreEqual(1f, map.Heading(0.25f, 6.75f));
            Assert.AreEqual(-1f, map.Heading(6.75f, 0.25f));
            Assert.AreEqual(6.5f, map.Walk(0.25f, 6.75f), 1e-4f);
        }

        [Test]
        public void OneSampleOfWater_IsAPuddle()
        {
            var map = Map("LLLL~LLLL~~~~");
            Assert.IsTrue(map.SameLand(0.25f, 3.25f));
            Assert.IsFalse(map.IsSea(2.25f));
            Assert.AreEqual(1f, map.Heading(0.25f, 3.25f));
        }

        [Test]
        public void PuddleAcrossArcZero_IsAPuddle()
        {
            var map = Map("~LLL~~~~LLL");
            Assert.IsFalse(map.IsSea(0.25f));
            Assert.IsTrue(map.SameLand(1f, 5f));
        }

        [Test]
        public void TwoSamplesOfWater_AreSea()
        {
            var map = Map("LLLL~~LLLL~~~~");
            Assert.IsFalse(map.SameLand(0.25f, 3.25f));
            Assert.IsTrue(map.IsSea(2.25f));
        }

        [Test]
        public void InTheSea_HeadsForTheNearestShore()
        {
            var map = Map("LLLL~~~~LLLL~~~~");
            Assert.AreEqual(map.LandAt(1.75f), map.LandAt(2.25f));
            Assert.AreEqual(map.LandAt(4.25f), map.LandAt(3.75f));
            Assert.AreEqual(-1f, map.Heading(2.25f, 0.25f));
            Assert.AreEqual(1f, map.Heading(3.75f, 5.25f));
            Assert.AreEqual(1f, map.Heading(3.75f, 0.25f), "Ashore first, whatever the goal");
        }

        [Test]
        public void GoalInTheSea_StopsAtTheShore()
        {
            var map = Map("LLLL~~~~LLLL~~~~");
            Assert.AreEqual(1.75f, map.Shore(2.25f), 1e-4f);
            Assert.AreEqual(4.25f, map.Shore(3.75f), 1e-4f);
            Assert.AreEqual(1f, map.Shore(1f), "Already on land");
            Assert.AreEqual(1f, map.Heading(1f, 2.25f));
            Assert.AreEqual(0f, map.Heading(1.75f, 2.25f));
            Assert.AreEqual(0.75f, map.Walk(1f, 2.25f), 1e-4f);
        }

        [Test]
        public void AllLand_TakesTheShortWay()
        {
            var map = Map("LLLLLLLLLLLLLLLL");
            Assert.AreEqual(-1f, map.Heading(0.25f, 7.25f));
            Assert.AreEqual(1f, map.Walk(0.25f, 7.25f), 1e-4f);
        }

        [Test]
        public void AllWater_EverythingIsReachable()
        {
            var map = Map("~~~~~~~~");
            Assert.AreEqual(-1, map.LandAt(1f));
            Assert.IsTrue(map.SameLand(0.25f, 2.25f));
            Assert.AreEqual(1f, map.Heading(0.25f, 1.25f));
        }

        [Test]
        public void AlreadyThere_StandsStill() => Assert.AreEqual(0f, Map("LLLL~~~~").Heading(1f, 1f));

        [Test]
        public void GeneratedPlanet_HasThreeLands([Values(0, 1, 2, 3)] int seed)
        {
            var map = new LandMap(TestPlanets.Generate(seed).Surface.Profile);
            Assert.AreEqual(3, Enumerable.Range(0, 480).Select(i => map.LandAt(i * 0.1f)).Distinct().Count());
        }
    }
}
