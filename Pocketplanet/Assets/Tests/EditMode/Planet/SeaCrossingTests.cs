using System.Linq;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class SeaCrossingTests
    {
        const float Spacing = 0.5f;
        static readonly Footprint Bridge = new Footprint(1f, RowPreference.Any, new LandOnlyRule(), acrossSea: true);

        static SurfaceProfile Rim(string rim) => new SurfaceProfile(
            rim.Select(c => new SurfaceSample(c == 'L' ? TerrainKind.Land : TerrainKind.Water, 0, false)).ToArray(), Spacing);

        static (PlacementValidator Placement, SurfaceLayer Surface) Planet(string rim)
        {
            var surface = new SurfaceLayer(Rim(rim));
            return (new PlacementValidator(surface, new BiomeTable(DefaultBiomes.Create())), surface);
        }

        [TestCase("LLLL~~~~LLLL", 3f)]
        [TestCase("LLLL~~~~LLLL", 2.1f)]
        [TestCase("LLLL~~~~LLLL", 1.8f)]
        public void ABridge_SnapsFromShoreToShore(string rim, float arc)
        {
            var result = Planet(rim).Placement.Check(Bridge, arc);
            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(3f, result.Range.Center, 1e-3f);
            Assert.AreEqual(2f, Seas.Near(Rim(rim), arc).Value.Length, 0.03f);
        }

        [Test]
        public void ASeaAcrossArcZero_IsOneSea()
        {
            var result = Planet("~~LLLLLL~~").Placement.Check(Bridge, 4.9f);
            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(0f, ArcRange.Distance(result.Range.Center, 0f, 5f), 1e-3f);
        }

        [TestCase("LLLLLLLL~~~~", 1f)]
        [TestCase("LLLL~LLLLLLL", 2.25f)]
        [TestCase("~~~~~~~~", 1f)]
        public void WithoutTwoShoresOfASea_ThereIsNoBridge(string rim, float arc) =>
            Assert.AreEqual(PlacementReason.NoSea, Planet(rim).Placement.Check(Bridge, arc).Reason);

        [Test]
        public void ASecondBridge_IsRefusedInEveryLayer()
        {
            var (placement, surface) = Planet("LLLL~~~~LLLL");
            surface.Row(SurfaceRow.Back).TryAdd(new FakeOccupant("bridge"), placement.Check(Bridge, 3f).Range);
            foreach (var row in SurfaceRows.FrontToBack)
                Assert.AreEqual(PlacementReason.AlreadyBridged, placement.Check(Bridge, 3f, row).Reason);
        }

        [Test]
        public void WhatStandsOnTheShore_LeavesRoomForABridge()
        {
            var (placement, surface) = Planet("LLLL~~~~LLLL");
            surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("harbor"), new ArcRange(1f, 1f, 6f));
            surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("beach"), new ArcRange(4f, 1f, 6f));
            Assert.IsTrue(placement.Check(Bridge, 3f).IsValid);
        }

        [Test]
        public void AHouseLeaningOverTheWaterline_LeavesRoomForABridge()
        {
            var (placement, surface) = Planet("LLLL~~~~LLLL");
            var house = placement.Check(new Footprint(1f, RowPreference.Front, new LandOnlyRule()), 1.7f);
            Assert.IsTrue(house.IsValid);
            surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("house"), house.Range);
            Assert.IsTrue(placement.Check(Bridge, 3f).IsValid);
        }

        [Test]
        public void ACrossing_JoinsTheLandsUntilItIsRemoved()
        {
            var profile = Rim("LLLL~~~~LLLL~~~~");
            var map = new LandMap(profile);
            var sea = Seas.Near(profile, 3f).Value;
            map.AddCrossing(sea);
            Assert.IsTrue(map.SameLand(1f, 5f));
            Assert.AreEqual(1f, map.Heading(1f, 5f));
            Assert.AreEqual(4f, map.Walk(1f, 5f), 1e-3f);
            Assert.IsFalse(map.IsSea(3f));
            Assert.IsTrue(map.IsSea(7f));
            Assert.AreNotEqual(map.ContinentAt(1f), map.ContinentAt(5f));
            map.RemoveCrossing(sea);
            Assert.IsFalse(map.SameLand(1f, 5f));
            Assert.IsTrue(map.IsSea(3f));
        }

        [Test]
        public void WithEverySeaCrossed_TheShortWayRoundIsTaken()
        {
            var profile = Rim("LLLL~~~~LLLL~~~~");
            var map = new LandMap(profile);
            map.AddCrossing(Seas.Near(profile, 3f).Value);
            map.AddCrossing(Seas.Near(profile, 7f).Value);
            Assert.AreEqual(-1f, map.Heading(0.5f, 5.5f));
            Assert.AreEqual(3f, map.Walk(0.5f, 5.5f), 1e-3f);
        }
    }
}
