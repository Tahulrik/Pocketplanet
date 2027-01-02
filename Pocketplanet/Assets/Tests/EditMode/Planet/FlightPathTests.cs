using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class FlightPathTests
    {
        static readonly PlanetFrame Frame = new PlanetFrame(Vector2.zero, 48f / (2f * Mathf.PI));

        const float Stand = 0.02f;

        static Course Fly(float from, float to) =>
            FlightPath.Between(Frame, new PlanetCoord(from, Stand), new PlanetCoord(to, Stand));

        [TestCase(46f, 6f)]
        [TestCase(10f, 30f)]
        [TestCase(3f, 7f)]
        public void APlane_NeverCrossesThePlanetAndTakesTheShortWay(float from, float to)
        {
            var course = Fly(from, to);
            Assert.AreEqual(from, Frame.ToCoord(course.At(0f)).Arc, 1e-3f);
            Assert.AreEqual(to, Frame.ToCoord(course.At(course.Length)).Arc, 1e-3f);
            for (float flown = 0f; flown <= course.Length; flown += 0.2f)
                Assert.Greater(Frame.ToCoord(course.At(flown)).Height, 0f);
            Assert.AreEqual(Stand, Frame.ToCoord(course.At(0f)).Height, 1e-3f);
            Assert.AreEqual(Stand, Frame.ToCoord(course.At(course.Length)).Height, 1e-3f);
            Assert.Less(course.Length, 1.5f * ArcRange.Distance(from, to, Frame.Circumference));
        }

        [Test]
        public void LongFlights_GoHigherThanShortOnes() =>
            Assert.Greater(Height(Fly(0f, 16f)), Height(Fly(0f, 4f)));

        static float Height(Course course) => Frame.ToCoord(course.At(course.Length / 2f)).Height;
    }
}
