using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class FlightPathTests
    {
        static readonly PlanetFrame Frame = new PlanetFrame(Vector2.zero, 48f / (2f * Mathf.PI));

        [TestCase(46f, 6f)]
        [TestCase(10f, 30f)]
        [TestCase(3f, 7f)]
        public void APlane_StaysOverTheRimAndTakesTheShortWay(float from, float to)
        {
            var course = FlightPath.Between(Frame, from, to);
            Assert.AreEqual(from, Frame.ToCoord(course.At(0f)).Arc, 1e-3f);
            Assert.AreEqual(to, Frame.ToCoord(course.At(course.Length)).Arc, 1e-3f);
            for (float flown = 0f; flown <= course.Length; flown += 0.2f)
                Assert.Greater(Frame.ToCoord(course.At(flown)).Height, 0.5f);
            Assert.Less(course.Length, 1.5f * ArcRange.Distance(from, to, Frame.Circumference));
        }

        [Test]
        public void LongFlights_GoHigherThanShortOnes() =>
            Assert.Greater(Height(FlightPath.Between(Frame, 0f, 16f)), Height(FlightPath.Between(Frame, 0f, 4f)));

        static float Height(Course course) => Frame.ToCoord(course.At(course.Length / 2f)).Height;
    }
}
