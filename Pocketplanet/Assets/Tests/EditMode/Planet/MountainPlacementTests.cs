using System.Linq;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class MountainPlacementTests
    {
        static readonly Footprint Resort = new Footprint(0.8f, RowPreference.Any, new LandOnlyRule(), onMountain: true);

        sealed class Occupant : IPlanetOccupant
        {
            public string Id => "Resort";
            public OccupantKind Kind => OccupantKind.Building;
            public System.Collections.Generic.IReadOnlyCollection<string> Tags => new string[0];
        }

        static (PlanetModel Planet, MountainFeature Mountain) Planet()
        {
            var planet = TestPlanets.GenerateWithMountains(4);
            return (planet, planet.Surface.Mountains.First());
        }

        [Test]
        public void FitsOnAMountain_AndSnapsToItsCentre()
        {
            var (planet, mountain) = Planet();
            var result = planet.Placement.Check(Resort, mountain.Range.Start + mountain.Range.Length * 0.2f, mountain.Row);
            Assert.IsTrue(result.IsValid);
            Assert.IsTrue(result.OnMountain);
            Assert.AreEqual(mountain.Row, result.Row);
            Assert.AreEqual(mountain.Range.Center, result.Range.Center, 1e-4f);
        }

        [Test]
        public void NeedsAMountain_InTheChosenRow()
        {
            var (planet, mountain) = Planet();
            var arc = mountain.Range.Center;
            foreach (var row in SurfaceRows.FrontToBack)
                if (planet.Surface.MountainAt(row, arc) == null)
                    Assert.AreEqual(PlacementReason.NoMountain, planet.Placement.Check(Resort, arc, row).Reason);
        }

        [Test]
        public void PointingAtAMountain_TakesItsRow_WhicheverRowIsPreferred()
        {
            var (planet, mountain) = Planet();
            foreach (var preferred in SurfaceRows.FrontToBack)
            {
                if (preferred != mountain.Row && planet.Surface.MountainAt(preferred, mountain.Range.Center) != null)
                    continue;
                var result = planet.Placement.CheckPointedAt(Resort, mountain.Range.Center, preferred);
                Assert.IsTrue(result.IsValid && result.OnMountain, $"Preferred row {preferred}");
                Assert.AreEqual(mountain.Row, result.Row);
            }
        }

        [Test]
        public void PointingAtAMountain_KeepsOrdinaryBuildingsInThePreferredRow()
        {
            var (planet, mountain) = Planet();
            var house = new Footprint(0.5f, RowPreference.Any, new LandOnlyRule());
            foreach (var preferred in SurfaceRows.FrontToBack)
                Assert.AreEqual(preferred, planet.Placement.CheckPointedAt(house, mountain.Range.Center, preferred).Row);
        }

        [Test]
        public void OneResortPerMountain_UntilItIsRemoved()
        {
            var (planet, mountain) = Planet();
            var arc = mountain.Range.Center;
            var resort = new Occupant();
            var slopes = planet.Surface.Slopes(mountain.Row);
            Assert.IsTrue(slopes.TryAdd(resort, planet.Placement.Check(Resort, arc, mountain.Row).Range));
            Assert.AreEqual(PlacementReason.Occupied, planet.Placement.Check(Resort, arc, mountain.Row).Reason);
            slopes.Remove(resort);
            Assert.IsTrue(planet.Placement.Check(Resort, arc, mountain.Row).IsValid);
        }

        [Test]
        public void TheMountainStillBlocksOrdinaryBuildings()
        {
            var (planet, mountain) = Planet();
            var house = new Footprint(0.5f, RowPreference.Any, new LandOnlyRule());
            Assert.AreEqual(PlacementReason.Occupied, planet.Placement.Check(house, mountain.Range.Center, mountain.Row).Reason);
        }

        [Test]
        public void AResort_CanBeFoundFromAnywhere_ExceptWithoutMountains()
        {
            var (planet, mountain) = Planet();
            var found = planet.Placement.FindAnywhere(Resort, mountain.Range.Center + planet.Frame.Circumference / 2f);
            Assert.IsTrue(found.HasValue && found.Value.OnMountain);
            Assert.IsFalse(TestPlanets.Generate(2).Placement.FindAnywhere(Resort, 0f).HasValue);
        }
    }
}
