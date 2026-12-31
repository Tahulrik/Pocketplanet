using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class RocketYardTests
    {
        [Test]
        public void WithoutAPad_NothingIsBuilt()
        {
            var yard = YardWith(SiloPart.Missiles, SiloPart.Missiles);
            Assert.IsFalse(yard.HasFreePad);
            Assert.IsFalse(yard.TryStart(out _));
        }

        [Test]
        public void ARocketTakesTwentySeconds_AndOnlyThenCanBeTaken()
        {
            var yard = YardWith(SiloPart.Missiles, SiloPart.RocketPad);
            Assert.IsTrue(yard.TryStart(out int slot));
            Assert.AreEqual(1, slot);
            Assert.IsFalse(yard.Advance(19f));
            Assert.IsFalse(yard.TryTake(out _));
            Assert.IsTrue(yard.Advance(1.01f));
            Assert.IsFalse(yard.Advance(1f), "Finished only once");
            Assert.IsTrue(yard.TryTake(out slot));
            Assert.AreEqual(1, slot);
            Assert.IsFalse(yard.TryTake(out _));
        }

        [Test]
        public void EachPadHoldsOneRocket_AndBothBuildAtOnce()
        {
            var yard = YardWith(SiloPart.RocketPad, SiloPart.RocketPad);
            Assert.IsTrue(yard.TryStart(out _));
            yard.Advance(10f);
            Assert.IsTrue(yard.TryStart(out int second));
            Assert.AreEqual(1, second);
            Assert.IsFalse(yard.TryStart(out _));
            Assert.AreEqual(.5f, yard.FurthestUnfinished.Value, .001f);
            yard.Advance(10.01f);
            Assert.IsTrue(yard.HasFinished);
            Assert.AreEqual(.5f, yard.FurthestUnfinished.Value, .001f);
            yard.Advance(10f);
            Assert.IsNull(yard.FurthestUnfinished);
        }

        [Test]
        public void ATakenRocketFreesItsOwnPad()
        {
            var yard = YardWith(SiloPart.RocketPad, SiloPart.RocketPad);
            yard.TryStart(out _);
            yard.TryStart(out _);
            yard.Advance(RocketYard.BuildSeconds);
            Assert.IsTrue(yard.TryTake(out int taken));
            Assert.AreEqual(0, taken);
            Assert.IsTrue(yard.HasFinished, "The other one stays");
            Assert.IsTrue(yard.TryStart(out int slot));
            Assert.AreEqual(0, slot);
        }

        static RocketYard YardWith(params SiloPart[] parts)
        {
            var slots = new SiloSlots();
            slots.TryExpand();
            foreach (var part in parts)
                slots.TryAdd(part);
            return new RocketYard(slots);
        }
    }
}
