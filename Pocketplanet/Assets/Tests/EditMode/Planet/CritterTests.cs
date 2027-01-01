using System.Linq;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class CritterTests
    {
        const float Step = 0.1f;
        const float Happy = 1f;

        PlanetModel planet;
        CritterGround ground;
        CritterFlock flock;

        [SetUp]
        public void SetUp()
        {
            planet = TestPlanets.Generate();
            ground = new CritterGround(planet.Surface, planet.Biomes);
            flock = new CritterFlock(ground, 1);
        }

        [Test]
        public void TheyComeWithAHappyCityAndGetMore()
        {
            Assert.AreEqual(0, CritterFlock.SizeAt(-1f));
            Assert.AreEqual(0, CritterFlock.SizeAt(CritterFlock.FirstMood - 0.01f));
            Assert.Greater(CritterFlock.SizeAt(CritterFlock.FirstMood), 0);
            Assert.Greater(CritterFlock.SizeAt(0.6f), CritterFlock.SizeAt(0.3f));
            Assert.AreEqual(CritterFlock.Most, CritterFlock.SizeAt(1f));
        }

        [Test]
        public void TheyArriveOneByOneAndAllLeaveWhenItGetsWorse()
        {
            Live(1f, Happy);
            Assert.That(flock.Critters.Count, Is.InRange(1, 2));
            Live(90f, Happy);
            Assert.GreaterOrEqual(flock.Critters.Count(c => !c.IsLeaving), CritterFlock.Most - 3);
            Live(60f, 0f);
            Assert.IsEmpty(flock.Critters);
        }

        [Test]
        public void TheyOnlyStandWhereTheyBelong()
        {
            for (int i = 0; i < 6000; i++)
            {
                flock.Tick(Step, Happy);
                foreach (var critter in flock.Critters)
                    if (!critter.IsFlying && !critter.IsLeaving)
                        Assert.IsTrue(ground.Suits(critter.Kind, critter.Row, critter.Arc), $"{critter.Kind.Name} at {critter.Arc}");
            }
        }

        [Test]
        public void TheyNeverBlockBuildingAndMakeWayForIt()
        {
            Live(60f, Happy);
            var walker = flock.Critters.First(c => !c.Kind.Flies && !c.IsLeaving && c.Row.HasValue);
            var row = planet.Surface.Row(walker.Row.Value);
            var plot = ArcRange.Centered(walker.Arc, 1f, ground.Circumference);
            Assume.That(row.TryAdd(new Plot(), plot));
            Live(5f, Happy);
            Assert.IsFalse(flock.Critters.Contains(walker));
        }

        [Test]
        public void InATownWithoutGapsTheyUseThePavementButStayOffTheWater()
        {
            foreach (var row in SurfaceRows.FrontToBack)
                planet.Surface.Row(row).TryAdd(new Plot(), new ArcRange(0f, ground.Circumference, ground.Circumference));
            Live(60f, Happy);
            Assert.Greater(flock.Critters.Count, 5);
            foreach (var critter in flock.Critters)
            {
                Assert.IsNull(critter.Row);
                Assert.IsTrue(critter.IsFlying || !ground.IsWater(critter.Arc), critter.Kind.Name);
            }
        }

        [Test]
        public void DucklingsStayWithTheirParent()
        {
            var family = CritterKind.All.First(k => k.Young > 0);
            float spot = Enumerable.Range(0, 480).Select(i => i * 0.1f).First(arc => ground.Suits(family, SurfaceRow.Front, arc));
            var parent = new Critter(family, SurfaceRow.Front, spot, ground, new System.Random(3));
            for (int i = 0; i < 3000; i++)
            {
                parent.Tick(Step);
                foreach (var chick in parent.Young)
                    Assert.Less(ArcRange.Distance(chick.Arc, parent.Arc, ground.Circumference), 0.7f);
            }
        }

        void Live(float seconds, float mood)
        {
            for (float t = 0; t < seconds; t += Step)
                flock.Tick(Step, mood);
        }

        sealed class Plot : IPlanetOccupant
        {
            public string Id => "plot";
            public OccupantKind Kind => OccupantKind.Building;
            public System.Collections.Generic.IReadOnlyCollection<string> Tags { get; } = new string[0];
        }
    }
}
