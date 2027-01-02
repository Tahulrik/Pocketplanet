using System;
using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class SubsoilPatternTests
    {
        const int Size = 768;
        static readonly SubsoilPattern Pattern = SubsoilPattern.Generate(Size, 32);

        static int Count(Func<SubsoilTexel, bool> match, float from = 0f, float to = Size)
        {
            int count = 0;
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float depth = Pattern.DepthAt(x, y);
                    if (depth >= from && depth < to && match(Pattern[x, y]))
                        count++;
                }
            return count;
        }

        static int OpenLava(float doom, float from = 0f, float to = Size) =>
            Count(texel => texel.Lava > 0f && doom + texel.Lava - 1f > 0f, from, to);

        static int GrownCrystals(float joy) => Count(texel => texel.Crystal > 0f && joy + texel.Crystal - 1f > 0f);

        [Test]
        public void MiddlingMood_ShowsPlainEarth()
        {
            Assert.AreEqual(0, OpenLava(.04f));
            Assert.AreEqual(0, GrownCrystals(.04f));
        }

        [Test]
        public void WorseMood_OpensMoreLava()
        {
            Assert.Greater(OpenLava(.4f), 0);
            Assert.Greater(OpenLava(.7f), OpenLava(.4f));
            Assert.Greater(OpenLava(1f), OpenLava(.7f));
        }

        [Test]
        public void BetterMood_GrowsMoreCrystals()
        {
            Assert.Greater(GrownCrystals(.4f), 0);
            Assert.Greater(GrownCrystals(1f), GrownCrystals(.4f));
        }

        [Test]
        public void WorstMood_LeavesMostOfTheEarthWhole()
        {
            int shallow = Count(texel => texel.IsGround, 0f, 130f);
            Assert.Less(OpenLava(1f, 0f, 130f), shallow * .25f);
        }

        [Test]
        public void SameSeed_GivesTheSameGround() =>
            CollectionAssert.AreEqual(Pattern.Pack(), SubsoilPattern.Generate(Size, 32).Pack());
    }
}
