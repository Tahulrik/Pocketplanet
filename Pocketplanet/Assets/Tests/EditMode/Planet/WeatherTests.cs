using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class WeatherTests
    {
        [Test]
        public void CloudShape_NoGroupChance_IsSinglePuff()
        {
            var settings = new CloudShapeSettings { GroupChance = 0f };
            var shape = CloudShape.Create(new System.Random(1), settings);
            Assert.AreEqual(1, shape.Puffs.Count);
            Assert.AreEqual(0f, shape.Puffs[0].Offset.x, 1e-4f);
        }

        [Test]
        public void CloudShape_AlwaysGroup_SizeWithinRange()
        {
            var settings = new CloudShapeSettings { GroupChance = 1f, MinGroupSize = 2, MaxGroupSize = 5 };
            var rng = new System.Random(3);
            for (int i = 0; i < 50; i++)
            {
                var count = CloudShape.Create(rng, settings).Puffs.Count;
                Assert.That(count, Is.InRange(2, 5));
            }
        }

        [Test]
        public void CloudShape_Group_IsCenteredAndWiderThanOnePuff()
        {
            var settings = new CloudShapeSettings { GroupChance = 1f, MinGroupSize = 4, MaxGroupSize = 4 };
            var shape = CloudShape.Create(new System.Random(5), settings);
            var halfWidths = shape.Puffs.Select(p => settings.PuffWidth * p.Scale / 2f).ToArray();
            var left = shape.Puffs.Select((p, i) => p.Offset.x - halfWidths[i]).Min();
            var right = shape.Puffs.Select((p, i) => p.Offset.x + halfWidths[i]).Max();
            Assert.AreEqual(0f, (left + right) / 2f, 1e-3f);
            Assert.AreEqual(right - left, shape.Width, 1e-3f);
            Assert.Greater(shape.Width, halfWidths.Max() * 2f);
        }

        [Test]
        public void CloudShape_CrownsAreProportionalToWidth()
        {
            var settings = new CloudShapeSettings { GroupChance = 1f };
            var rng = new System.Random(8);
            for (int i = 0; i < 30; i++)
                Assert.IsTrue(CloudShape.Create(rng, settings).Puffs.All(p => p.Crown >= .26f && p.Crown <= .43f));
        }

        [TestCase(0f)]
        [TestCase(13f)]
        public void WideCloud_FollowsAltitudeAcrossItsFullWidth(float arc)
        {
            var frame = new PlanetFrame(new Vector2(3, -4), 7.6f);
            var shape = CloudShape.Create(new System.Random(33), new CloudShapeSettings
            {
                MinScale = 2.5f, MaxScale = 2.5f, GroupChance = 1, MinGroupSize = 5, MaxGroupSize = 5
            });
            var cloud = new GameObject().AddComponent<CloudFormation>();
            try
            {
                cloud.Begin(frame, shape, new CloudFlight(arc, 3f, 0, 60f, 4f, 10f), Color.white, 30);
                var mesh = cloud.GetComponentInChildren<MeshFilter>().sharedMesh;
                Assert.Greater(mesh.bounds.size.x, shape.Width * .9f);
                var baseRadius = frame.Radius + cloud.Height + cloud.Bottom;
                var bottom = mesh.vertices.Where(v =>
                    Mathf.Abs(Vector2.Distance(cloud.transform.TransformPoint(v), frame.Center) - baseRadius) < .001f);
                Assert.IsTrue(bottom.Any(v => v.x < -shape.Width * .4f));
                Assert.IsTrue(bottom.Any(v => v.x > shape.Width * .4f));
                Assert.IsTrue(bottom.Any(v => Mathf.Abs(v.x) < shape.Width * .1f));
            }
            finally
            {
                Object.DestroyImmediate(cloud.gameObject);
            }
        }

        [TestCase(0f, 0f)]
        [TestCase(2f, 0.5f)]
        [TestCase(30f, 1f)]
        [TestCase(58f, 0.5f)]
        [TestCase(60f, 0f)]
        public void CloudGrowth_SinglePuff_GrowsInAndOut(float age, float expected)
        {
            Assert.AreEqual(expected, CloudGrowth.PuffProgress(age, 60f, 4f, 0, 1), 1e-4f);
        }

        [Test]
        public void CloudGrowth_PuffsGrowInOneAfterAnother()
        {
            var first = CloudGrowth.PuffProgress(1f, 60f, 4f, 0, 3);
            var middle = CloudGrowth.PuffProgress(1f, 60f, 4f, 1, 3);
            var last = CloudGrowth.PuffProgress(1f, 60f, 4f, 2, 3);
            Assert.Greater(first, middle);
            Assert.Greater(middle, last);
        }

        [Test]
        public void CloudGrowth_LastPuffShrinksOutFirst()
        {
            var first = CloudGrowth.PuffProgress(59f, 60f, 4f, 0, 3);
            var last = CloudGrowth.PuffProgress(59f, 60f, 4f, 2, 3);
            Assert.Greater(first, last);
        }

        [Test]
        public void CloudGrowth_AllPuffsFullyGrownAfterGrowTime()
        {
            for (int i = 0; i < 4; i++)
                Assert.AreEqual(1f, CloudGrowth.PuffProgress(4f, 60f, 4f, i, 4), 1e-4f);
        }

        [Test]
        public void CloudGrowth_ShortLife_StillPeaksAtOne()
        {
            Assert.AreEqual(1f, CloudGrowth.PuffProgress(2f, 4f, 5f, 0, 1), 1e-4f);
        }

        [Test]
        public void CloudGrowth_PopScale_StartsAtZeroOvershootsAndSettles()
        {
            Assert.AreEqual(0f, CloudGrowth.PopScale(0f), 1e-4f);
            Assert.Greater(CloudGrowth.PopScale(0.8f), 1f);
            Assert.AreEqual(1f, CloudGrowth.PopScale(1f), 1e-4f);
        }
    }
}
