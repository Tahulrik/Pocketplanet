using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class EngineTroubleTests
    {
        [Test]
        public void ItLimps_ForAsLongAsItFlies()
        {
            var flying = new EngineTrouble();
            flying.Tick(true, 100f);
            Assert.AreEqual(EngineTrouble.LimpingPace, flying.Pace(true));
            Assert.IsFalse(flying.IsRepaired);
        }

        [Test]
        public void AtTheAirport_EveryoneGetsOff_BeforeTheTimerStops()
        {
            var landed = new EngineTrouble();
            Assert.AreEqual(1f, landed.Pace(false));
            landed.Tick(false, EngineTrouble.SecondsToGetOff);
            Assert.AreEqual(0f, landed.Pace(false));
            landed.Tick(false, EngineTrouble.RepairSeconds);
            Assert.IsTrue(landed.IsRepaired);
            Assert.AreEqual(1f, landed.Pace(false));
        }

        [Test]
        public void ItNeverHangsInTheAir_WhenTheAirportIsDemolishedDuringTheRepair()
        {
            var trouble = new EngineTrouble();
            trouble.Tick(false, EngineTrouble.SecondsToGetOff + 1f);
            Assert.Greater(trouble.Pace(true), 0f);
        }
    }
}
