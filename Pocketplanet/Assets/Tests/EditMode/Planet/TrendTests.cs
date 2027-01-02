using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class TrendTests
    {
        static TrendDirection After(params (float Time, float Value)[] samples)
        {
            var trend = new Trend(seconds: 10f, threshold: 1f);
            foreach (var (time, value) in samples)
                trend.Add(time, value);
            return trend.Direction;
        }

        [Test]
        public void OneSample_IsSteady() => Assert.AreEqual(TrendDirection.Steady, After((0f, 50f)));

        [Test]
        public void Growth_IsRising() => Assert.AreEqual(TrendDirection.Rising, After((0f, 50f), (5f, 51f)));

        [Test]
        public void Loss_IsFalling() => Assert.AreEqual(TrendDirection.Falling, After((0f, 50f), (5f, 49f)));

        [Test]
        public void SmallChanges_AreSteady() => Assert.AreEqual(TrendDirection.Steady, After((0f, 50f), (5f, 50.9f), (9f, 49.1f)));

        [Test]
        public void SlowChange_AddsUpOverTheWindow() =>
            Assert.AreEqual(TrendDirection.Rising, After((0f, 50f), (4f, 50.5f), (8f, 51f)));

        [Test]
        public void OldChange_IsForgotten() =>
            Assert.AreEqual(TrendDirection.Steady, After((0f, 50f), (5f, 60f), (16f, 60f)));
    }
}
