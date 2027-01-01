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
        public void Mountains_StandOnlyOnGreenOrSnowyLand()
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var planet = TestPlanets.GenerateWithMountains(seed);
                foreach (var mountain in planet.Surface.Mountains)
                    Assert.IsTrue(planet.Surface.Profile.IsAll(mountain.Range, s => !planet.Biomes[s.Biome].HasTag("Arid")), $"Seed {seed}, {mountain.Id}");
            }
        }

        [Test]
        public void SnowyMountains_StandOnlyInSnow_AndTheOthersOnlyOutsideIt()
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var planet = TestPlanets.GenerateWithMountains(seed);
                foreach (var mountain in planet.Surface.Mountains)
                    Assert.IsTrue(planet.Surface.Profile.IsAll(mountain.Range,
                        s => planet.Biomes[s.Biome].HasTag("Cold") == mountain.IsSnowy), $"Seed {seed}, {mountain.Id}");
            }
        }

        [Test]
        public void SnowWithRoomForAMountain_AlwaysHasOne()
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var planet = TestPlanets.GenerateWithMountains(seed);
                var profile = planet.Surface.Profile;
                var width = planet.Settings.MountainWidth.x + profile.Spacing;
                var hasRoom = Enumerable.Range(0, profile.SampleCount).Select(i => (i + 0.5f) * profile.Spacing).Any(arc =>
                    profile.IsAll(ArcRange.Centered(arc, width, profile.Circumference), s => planet.Biomes[s.Biome].HasTag("Cold"))
                    && profile.IsAll(ArcRange.Centered(arc, width + 2f * planet.Settings.MountainToCoast, profile.Circumference),
                        s => s.Terrain == TerrainKind.Land));
                if (hasRoom)
                    Assert.IsTrue(planet.Surface.Mountains.Any(m => m.IsSnowy), $"Seed {seed}");
            }
        }

        [Test]
        public void Mountains_KeepTheirDistanceFromTheCoast()
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var planet = TestPlanets.GenerateWithMountains(seed);
                var margin = planet.Settings.MountainToCoast - planet.Surface.Profile.Spacing;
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
        public void Mountains_InTheSameRow_NeverOverlap()
        {
            var planet = TestPlanets.GenerateWithMountains(5, 0.3f);
            var mountains = planet.Surface.Mountains;
            for (int i = 0; i < mountains.Count; i++)
                for (int j = i + 1; j < mountains.Count; j++)
                    if (mountains[i].Row == mountains[j].Row)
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
