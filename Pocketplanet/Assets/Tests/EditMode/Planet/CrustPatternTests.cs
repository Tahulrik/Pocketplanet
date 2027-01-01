using System;
using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class CrustPatternTests
    {
        const int Size = 256;
        const float Radius = 7.6f;
        static readonly CrustPattern Pattern = Generate();

        static CrustPattern Generate() =>
            CrustPattern.Generate(Size, Radius, position => position.x < 3f ? CrustGround.Land : CrustGround.Sea, 51);

        static int Count(Func<CrustTexel, bool> match)
        {
            int count = 0;
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    if (match(Pattern[x, y]))
                        count++;
            return count;
        }

        static int Land => Count(texel => texel.Ground == CrustGround.Land);

        static int OpenLava(float doom) =>
            Count(texel => texel.Ground == CrustGround.Land && texel.Lava > 0f && doom + texel.Lava - 1f > 0f);

        [Test]
        public void SlightlyBadMood_LeavesTheGroundWhole() => Assert.AreEqual(0, OpenLava(.2f));

        [Test]
        public void WorseMood_OpensMoreLava()
        {
            Assert.Greater(OpenLava(.5f), 0);
            Assert.Greater(OpenLava(.75f), OpenLava(.5f));
            Assert.Greater(OpenLava(1f), OpenLava(.75f));
        }

        [Test]
        public void WorstMood_LeavesMoreRockThanLava()
        {
            Assert.Greater(OpenLava(1f), Land * .1f);
            Assert.Less(OpenLava(1f), Land * .5f);
        }

        [Test]
        public void Pools_LieOnLand()
        {
            Assert.IsNotEmpty(Pattern.Pools);
            foreach (var pool in Pattern.Pools)
                Assert.Less(pool.Center.x, 3f);
        }

        [Test]
        public void CornersOutsideThePlanet_StayEmpty() => Assert.AreEqual(CrustGround.None, Pattern[0, 0].Ground);

        [Test]
        public void SameSeed_GivesTheSameCrust() => CollectionAssert.AreEqual(Pattern.Pack(), Generate().Pack());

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
