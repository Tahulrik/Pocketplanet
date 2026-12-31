using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class MoodSceneryTests
    {
        const float Rim = 48f;

        [TestCase(-1f, SkyState.Gloomy)]
        [TestCase(-0.3f, SkyState.Gloomy)]
        [TestCase(-0.29f, SkyState.Normal)]
        [TestCase(0f, SkyState.Normal)]
        [TestCase(0.29f, SkyState.Normal)]
        [TestCase(0.3f, SkyState.Happy)]
        [TestCase(1f, SkyState.Happy)]
        public void TheSkyHasOneStatePerMood(float mood, SkyState expected) =>
            Assert.AreEqual(expected, SkyStates.Next(SkyState.Normal, mood));

        [Test]
        public void ASmallDipDoesNotChangeTheSky()
        {
            Assert.AreEqual(SkyState.Happy, SkyStates.Next(SkyState.Happy, 0.27f));
            Assert.AreEqual(SkyState.Normal, SkyStates.Next(SkyState.Happy, 0.19f));
            Assert.AreEqual(SkyState.Gloomy, SkyStates.Next(SkyState.Gloomy, -0.27f));
            Assert.AreEqual(SkyState.Normal, SkyStates.Next(SkyState.Gloomy, -0.19f));
        }

        [Test]
        public void OnlyAFewHappyCloudsCarryRainbows_AndGloomyOnesAreDarkAndMany()
        {
            var gloomy = CloudLook.For(SkyState.Gloomy);
            var normal = CloudLook.For(SkyState.Normal);
            var happy = CloudLook.For(SkyState.Happy);
            Assert.That(happy.RainbowChance, Is.InRange(0.01f, 0.15f));
            Assert.AreEqual(0f, normal.RainbowChance);
            Assert.AreEqual(0f, gloomy.RainbowChance);
            Assert.Less(gloomy.Dry.grayscale, normal.Raining.grayscale);
            Assert.Greater(gloomy.ExtraFormations, normal.ExtraFormations);
            Assert.Less(gloomy.SpawnDelay, normal.SpawnDelay);
        }

        [Test]
        public void FlowersSpreadFromTheBuildingsUntilTheyMeet()
        {
            Assert.AreEqual(0f, FlowerField.Bloom(0f, 0.05f, Rim), "Too early");
            Assert.AreEqual(0f, FlowerField.Bloom(0.2f, FlowerField.FirstMood, Rim), "They start from nothing");
            Assert.AreEqual(1f, FlowerField.Bloom(0.5f, 0.2f, Rim), "Beside a building");
            Assert.AreEqual(0f, FlowerField.Bloom(10f, FlowerField.FirstMood, Rim), "Far away");
            Assert.AreEqual(1f, FlowerField.Bloom(Rim / 2f, 1f, Rim), 1e-4f, "The far side");
            Assert.GreaterOrEqual(FlowerField.Bloom(8f, 0.6f, Rim), FlowerField.Bloom(8f, 0.4f, Rim));
        }
    }
}
