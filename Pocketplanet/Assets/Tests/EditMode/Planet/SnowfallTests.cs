using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class SnowfallTests
    {
        const float Spacing = 0.125f;
        static readonly BiomeTable Biomes = new BiomeTable(DefaultBiomes.Create());

        // S is snow, G is grassland and ~ is sea; every letter is two units of the rim.
        static SurfaceProfile Rim(string rim) => new SurfaceProfile(
            rim.SelectMany(letter => Enumerable.Repeat(Sample(letter), Mathf.RoundToInt(2f / Spacing))).ToArray(), Spacing);

        static SurfaceSample Sample(char letter) => letter == '~'
            ? new SurfaceSample(TerrainKind.Water, Biomes.DeepWater, false)
            : new SurfaceSample(TerrainKind.Land, Biome(letter == 'S' ? "Snow" : "Grassland"), false);

        static byte Biome(string id)
        {
            for (byte i = 0; i < Biomes.Count; i++)
                if (Biomes[i].Id == id)
                    return i;
            throw new System.ArgumentException(id);
        }

        [Test]
        public void OverSnow_OnlySnowFalls_RightUpToTheEdge()
        {
            var air = new ColdAir(Rim("GGSSSGG"), Biomes);
            for (float arc = 4.1f; arc < 10f; arc += 0.2f)
                Assert.AreEqual(1f, air.At(arc), 1e-4f, $"arc {arc}");
        }

        [Test]
        public void OutsideTheSnow_ItTurnsToRainStepByStep()
        {
            var air = new ColdAir(Rim("GGSSSGG"), Biomes);
            Assert.That(air.At(10.06f), Is.InRange(0.5f, 0.99f));
            Assert.That(air.At(10.3f), Is.InRange(0.01f, air.At(10.06f) - 0.01f));
            Assert.AreEqual(0f, air.At(10f + ColdAir.Reach + Spacing), 1e-4f);
        }

        [Test]
        public void SnowAcrossArcZero_ChillsBothSides()
        {
            var air = new ColdAir(Rim("SGGGGGS"), Biomes);
            Assert.AreEqual(1f, air.At(0.1f), 1e-4f);
            Assert.AreEqual(1f, air.At(13.9f), 1e-4f);
            Assert.AreEqual(air.At(2.2f), air.At(11.8f), 1e-4f);
        }

        [Test]
        public void WithoutSnow_ItOnlyRains()
        {
            var air = new ColdAir(Rim("GG~~GG"), Biomes);
            for (float arc = 0.1f; arc < 12f; arc += 0.5f)
                Assert.AreEqual(0f, air.At(arc));
        }

        [TestCase(12f, 0f)]
        [TestCase(32f, 1f)]
        public void AShower_IsSnowOverSnowAndRainOverGrass(float arc, float wetness) =>
            Assert.AreEqual(wetness, WetnessAt(arc), 1e-4f);

        [Test]
        public void AShowerAboveTheEdge_IsPartSnowAndPartRain() =>
            Assert.That(WetnessAt(20.7f), Is.InRange(0.2f, 0.8f));

        [TestCase(12f, 32f, 1f)]
        [TestCase(32f, 12f, 0f)]
        public void WhatIsInTheAir_ChangesAtOnce_WhenTheCloudCrossesTheEdge(float from, float to, float wetness) =>
            Assert.AreEqual(wetness, WetnessAt(from, to), 0.25f);

        static float WetnessAt(float arc, float? thenTo = null)
        {
            var profile = Rim("SSSSSSSSSSGGGGGGGGGG");
            var frame = new PlanetFrame(new Vector2(3, -4), profile.Circumference / (2f * Mathf.PI));
            var cloud = new GameObject();
            try
            {
                cloud.transform.SetPositionAndRotation(frame.ToWorld(new PlanetCoord(arc, 3f)), frame.UprightRotation(arc));
                var shower = cloud.AddComponent<RainShower>();
                shower.Begin(frame, new ColdAir(profile, Biomes), 3f, 0f, 4f, 72, 4.5f, Color.blue, new Vector2(.02f, .16f), 1);
                if (thenTo is { } next)
                {
                    cloud.transform.SetPositionAndRotation(frame.ToWorld(new PlanetCoord(next, 3f)), frame.UprightRotation(next));
                    shower.Advance(0.01f);
                }
                return shower.Wetness;
            }
            finally
            {
                Object.DestroyImmediate(cloud);
            }
        }
    }
}
