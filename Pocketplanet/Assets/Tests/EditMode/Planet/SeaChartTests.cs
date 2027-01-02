using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class SeaChartTests
    {
        const float Quay = 1.2f;
        const float Berth = 1.45f;
        const float HalfShip = 0.55f;

        static List<Mooring> Moorings(PlanetModel planet)
        {
            var profile = planet.Surface.Profile;
            var moorings = new List<Mooring>();
            for (var arc = 0f; arc < planet.Frame.Circumference; arc += profile.Spacing)
                foreach (var quay in Beaches.Near(profile, arc, Quay))
                    if (Mooring.Beside(profile, quay, Berth, HalfShip) is { } mooring && moorings.All(known => Mathf.Abs(
                            ArcRange.SignedDelta(known.Arc, mooring.Arc, planet.Frame.Circumference)) > 0.01f))
                        moorings.Add(mooring);
            return moorings;
        }

        static IEnumerable<(Mooring From, Mooring To, Course Course)> Courses(PlanetModel planet)
        {
            var chart = new SeaChart(planet.BlockMap, planet.Biomes, planet.Frame);
            var moorings = Moorings(planet);
            for (int i = 0; i < moorings.Count; i++)
                for (int j = i + 1; j < moorings.Count; j++)
                    if (chart.Find(moorings[i], moorings[j]) is { } course)
                        yield return (moorings[i], moorings[j], course);
        }

        [Test]
        public void Ships_FollowTheRimAtBothEnds_AndKeepToTheWater([Values(1, 2, 3, 4)] int seed)
        {
            var planet = TestPlanets.Generate(seed);
            var courses = Courses(planet).ToList();
            Assert.IsNotEmpty(courses);
            foreach (var (from, to, course) in courses)
            {
                Assert.Less(Vector2.Distance(planet.Frame.Outward(from.Arc) * planet.Frame.Radius, course.At(0f)), 0.01f);
                Assert.Less(Vector2.Distance(planet.Frame.Outward(to.Arc) * planet.Frame.Radius, course.At(course.Length)), 0.01f);
                for (var sailed = 0f; sailed <= course.Length; sailed += 0.1f)
                    AssertSails(planet, course, sailed);
            }
        }

        static void AssertSails(PlanetModel planet, Course course, float sailed)
        {
            var place = course.At(sailed);
            if (sailed <= course.FirstApproach || sailed >= course.Length - course.SecondApproach)
                Assert.AreEqual(planet.Frame.Radius, place.magnitude, 0.01f, $"Off the rim after {sailed}");
            else if (place.magnitude < planet.Frame.Radius - planet.BlockMap.BlockSize)
                Assert.IsFalse(IsLand(planet, place), $"On land after {sailed}");
        }

        static bool IsLand(PlanetModel planet, Vector2 place) =>
            planet.BlockMap.TryGetBlock(place, out var x, out var y) && planet.Biomes.IsLand(planet.BlockMap[x, y]);

        [Test]
        public void HarborsFacingEachOther_StayOnTheRim()
        {
            var planet = TestPlanets.Generate();
            Assert.IsTrue(Courses(planet).Any(found => found.Course.StaysOnRim));
        }

        [Test]
        public void LandAllOverTheMiddle_LeavesNoWayAcross()
        {
            var planet = TestPlanets.Generate();
            var map = planet.BlockMap;
            for (int x = 0; x < map.Size; x++)
                for (int y = 0; y < map.Size; y++)
                    if (map.BlockCenter(x, y).magnitude < planet.Frame.Radius - 2f * map.BlockSize)
                        map[x, y] = 0;
            Assert.IsTrue(Courses(planet).All(found => found.Course.StaysOnRim));
        }

        [Test]
        public void TheWayBack_LiesOnTheSameCourse()
        {
            var course = new Course(new[] { Vector2.zero, Vector2.right * 3f, new Vector2(3f, 4f) });
            Assert.AreEqual(7f, course.Length, 1e-4f);
            Assert.AreEqual(course.At(course.Fold(2f)), course.At(course.Fold(12f)));
            Assert.AreEqual(new Vector2(3f, 1f), course.At(4f));
            Assert.AreEqual(Vector2.up, course.DirectionAt(5f));
            Assert.AreEqual(0f, course.FirstApproach + course.SecondApproach);
        }
    }
}
