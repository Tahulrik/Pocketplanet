using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class WindTests
    {
        [Test]
        public void LeanStaysWithinItsRangeAndMostlyPointsDownwind()
        {
            float sum = 0f;
            const int samples = 2000;
            for (int i = 0; i < samples; i++)
            {
                var lean = Wind.Lean(i * 0.37f, i * 0.11f);
                Assert.That(lean, Is.InRange(-0.101f, 1.001f));
                sum += lean;
            }
            Assert.Greater(sum / samples, 0.15f);
        }

        [Test]
        public void NeighboursMoveAlmostTogether()
        {
            for (int i = 0; i < 200; i++)
                Assert.AreEqual(Wind.Lean(5f, i * 0.1f), Wind.Lean(5.05f, i * 0.1f), 0.08f);
        }

        [Test]
        public void TallTreesBendMoreThanBushes()
        {
            Assert.Greater(Wind.FlexDegrees(new Vector2(0.2f, 0.56f)), Wind.FlexDegrees(new Vector2(0.26f, 0.16f)));
            Assert.AreEqual(0f, Wind.FlexDegrees(Vector2.zero));
        }
    }
}
