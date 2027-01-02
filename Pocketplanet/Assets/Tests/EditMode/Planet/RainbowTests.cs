using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class RainbowTests
    {
        static readonly PlanetFrame Frame = new PlanetFrame(new Vector2(3, -4), 7.6f);

        [TestCase(0f, 1f)]
        [TestCase(50f, 1f)]
        [TestCase(310f, 1f)]
        [TestCase(90f, 0f)]
        [TestCase(180f, 0f)]
        [TestCase(270f, 0f)]
        public void RainbowsOnlyShowByDay(float hour, float light) =>
            Assert.AreEqual(light, Rainbow.LightAtHour(hour), 1e-4f);

        [Test]
        public void ARainbowFadesInStaysAndFadesOut()
        {
            Assert.AreEqual(0f, Rainbow.Fade(0f, 30f));
            Assert.That(Rainbow.Fade(2f, 30f), Is.InRange(0.1f, 0.9f));
            Assert.AreEqual(1f, Rainbow.Fade(15f, 30f));
            Assert.That(Rainbow.Fade(28f, 30f), Is.InRange(0.1f, 0.9f));
            Assert.AreEqual(0f, Rainbow.Fade(30f, 30f));
        }

        [TestCase(3f)]
        [TestCase(4.2f)]
        public void BothFeetEndBelowTheGround_AndTheTopIsInTheSky(float radius)
        {
            var heights = HeightsOfAFullRainbow(radius);
            Assert.Less(heights.First(), 0f);
            Assert.Less(heights.Last(), 0f);
            Assert.Greater(heights.Max(), radius * 0.7f);
        }

        static float[] HeightsOfAFullRainbow(float radius)
        {
            var sky = new GameObject("Sky");
            try
            {
                var path = new RainbowPath(5f, 0f, radius, 30f);
                var rainbow = Rainbow.Show(sky.transform, Frame, path, _ => 1f, Rainbow.FadeInSeconds);
                return rainbow.GetComponentInChildren<MeshFilter>().sharedMesh.vertices
                    .Select(vertex => Frame.ToCoord(rainbow.transform.TransformPoint(vertex)).Height).ToArray();
            }
            finally
            {
                Object.DestroyImmediate(sky);
            }
        }
    }
}
