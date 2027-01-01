using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class SurfaceCrackMapTests
    {
        const int Size = 256;
        static readonly SubsoilPattern Below = SubsoilPattern.Generate(Size, 32);

        [Test]
        public void CracksOnLand_LieAboveThoseUnderground_AndOpenLater()
        {
            var map = SurfaceCrackMap.Trace(Below, 7f, _ => true);
            int cracked = 0;
            for (int i = 0; i < map.Length; i++)
            {
                if (map[i] == 0)
                    continue;
                cracked++;
                Assert.Less(map[i] / 255f, Below[i % Size, i / Size].Lava);
            }
            Assert.Greater(cracked, 0);
        }

        [Test]
        public void Cracks_StayNearTheRim()
        {
            var map = SurfaceCrackMap.Trace(Below, 7f, _ => true);
            for (int i = 0; i < map.Length; i++)
                if (Below.DepthAt(i % Size + 0.5f, i / Size + 0.5f) / Below.Radius * 7f > 2f)
                    Assert.AreEqual(0, map[i]);
        }

        [Test]
        public void Sea_StaysWhole()
        {
            var map = SurfaceCrackMap.Trace(Below, 7f, position => position.x < 0f);
            for (int i = 0; i < map.Length; i++)
                if (i % Size >= Size / 2)
                    Assert.AreEqual(0, map[i]);
        }

        [Test]
        public void Plants_WitherBeforeTheyChar()
        {
            Assert.AreEqual(0f, Withering.Dryness(0f));
            Assert.AreEqual(0f, Withering.Dryness(1f));
            Assert.AreEqual(1f, Withering.Dryness(-.4f), 1e-4f);
            Assert.AreEqual(0f, Withering.Charring(-.55f), 1e-4f);
            Assert.AreEqual(1f, Withering.Charring(-1f), 1e-4f);
        }
    }
}
