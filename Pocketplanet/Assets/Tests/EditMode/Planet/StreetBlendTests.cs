using System.Linq;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class StreetBlendTests
    {
        const int Samples = 320;
        const float Circumference = 48;

        static byte[] Spread(params (float Arc, float Value)[] places) =>
            StreetBlend.Spread(places.Select(place => (place.Arc, place.Value, 1f)), Samples, Circumference);
        static byte At(byte[] street, float arc) => street[(int)(arc / Circumference * Samples)];

        [Test]
        public void EmptyPlanet_HasOrdinaryStreets() => Assert.IsTrue(Spread().All(sample => sample == StreetBlend.Ordinary));

        [Test]
        public void Street_LooksLikeTheBuildingsNextToIt()
        {
            var street = Spread((10, 0), (30, 1));
            Assert.Less(At(street, 10), 40);
            Assert.Greater(At(street, 30), 215);
            Assert.AreEqual(StreetBlend.Ordinary, At(street, 20));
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
            Assert.AreEqual(StreetBlend.Ordinary, At(Spread((10, 0), (12, 1)), 11), 12);

        [Test]
        public void LightPlace_GivesWayToAHeavyOne() =>
            Assert.Less(At(StreetBlend.Spread(new[] { (10f, 0f, 1f), (10f, 1f, .25f) }, Samples, Circumference), 10), 75);

        [TestCase(20)]
        [TestCase(45)]
        public void Bridge_GoesFromOneShoreToTheOther(float start)
        {
            var sea = new ArcRange(start, 6, Circumference);
            var street = Spread((start - .5f, 0), (ArcRange.Wrap(start + 6.5f, Circumference), 1));
            StreetBlend.Bridge(street, sea);
            byte before = At(street, start - .2f), after = At(street, ArcRange.Wrap(start + 6.2f, Circumference));
            Assert.Less(before, 60);
            Assert.Greater(after, 195);
            Assert.AreEqual((before + after) / 2f, At(street, ArcRange.Wrap(start + 3, Circumference)), 5);
            AssertRisesEvenly(street, start - .2f, start + 6.2f, (after - before) / (6 * Samples / Circumference));
        }

        // Every sample may differ from the one before it by its share of the way across, and by one for rounding.
        static void AssertRisesEvenly(byte[] street, float from, float to, float share)
        {
            int first = (int)(from / Circumference * Samples), last = (int)(to / Circumference * Samples);
            for (int i = first + 1; i <= last; i++)
                Assert.That(street[i % Samples] - street[(i - 1) % Samples], Is.InRange(0, share + 1), $"Sample {i - first}");
        }

        [Test]
        public void SmallChange_IsNoDifference()
        {
            byte[] before = { 100, 100 };
            Assert.IsFalse(StreetBlend.Differs(new byte[] { 104, 97 }, before, 6));
            Assert.IsTrue(StreetBlend.Differs(new byte[] { 100, 92 }, before, 6));
        }
    }
}
