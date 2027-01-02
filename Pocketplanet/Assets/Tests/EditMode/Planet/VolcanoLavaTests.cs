using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class VolcanoLavaTests
    {
        static readonly VolcanoLava Volcano = VolcanoLava.Generate(7);

        static int LowestLava(float eruption)
        {
            int lowest = -1;
            for (int row = 0; row < VolcanoLava.Rows; row++)
                for (int column = 0; column < VolcanoLava.Columns; column++)
                    if (Volcano.LavaAt(column, row) > 0f && eruption + Volcano.LavaAt(column, row) > 1f)
                        lowest = row;
            return lowest;
        }

        [Test]
        public void BeforeTheEruption_ThereIsNoLava() => Assert.AreEqual(-1, LowestLava(0f));

        [Test]
        public void StrongerEruption_RunsFurtherDown()
        {
            Assert.AreEqual(VolcanoLava.CraterDepth, LowestLava(.04f));
            Assert.Greater(LowestLava(.6f), LowestLava(.04f));
            Assert.Greater(LowestLava(1f), LowestLava(.6f));
        }

        [Test]
        public void Crater_OpensAboveTheLava()
        {
            int middle = VolcanoLava.Columns / 2;
            Assert.Greater(Volcano.OpeningAt(middle, 0), 0f);
            Assert.AreEqual(0f, Volcano.OpeningAt(middle, VolcanoLava.CraterDepth));
            Assert.Greater(Volcano.LavaAt(middle, VolcanoLava.CraterDepth), 0f);
        }
    }
}
