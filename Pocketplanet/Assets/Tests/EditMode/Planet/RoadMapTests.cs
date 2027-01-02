using System.Linq;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class RoadMapTests
    {
        static SurfaceLayer Coast(int waterIndex = -1)
        {
            var samples = Enumerable.Range(0, 40).Select(i => new SurfaceSample(
                i == waterIndex ? TerrainKind.Water : TerrainKind.Land, 0, false)).ToArray();
            return new SurfaceLayer(new SurfaceProfile(samples, 0.1f));
        }

        [Test]
        public void ConnectsNearbyLotsAcrossRowsAndSeamButLeavesWilderness()
        {
            var surface = Coast();
            using var roads = new RoadMap(surface);
            surface.Row(SurfaceRow.Back).TryAdd(new FakeOccupant("bank"), new ArcRange(3.2f, 0.6f, 4));
            surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("shop"), new ArcRange(0.2f, 0.5f, 4));
            Assert.IsTrue(roads.Refresh(out var map));
            Assert.AreEqual(255, map[39]);
            Assert.AreEqual(255, map[0]);
            Assert.AreEqual(0, map[20]);
            Assert.IsFalse(roads.Refresh(out _));
        }

        [Test]
        public void ARoadRunsBetweenDistantBuildingsOnTheSameLand()
        {
            var surface = Coast(30);
            using var roads = new RoadMap(surface);
            surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("shop"), new ArcRange(0.2f, 0.5f, 4));
            surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("home"), new ArcRange(2f, 0.5f, 4));
            roads.Refresh(out var map);
            for (int i = 2; i < 24; i++)
                Assert.AreEqual(255, map[i], $"at {i}");
            Assert.AreEqual(0, map[28]);
            Assert.AreEqual(0, map[35]);
        }

        [Test]
        public void DoesNotConnectAcrossWaterOrPaveMountains()
        {
            var surface = Coast(9);
            var row = SurfaceRow.Middle;
            surface.Row(row).TryAdd(new FakeOccupant("a"), new ArcRange(0.3f, 0.4f, 4));
            surface.Row(row).TryAdd(new FakeOccupant("b"), new ArcRange(1.1f, 0.5f, 4));
            surface.TryAddMountain(new MountainFeature(1, new ArcRange(2, 1, 4), row, 1, 0.5f, 1));
            using var roads = new RoadMap(surface);
            roads.Refresh(out var map);
            Assert.AreEqual(255, map[5]);
            Assert.AreEqual(0, map[8]);
            Assert.AreEqual(0, map[9]);
            Assert.AreEqual(0, map[25]);
        }

        [Test]
        public void MovingAndRemovingOverlappingLotsKeepsOnlyOccupiedFrontage()
        {
            var surface = Coast();
            using var roads = new RoadMap(surface);
            var shop = new FakeOccupant("shop");
            var bank = new FakeOccupant("bank");
            var front = surface.Row(SurfaceRow.Front);
            var back = surface.Row(SurfaceRow.Back);
            var range = new ArcRange(3.7f, 0.6f, 4);
            front.TryAdd(shop, range);
            back.TryAdd(bank, range);
            roads.Refresh(out var map);
            Assert.AreEqual(255, map[0]);
            Assert.AreEqual(255, map[39]);
            front.Move(shop, new ArcRange(2, 0.4f, 4));
            Assert.IsTrue(roads.Refresh(out map));
            Assert.AreEqual(255, map[21]);
            Assert.AreEqual(255, map[0]);
            back.Remove(bank);
            Assert.IsTrue(roads.Refresh(out map));
            Assert.AreEqual(0, map[0]);
            front.Remove(shop);
            roads.Refresh(out map);
            Assert.IsTrue(map.All(value => value == 0));
        }
    }
}
