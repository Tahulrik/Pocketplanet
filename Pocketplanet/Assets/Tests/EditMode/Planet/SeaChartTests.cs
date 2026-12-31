using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class SeaChartTests
    {
        static readonly BiomeTable Biomes = new BiomeTable(DefaultBiomes.Create());

        // The first row is the top one. D is deep water, s shallow water, L land and a dot is outside the planet.
        static BlockMap Map(params string[] rows)
        {
            var map = new BlockMap(rows.Length, 1f);
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows.Length; x++)
                {
                    var block = rows[rows.Length - 1 - y][x];
                    if (block != '.')
                        map[x, y] = block == 'D' ? Biomes.DeepWater : block == 's' ? Biomes.ShallowWater : (byte)LandBiome();
                }
            return map;
        }

        static int LandBiome()
        {
            byte index = 0;
            while (!Biomes.IsLand(index))
                index++;
            return index;
        }

        static Course Find(BlockMap map, int fromX, int fromY, int toX, int toY) =>
            new SeaChart(map, Biomes).Find(map.BlockCenter(fromX, fromY), map.BlockCenter(toX, toY));

        [Test]
        public void AShip_SailsAroundLand()
        {
            var map = Map("DDDDD", "DLLLD", "DLLLD", "DLLLD", "DLLLD");
            var course = Find(map, 0, 0, 4, 0);
            Assert.Greater(course.Length, 9f);
            for (float sailed = 0f; sailed <= course.Length; sailed += 0.1f)
            {
                Assert.IsTrue(map.TryGetBlock(course.At(sailed), out var x, out var y));
                Assert.IsFalse(Biomes.IsLand(map[x, y]), $"On land after {sailed}");
            }
        }

        [Test]
        public void LandAllTheWayAcross_LeavesNoCourse() =>
            Assert.IsNull(Find(Map("DDLDD", "DDLDD", "DDLDD", "DDLDD", "DDLDD"), 0, 2, 4, 2));

        [Test]
        public void DeepWater_IsPreferred()
        {
            var course = Find(Map("DDDDD", "DsssD", "DsssD", "DsssD", "DDDDD"), 0, 3, 4, 3);
            Assert.Greater(Mathf.Abs(course.At(course.Length / 2f).y), 1.5f);
        }

        [Test]
        public void AQuayInAnEmptyCorner_UsesTheWaterBesideIt()
        {
            var course = Find(Map(".DDDD", "DDDDD", "DDDDD", "DDDDD", "DDDDD"), 0, 4, 4, 0);
            Assert.IsNotNull(course);
            Assert.AreEqual(-2f, course.At(0f).x, 1e-4f);
        }

        [Test]
        public void TheWayBack_LiesOnTheSameCourse()
        {
            var course = new Course(new[] { Vector2.zero, Vector2.right * 3f, new Vector2(3f, 4f) });
            Assert.AreEqual(7f, course.Length, 1e-4f);
            Assert.AreEqual(course.At(course.Fold(2f)), course.At(course.Fold(12f)));
            Assert.AreEqual(new Vector2(3f, 1f), course.At(4f));
            Assert.AreEqual(Vector2.up, course.DirectionAt(5f));
        }
    }
}
