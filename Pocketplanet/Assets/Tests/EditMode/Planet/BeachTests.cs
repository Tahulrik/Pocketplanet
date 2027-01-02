using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class BeachTests
    {
        const float Width = 3f;
        static readonly Footprint Resort =
            new Footprint(Width, RowPreference.Any, new LandOnlyRule(), onMountain: true, onBeach: true);

        static (PlacementValidator Placement, SurfaceLayer Surface) Coast(int land, int water, int land2 = 0)
        {
            var biomes = new BiomeTable(DefaultBiomes.Create());
            var ground = new SurfaceSample(TerrainKind.Land, 0, false);
            var sea = new SurfaceSample(TerrainKind.Water, biomes.ShallowWater, false);
            var samples = Enumerable.Repeat(ground, land).Concat(Enumerable.Repeat(sea, water))
                .Concat(Enumerable.Repeat(ground, land2)).ToArray();
            var surface = new SurfaceLayer(new SurfaceProfile(samples, 0.25f));
            return (new PlacementValidator(surface, biomes), surface);
        }

        [TestCase(9.9f, 8.5f, 1)]
        [TestCase(8f, 8.5f, 1)]
        [TestCase(10.3f, 8.5f, 1)]
        [TestCase(0.2f, 1.5f, -1)]
        [TestCase(19.8f, 1.5f, -1)]
        public void ABeach_SnapsToTheWaterline(float arc, float centre, int seaSide)
        {
            var (placement, surface) = Coast(land: 40, water: 40);
            var result = placement.Check(Resort, arc);
            Assert.IsTrue(result.IsValid);
            Assert.IsFalse(result.OnMountain);
            Assert.AreEqual(centre, result.Range.Center, 1e-3f);
            Assert.AreEqual(seaSide, Beaches.SeaSide(surface.Profile, result.Range));
        }

        [TestCase(5f)]
        [TestCase(15f)]
        public void InlandAndOutAtSea_ThereIsNoBeach(float arc)
        {
            var (placement, _) = Coast(land: 40, water: 40);
            Assert.AreEqual(PlacementReason.NoMountainOrBeach, placement.Check(Resort, arc).Reason);
        }

        [Test]
        public void AHarbor_NeedsACoast()
        {
            var harbor = new Footprint(1.25f, RowPreference.Any, new LandOnlyRule(), onBeach: true);
            var (placement, _) = Coast(land: 40, water: 40);
            Assert.IsTrue(placement.Check(harbor, 9.5f).IsValid);
            Assert.AreEqual(PlacementReason.NoBeach, placement.Check(harbor, 5f).Reason);
        }

        [TestCase(5f, 5f)]
        [TestCase(9.5f, 8.5f)]
        public void WhereGrasslandWillDo_ACoastStillWins(float arc, float centre)
        {
            var anywhere = new Footprint(Width, RowPreference.Any, new LandOnlyRule(), onMountain: true, onBeach: true, orGrassland: true);
            var (placement, _) = Coast(land: 40, water: 40);
            var result = placement.Check(anywhere, arc);
            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(centre, result.Range.Center, 1e-3f);
        }

        [TestCase(3f, true)]
        [TestCase(8.4f, true)]
        [TestCase(9f, false)]
        [TestCase(10f, false)]
        [TestCase(15f, false)]
        public void AwayFromTheCoast_OnlyWholeGrasslandWillDo(float arc, bool isValid)
        {
            var biomes = new BiomeTable(DefaultBiomes.Create());
            const byte Grassland = 0, Desert = 2;
            var samples = Enumerable.Repeat(Grassland, 40).Concat(Enumerable.Repeat(Desert, 40))
                .Select(biome => new SurfaceSample(TerrainKind.Land, biome, false)).ToArray();
            var placement = new PlacementValidator(new SurfaceLayer(new SurfaceProfile(samples, 0.25f)), biomes);
            var resort = new Footprint(Width, RowPreference.Any, new LandOnlyRule(), onMountain: true, onBeach: true, orGrassland: true);
            Assert.AreEqual(isValid ? PlacementReason.None : PlacementReason.NoResortGround, placement.Check(resort, arc).Reason);
        }

        [Test]
        public void AGarden_HasNoSwimmers()
        {
            var garden = new BeachDay(new BeachShape(2.4f, 1, 7.64f, hasSea: false), 0.5f);
            for (var time = 0f; time <= garden.Duration; time += 0.1f)
            {
                var (position, _, move) = garden.At(time);
                Assert.AreNotEqual(BeachMove.Swimming, move);
                Assert.LessOrEqual(position.x, 1.2f);
            }
        }

        [Test]
        public void APuddle_IsNoSea()
        {
            var (placement, _) = Coast(land: 40, water: 3, land2: 40);
            Assert.AreEqual(PlacementReason.NoMountainOrBeach, placement.Check(Resort, 9f).Reason);
        }

        [Test]
        public void AnIslandNarrowerThanTheBeach_IsTooSmall()
        {
            var (placement, _) = Coast(land: 8, water: 60);
            Assert.AreEqual(PlacementReason.Water, placement.Check(Resort, 1f).Reason);
        }

        [Test]
        public void AMountainWins_AlsoWhenItIsTaken()
        {
            var planet = TestPlanets.GenerateWithMountains(4);
            var mountain = planet.Surface.Mountains.First();
            Assert.IsTrue(planet.Placement.Check(Resort, mountain.Range.Center, mountain.Row).OnMountain);
            planet.Surface.Slopes(mountain.Row).TryAdd(mountain, mountain.Range);
            Assert.AreEqual(PlacementReason.Occupied, planet.Placement.Check(Resort, mountain.Range.Center, mountain.Row).Reason);
        }

        [Test]
        public void PlanetsHaveBeaches()
        {
            for (int seed = 1; seed <= 10; seed++)
                Assert.IsTrue(TestPlanets.Generate(seed).Placement.FindAnywhere(Resort, 0f).HasValue, $"Seed {seed}");
        }

        [TestCase(1)]
        [TestCase(-1)]
        public void ADay_GoesToTheChair_IntoTheSea_AndHome(int seaSide)
        {
            var beach = new BeachShape(2.4f, seaSide, 7.6f);
            var chairs = new OutdoorSeats(OutdoorSeats.SunChairs, seaSide, 8);
            for (int chair = 0; chair < chairs.Most; chair++)
            {
                var day = new BeachDay(beach, chairs.Place(chair));
                float deepest = 0f;
                bool lay = false;
                for (float time = 0f; time < day.Duration; time += 0.05f)
                {
                    var (position, _, move) = day.At(time);
                    if (move == BeachMove.Lying)
                    {
                        lay = true;
                        Assert.AreEqual(chairs.Place(chair), position.x, 1e-3f);
                    }
                    else if (Mathf.Abs(position.x * seaSide - beach.HalfWidth) > 0.01f)
                        Assert.AreEqual(move == BeachMove.Swimming, position.x * seaSide > beach.HalfWidth, $"{move} at {position.x}");
                    deepest = Mathf.Max(deepest, position.x * seaSide);
                }
                Assert.IsTrue(lay);
                Assert.Greater(deepest, beach.HalfWidth + 0.4f);
                Assert.AreEqual(0f, day.At(day.Duration).Position.x, 1e-3f);
            }
        }

        [Test]
        public void EveryCampLog_StandsClearOfTheFireAndTheOtherLogs()
        {
            var places = OutdoorSeats.CampLogs;
            for (int log = 0; log < places.Count; log++)
            {
                Assert.Greater(Mathf.Abs(Mathf.Abs(places[log]) - OutdoorSeats.Campfire), 0.09f);
                for (int other = 0; other < log; other++)
                    Assert.Greater(Mathf.Abs(places[log] - places[other]), 0.1f);
            }
        }

        [Test]
        public void EverySunChair_IsForOneGuest()
        {
            var chairs = new OutdoorSeats(OutdoorSeats.SunChairs, 1, 2);
            Assert.IsTrue(chairs.TryTake(out var first));
            Assert.IsTrue(chairs.TryTake(out var second));
            Assert.AreNotEqual(first, second);
            Assert.IsFalse(chairs.TryTake(out _));
            chairs.Release(first);
            Assert.IsTrue(chairs.TryTake(out var again));
            Assert.AreEqual(first, again);
        }
    }
}
