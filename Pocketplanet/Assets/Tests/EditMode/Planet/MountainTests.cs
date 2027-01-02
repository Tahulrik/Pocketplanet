using System.Linq;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class MountainTests
    {
        [Test]
        public void Generation_PlacesMountains()
        {
            Assert.IsNotEmpty(TestPlanets.GenerateWithMountains(2).Surface.Mountains);
        }

        [Test]
        public void NoMountains_WhenRateIsZero()
        {
            Assert.IsEmpty(TestPlanets.Generate(2).Surface.Mountains);
        }

        [Test]
        public void Mountains_StandFullyOnLand()
        {
            var planet = TestPlanets.GenerateWithMountains(3);
            foreach (var mountain in planet.Surface.Mountains)
                Assert.IsTrue(planet.Surface.Profile.IsAll(mountain.Range, s => s.Terrain == TerrainKind.Land), mountain.Id);
        }

        [Test]
        public void Mountains_MatchTheLandUnderTheWholeSlope()
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var planet = TestPlanets.GenerateWithMountains(seed);
                foreach (var mountain in planet.Surface.Mountains)
                {
                    string tag = mountain.Climate switch
                    {
                        MountainKind.Snow => "Cold",
                        MountainKind.Desert => "Arid",
                        _ => "Fertile"
                    };
                    Assert.IsTrue(planet.Surface.Profile.IsAll(mountain.Range, sample => planet.Biomes[sample.Biome].HasTag(tag)),
                        $"Seed {seed}, {mountain.Id}");
                }
            }
        }

        [Test]
        public void DesertMountain_CanFitExactlyBetweenTwoCoastalMargins()
        {
            var settings = TestPlanets.Settings(1, mountainsPerLandUnit: .1f);
            var biomes = new BiomeTable(settings.BiomeTable);
            var desert = new SurfaceSample(TerrainKind.Land, (byte)settings.BiomeTable.FindIndex(b => b.HasTag("Arid")), false);
            var water = new SurfaceSample(TerrainKind.Water, biomes.DeepWater, false);
            SurfaceProfile Coast(int blocks) => new(Enumerable.Repeat(water, 20).Concat(Enumerable.Repeat(desert, blocks)).ToArray(), .2f);
            var peak = MountainLayout.Generate(Coast(22), biomes, settings, 17).Single();
            Assert.AreEqual(MountainKind.Desert, peak.Climate);
            Assert.AreEqual(5f, peak.Range.Start, .0001f);
            Assert.AreEqual(2.4f, peak.Range.Length, .0001f);
            Assert.IsEmpty(MountainLayout.Generate(Coast(21), biomes, settings, 17));
        }

        [Test]
        public void OneMountainCanBeAnyOfThreeEligibleClimates()
        {
            var settings = TestPlanets.Settings(1, mountainsPerLandUnit: .01f);
            var biomes = new BiomeTable(settings.BiomeTable);
            var samples = new[] { "Cold", "Arid", "Fertile" }.SelectMany(tag =>
                Enumerable.Repeat(new SurfaceSample(TerrainKind.Land,
                    (byte)settings.BiomeTable.FindIndex(b => b.HasTag(tag)), false), 12));
            var profile = new SurfaceProfile(samples.ToArray(), .5f);
            var kinds = Enumerable.Range(1, 16).Select(seed => MountainLayout.Generate(profile, biomes, settings, seed).Single().Climate);
            CollectionAssert.AreEquivalent(new[] { MountainKind.Snow, MountainKind.Desert, MountainKind.Woodland }, kinds.Distinct());
        }

        [Test]
        public void Mountains_KeepTheirDistanceFromTheCoast()
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var planet = TestPlanets.GenerateWithMountains(seed);
                var margin = planet.Settings.MountainToCoast;
                foreach (var mountain in planet.Surface.Mountains)
                    Assert.IsTrue(planet.Surface.Profile.IsAll(
                        ArcRange.Centered(mountain.Range.Center, mountain.Range.Length + 2f * margin, mountain.Range.Circumference),
                        s => s.Terrain == TerrainKind.Land), $"Seed {seed}, {mountain.Id}");
            }
        }

        [Test]
        public void Mountains_KeepTheirDistanceFromTheCity_WhereverItStands([Values(0f, 7f, 23.9f, 47.5f)] float cityStart)
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var settings = TestPlanets.Settings(seed, mountainsPerLandUnit: 0.15f);
                var city = new ArcRange(cityStart, 3f, settings.Circumference);
                var wide = new ArcRange(cityStart - settings.MountainToCity + 0.01f, 3f + 2f * settings.MountainToCity - 0.02f, settings.Circumference);
                foreach (var mountain in PlanetGenerator.Generate(settings, city: new[] { city }).Surface.Mountains)
                    Assert.IsFalse(mountain.Range.Overlaps(wide), $"Seed {seed}, {mountain.Id}");
            }
        }

        [Test]
        public void Mountains_ReserveTheirRow_AndBlockBuildingThere()
        {
            var planet = TestPlanets.GenerateWithMountains(4);
            var mountain = planet.Surface.Mountains.First();
            Assert.IsFalse(planet.Surface.Row(mountain.Row).IsFree(mountain.Range));
            var result = planet.Placement.Check(new Footprint(0.5f, RowPreference.Any, new LandOnlyRule()), mountain.Range.Center, mountain.Row);
            Assert.AreEqual(PlacementReason.Occupied, result.Reason);
        }

        [Test]
        public void Mountains_NeverHideOneAnother()
        {
            var planet = TestPlanets.GenerateWithMountains(5, 0.3f);
            var mountains = planet.Surface.Mountains;
            for (int i = 0; i < mountains.Count; i++)
                for (int j = i + 1; j < mountains.Count; j++)
                    Assert.IsFalse(mountains[i].Range.Overlaps(mountains[j].Range));
        }

        [Test]
        public void SameSeed_SameMountains()
        {
            var a = TestPlanets.GenerateWithMountains(6).Surface.Mountains.Select(m => m.Range.Center).ToArray();
            var b = TestPlanets.GenerateWithMountains(6).Surface.Mountains.Select(m => m.Range.Center).ToArray();
            CollectionAssert.AreEqual(a, b);
        }

        [Test]
        public void HeightAt_FlatPeak_SlopesToZeroAtTheFeet()
        {
            var mountain = new MountainFeature(0, new ArcRange(10f, 4f, 48f), SurfaceRow.Back, 2f, 0.3f, 0);
            Assert.AreEqual(2f, mountain.HeightAt(12f), 1e-4f);
            Assert.AreEqual(2f, mountain.HeightAt(12.5f), 1e-4f);
            Assert.AreEqual(0f, mountain.HeightAt(10f), 1e-4f);
            Assert.AreEqual(0f, mountain.HeightAt(20f), 1e-4f);
            var slope = mountain.HeightAt(11f);
            Assert.That(slope, Is.GreaterThan(0f).And.LessThan(2f));
            Assert.IsTrue(mountain.Peak.Contains(12f));
            Assert.IsFalse(mountain.Peak.Contains(10.5f));
        }

        [Test]
        public void Mountain_IsATaggedOccupant()
        {
            var mountain = TestPlanets.GenerateWithMountains(2).Surface.Mountains.First();
            Assert.AreEqual(OccupantKind.Mountain, mountain.Kind);
            CollectionAssert.Contains(mountain.Tags, MountainFeature.Tag);
        }
    }
}
