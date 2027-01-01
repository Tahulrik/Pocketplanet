using System.Linq;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class WealthAlongStreetTests
    {
        const int Samples = 320;
        const float Circumference = 48;

        static byte[] Spread(params (float Arc, float Wealth)[] places) => WealthAlongStreet.Spread(places, Samples, Circumference);
        static byte At(byte[] street, float arc) => street[(int)(arc / Circumference * Samples)];

        [Test]
        public void EmptyPlanet_HasOrdinaryStreets() => Assert.IsTrue(Spread().All(sample => sample == WealthAlongStreet.Ordinary));

        [Test]
        public void Street_LooksLikeTheBuildingsNextToIt()
        {
            var street = Spread((10, 0), (30, 1));
            Assert.Less(At(street, 10), 40);
            Assert.Greater(At(street, 30), 215);
            Assert.AreEqual(WealthAlongStreet.Ordinary, At(street, 20));
        }

        [Test]
        public void BuildingAtTheSeam_ReachesBothSides()
        {
            var street = Spread((.1f, 1));
            Assert.Greater(At(street, 1), 180);
            Assert.Greater(At(street, 47), 180);
        }

        [Test]
        public void RichBesidePoor_MeetInTheMiddle() =>
            Assert.AreEqual(WealthAlongStreet.Ordinary, At(Spread((10, 0), (12, 1)), 11), 12);
    }
}
