using System.Linq;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class PlacementTests
    {
        static readonly IPlacementRule LandOnly = new LandOnlyRule();

        static float CenterOfLongest(IPlanet planet, TerrainKind terrain) =>
            planet.Surface.Profile.Segments.Where(s => s.Terrain == terrain).OrderByDescending(s => s.Range.Length).First().Range.Center;

        static float CoastBoundary(IPlanet planet)
        {
            var profile = planet.Surface.Profile;
            for (int i = 0; i < profile.SampleCount; i++)
            {
                var previous = profile.SampleAtIndex((i - 1 + profile.SampleCount) % profile.SampleCount);
                if (profile.SampleAtIndex(i).Terrain == TerrainKind.Land && previous.Terrain == TerrainKind.Water)
                    return i * profile.Spacing;
            }
            Assert.Fail("No coast found.");
            return 0f;
        }

        static (PlacementValidator validator, SurfaceLayer surface) HandBuilt(params TerrainKind[] terrains)
        {
            var biomes = new BiomeTable(DefaultBiomes.Create());
            var samples = terrains.Select(t => new SurfaceSample(t, t == TerrainKind.Land ? (byte)0 : biomes.ShallowWater, false)).ToArray();
            var surface = new SurfaceLayer(new SurfaceProfile(samples, 1f));
            return (new PlacementValidator(surface, biomes), surface);
        }

        static TerrainKind[] Repeat(TerrainKind terrain, int count) => Enumerable.Repeat(terrain, count).ToArray();

        [Test]
        public void ShelterOnlyBlocksFoundationsInItsBand()
        {
            var planet = TestPlanets.Generate(3);
            float arc = CenterOfLongest(planet, TerrainKind.Land);
            var silo = new Footprint(1, RowPreference.Any, LandOnly, deepFoundation: true);
            var shop = new Footprint(1, RowPreference.Any, LandOnly);
            var site = planet.Placement.Check(silo, arc);
            Assert.IsTrue(site.IsValid && site.DeepFoundation);
            var bunker = new FakeOccupant("bunker");
            Assert.IsTrue(planet.Underground.Track(0).TryAdd(bunker, site.Range));
            Assert.IsTrue(planet.Underground.Track(1).IsFree(site.Range));
            foreach (var row in SurfaceRows.FrontToBack)
            {
                Assert.AreEqual(PlacementReason.Occupied, planet.Placement.Check(silo, arc, row).Reason);
                Assert.IsTrue(planet.Placement.Check(shop, arc, row).IsValid);
            }
            Assert.IsTrue(planet.Underground.Track(0).Remove(bunker));
            Assert.IsTrue(planet.Placement.Check(silo, arc).IsValid);
        }

        [Test]
        public void LandOnly_OnLand_Valid_FrontRow()
        {
            var planet = TestPlanets.Generate(3);
            var result = planet.Placement.Check(new Footprint(1f, RowPreference.Front, LandOnly), CenterOfLongest(planet, TerrainKind.Land));
            Assert.IsTrue(result.IsValid, result.Reason.ToString());
            Assert.AreEqual(SurfaceRow.Front, result.Row);
        }

        [Test]
        public void LandOnly_OnWater_ReasonWater()
        {
            var planet = TestPlanets.Generate(3);
            var result = planet.Placement.Check(new Footprint(1f, RowPreference.Front, LandOnly), CenterOfLongest(planet, TerrainKind.Water));
            Assert.AreEqual(PlacementReason.Water, result.Reason);
        }

        [Test]
        public void LandOnly_UnbuildableBiome_ReasonBiomeNotBuildable()
        {
            var settings = TestPlanets.Settings(3);
            foreach (var biome in settings.BiomeTable.Where(b => b.Kind == BiomeKind.Land))
                biome.Buildable = false;
            var planet = PlanetGenerator.Generate(settings);
            var result = planet.Placement.Check(new Footprint(1f, RowPreference.Front, LandOnly), CenterOfLongest(planet, TerrainKind.Land));
            Assert.AreEqual(PlacementReason.BiomeNotBuildable, result.Reason);
        }

        [Test]
        public void RequiredTag_Missing_ReasonMissingBiomeTag()
        {
            var planet = TestPlanets.Generate(3);
            var footprint = new Footprint(1f, RowPreference.Front, LandOnly, requiredTags: new[] { "Volcanic" });
            Assert.AreEqual(PlacementReason.MissingBiomeTag, planet.Placement.Check(footprint, CenterOfLongest(planet, TerrainKind.Land)).Reason);
        }

        [Test]
        public void ForbiddenTag_Present_ReasonForbiddenBiomeTag()
        {
            var planet = TestPlanets.Generate(3);
            var arc = CenterOfLongest(planet, TerrainKind.Land);
            var tag = planet.Biomes[planet.Surface.Profile.BiomeAt(arc)].Tags[0];
            var footprint = new Footprint(0.1f, RowPreference.Front, LandOnly, forbiddenTags: new[] { tag });
            Assert.AreEqual(PlacementReason.ForbiddenBiomeTag, planet.Placement.Check(footprint, arc).Reason);
        }

        [Test]
        public void Coastal_AtCoast_Valid()
        {
            var planet = TestPlanets.Generate(3);
            var result = planet.Placement.Check(new Footprint(2f, RowPreference.Front, new CoastalRule()), CoastBoundary(planet));
            Assert.IsTrue(result.IsValid, result.Reason.ToString());
        }

        [Test]
        public void Coastal_Inland_RuleViolation()
        {
            var planet = TestPlanets.Generate(3);
            var result = planet.Placement.Check(new Footprint(1f, RowPreference.Front, new CoastalRule()), CenterOfLongest(planet, TerrainKind.Land));
            Assert.AreEqual(PlacementReason.RuleViolation, result.Reason);
        }

        [Test]
        public void Any_FrontTaken_FallsBackToMiddle()
        {
            var (validator, surface) = HandBuilt(Repeat(TerrainKind.Land, 10));
            surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("a"), ArcRange.Centered(5f, 2f, 10f));
            var result = validator.Check(new Footprint(2f, RowPreference.Any, LandOnly), 5f);
            Assert.IsTrue(result.IsValid);
            Assert.AreEqual(SurfaceRow.Middle, result.Row);
        }

        [Test]
        public void Any_AllRowsTaken_ReasonOccupied()
        {
            var (validator, surface) = HandBuilt(Repeat(TerrainKind.Land, 10));
            surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("a"), ArcRange.Centered(5f, 2f, 10f));
            surface.Row(SurfaceRow.Back).TryAdd(new FakeOccupant("b"), ArcRange.Centered(5f, 2f, 10f));
            surface.Row(SurfaceRow.Middle).TryAdd(new FakeOccupant("c"), ArcRange.Centered(5f, 2f, 10f));
            Assert.AreEqual(PlacementReason.Occupied, validator.Check(new Footprint(2f, RowPreference.Any, LandOnly), 5f).Reason);
        }

        [Test]
        public void ExplicitRow_UsesOnlyThatRow()
        {
            var (validator, surface) = HandBuilt(Repeat(TerrainKind.Land, 10));
            surface.Row(SurfaceRow.Middle).TryAdd(new FakeOccupant("a"), ArcRange.Centered(5f, 2f, 10f));
            var footprint = new Footprint(2f, RowPreference.Any, LandOnly);
            Assert.AreEqual(PlacementReason.Occupied, validator.Check(footprint, 5f, SurfaceRow.Middle).Reason);
            Assert.AreEqual(SurfaceRow.Back, validator.Check(footprint, 5f, SurfaceRow.Back).Row);
        }

        [Test]
        public void ExplicitRow_NotAllowedByFootprint_ReasonRowNotAllowed()
        {
            var (validator, _) = HandBuilt(Repeat(TerrainKind.Land, 10));
            var result = validator.Check(new Footprint(2f, RowPreference.Front, LandOnly), 5f, SurfaceRow.Back);
            Assert.AreEqual(PlacementReason.RowNotAllowed, result.Reason);
        }

        [Test]
        public void FindNearestValid_ExplicitRow_NudgesWithinThatRow()
        {
            var (validator, surface) = HandBuilt(Repeat(TerrainKind.Land, 10));
            surface.Row(SurfaceRow.Back).TryAdd(new FakeOccupant("a"), ArcRange.Centered(5f, 2f, 10f));
            var result = validator.FindNearestValid(new Footprint(1f, RowPreference.Any, LandOnly), 5f, 3f, SurfaceRow.Back);
            Assert.IsTrue(result.HasValue);
            Assert.AreEqual(SurfaceRow.Back, result.Value.Row);
            Assert.GreaterOrEqual(ArcRange.Distance(result.Value.Range.Center, 5f, 10f), 1.49f);
        }

        [Test]
        public void Order_RuleBeforeOccupancy()
        {
            var (validator, surface) = HandBuilt(Repeat(TerrainKind.Water, 10));
            surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("a"), ArcRange.Centered(5f, 2f, 10f));
            Assert.AreEqual(PlacementReason.Water, validator.Check(new Footprint(2f, RowPreference.Front, LandOnly), 5f).Reason);
        }

        [Test]
        public void AcrossSeam_OccupiedDetected()
        {
            var (validator, surface) = HandBuilt(Repeat(TerrainKind.Land, 10));
            surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("a"), ArcRange.Centered(9.7f, 1f, 10f));
            Assert.AreEqual(PlacementReason.Occupied, validator.Check(new Footprint(2f, RowPreference.Front, LandOnly), 0.1f).Reason);
        }

        [Test]
        public void FindNearestValid_NudgesOffOccupant()
        {
            var planet = TestPlanets.Generate(3);
            var center = CenterOfLongest(planet, TerrainKind.Land);
            var taken = ArcRange.Centered(center, 2f, planet.Frame.Circumference);
            planet.Surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("a"), taken);
            var result = planet.Placement.FindNearestValid(new Footprint(2f, RowPreference.Front, LandOnly), center, 3f);
            Assert.IsTrue(result.HasValue);
            Assert.IsTrue(result.Value.IsValid);
            Assert.IsFalse(result.Value.Range.Overlaps(taken));
            Assert.LessOrEqual(ArcRange.Distance(result.Value.Range.Center, center, planet.Frame.Circumference), 3f);
        }

        [Test]
        public void FindNearestValid_NoRoom_ReturnsNull()
        {
            var (validator, _) = HandBuilt(Repeat(TerrainKind.Land, 3).Concat(Repeat(TerrainKind.Water, 7)).ToArray());
            Assert.IsNull(validator.FindNearestValid(new Footprint(4f, RowPreference.Any, LandOnly), 1.5f, 10f));
        }

        [Test]
        public void FindNearestValid_FullyOccupied_ReturnsNull()
        {
            var (validator, surface) = HandBuilt(Repeat(TerrainKind.Land, 10));
            surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("a"), new ArcRange(0f, 10f, 10f));
            surface.Row(SurfaceRow.Back).TryAdd(new FakeOccupant("b"), new ArcRange(0f, 10f, 10f));
            surface.Row(SurfaceRow.Middle).TryAdd(new FakeOccupant("c"), new ArcRange(0f, 10f, 10f));
            Assert.IsNull(validator.FindNearestValid(new Footprint(1f, RowPreference.Any, LandOnly), 5f, 10f));
        }

        [Test]
        public void FindAnywhere_FromMidOcean_FindsLand()
        {
            var planet = TestPlanets.Generate(3);
            var footprint = new Footprint(1f, RowPreference.Front, LandOnly);
            var oceanCenter = CenterOfLongest(planet, TerrainKind.Water);
            Assert.IsNull(planet.Placement.FindNearestValid(footprint, oceanCenter, 1.5f));
            var result = planet.Placement.FindAnywhere(footprint, oceanCenter);
            Assert.IsTrue(result.HasValue);
            Assert.IsTrue(result.Value.IsValid);
        }

        [Test]
        public void FindAnywhere_StaysInsideTheAllowedArea()
        {
            var planet = TestPlanets.Generate(3);
            var land = new LandMap(planet.Surface.Profile);
            var footprint = new Footprint(1f, RowPreference.Front, LandOnly);
            for (int wanted = 0; wanted < 3; wanted++)
                for (float start = 0f; start < planet.Frame.Circumference; start += 5f)
                    Assert.AreEqual(wanted, land.LandAt(planet.Placement.FindAnywhere(footprint, start, arc => land.LandAt(arc) == wanted).Value.Range.Center));
            Assert.IsNull(planet.Placement.FindAnywhere(footprint, 0f, _ => false));
        }

        [Test]
        public void PlacementRules_CreateMatchesKind()
        {
            Assert.IsInstanceOf<LandOnlyRule>(PlacementRules.Create(PlacementRuleKind.LandOnly));
            Assert.IsInstanceOf<CoastalRule>(PlacementRules.Create(PlacementRuleKind.Coastal));
        }

        static readonly Footprint Visitor = new Footprint(2f, RowPreference.Front, LandOnly);

        static (PlacementValidator validator, SurfaceLayer surface) BuiltUp(params float[] widths)
        {
            var (validator, surface) = HandBuilt(Repeat(TerrainKind.Land, 24));
            var start = 0f;
            foreach (var width in widths)
            {
                Assert.IsTrue(surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant($"{start}"), new ArcRange(start, width, 24f)));
                start += width;
            }
            return (validator, surface);
        }

        [Test]
        public void Overlapping_HidesAsLittleAsPossible()
        {
            var (validator, surface) = BuiltUp(8f, 8f, 7f);
            Assert.IsNull(validator.FindAnywhere(Visitor, 5f));
            var plot = validator.FindOverlapping(Visitor, 5f, _ => 1f).Value;
            Assert.IsTrue(plot.IsValid && plot.Overlaps);
            var gap = new ArcRange(23f, 1f, 24f);
            Assert.AreEqual(1f, plot.Range.SharedWith(gap), .01f);
            Assert.IsFalse(surface.Row(SurfaceRow.Front).IsFree(plot.Range));
        }

        [Test]
        public void Overlapping_PrefersWhatIsCheap_AndNeverCoversTheForbidden()
        {
            var (validator, _) = BuiltUp(8f, 8f, 8f);
            float? CostOf(IPlanetOccupant one) => one.Id == "0" ? null : one.Id == "8" ? 1f : 3f;
            var plot = validator.FindOverlapping(Visitor, 2f, CostOf).Value;
            Assert.GreaterOrEqual(plot.Range.Start, 8f);
            Assert.LessOrEqual(plot.Range.Start + plot.Range.Length, 16.001f);
            Assert.IsNull(validator.FindOverlapping(Visitor, 2f, _ => null));
        }

        [Test]
        public void Overlapping_KeepsClearOfTheSeaAndOfOtherVisitors()
        {
            var (validator, surface) = HandBuilt(Repeat(TerrainKind.Land, 4).Concat(Repeat(TerrainKind.Water, 20)).ToArray());
            Assert.IsTrue(surface.Row(SurfaceRow.Front).TryAdd(new FakeOccupant("town"), new ArcRange(0f, 4f, 24f)));
            var plot = validator.FindOverlapping(Visitor, 12f, _ => 1f).Value;
            Assert.AreEqual(2f, plot.Range.Center, 1.5f);
            Assert.IsTrue(surface.Overlays(SurfaceRow.Front).TryAdd(new FakeOccupant("circus"), new ArcRange(0.5f, 3f, 24f)));
            Assert.IsNull(validator.FindOverlapping(Visitor, 12f, _ => 1f));
        }

        [Test]
        public void AnOverlay_TakesNoGround_ButIsNotBare()
        {
            var (_, surface) = HandBuilt(Repeat(TerrainKind.Land, 24));
            var range = new ArcRange(3f, 2f, 24f);
            Assert.IsTrue(surface.Overlays(SurfaceRow.Middle).TryAdd(new FakeOccupant("circus"), range));
            Assert.IsTrue(surface.IsFreeInAllRows(range));
            Assert.IsFalse(surface.IsBareInAllRows(range));
            Assert.IsTrue(surface.IsBare(SurfaceRow.Front, range));
        }

        [Test]
        public void SharedWith_WorksAcrossTheStartOfTheRim()
        {
            Assert.AreEqual(1f, new ArcRange(22f, 3f, 24f).SharedWith(new ArcRange(0f, 4f, 24f)), .001f);
            Assert.AreEqual(2f, new ArcRange(3f, 2f, 24f).SharedWith(new ArcRange(1f, 9f, 24f)), .001f);
            Assert.AreEqual(0f, new ArcRange(3f, 2f, 24f).SharedWith(new ArcRange(9f, 2f, 24f)));
        }
    }
}
