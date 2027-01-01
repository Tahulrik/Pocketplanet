using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class SiloSlotsTests
    {
        [Test]
        public void ANewSiloHoldsNothing()
        {
            var slots = new SiloSlots();
            Assert.IsTrue(slots.HasRoom);
            Assert.IsEmpty(slots.Parts);
            Assert.AreEqual(-1, slots.Next(SiloPart.Missiles));
        }

        [Test]
        public void TheSecondSlotNeedsTheCoreUpgrade()
        {
            var slots = new SiloSlots();
            Assert.IsTrue(slots.TryAdd(SiloPart.Missiles));
            Assert.IsFalse(slots.HasRoom);
            Assert.IsTrue(slots.CanStillGrow);
            Assert.IsFalse(slots.TryAdd(SiloPart.Missiles));
            Assert.IsTrue(slots.TryExpand());
            Assert.IsTrue(slots.TryAdd(SiloPart.Missiles));
            Assert.IsFalse(slots.HasRoom);
            Assert.IsTrue(slots.CanStillGrow);
        }

        [Test]
        public void TheThirdSlotIsTheLast()
        {
            var slots = Expanded();
            Assert.IsTrue(slots.TryExpand());
            Assert.IsFalse(slots.TryExpand());
            Assert.AreEqual(3, slots.Bays);
            for (int i = 0; i < 3; i++)
                Assert.IsTrue(slots.TryAdd(SiloPart.Missiles));
            Assert.IsFalse(slots.TryAdd(SiloPart.Missiles));
            Assert.IsFalse(slots.CanStillGrow);
            Assert.AreEqual(0, slots.Next(SiloPart.Missiles, 2));
        }

        static SiloSlots Expanded()
        {
            var slots = new SiloSlots();
            slots.TryExpand();
            return slots;
        }

        [Test]
        public void PartsFillInOrder_AndAThirdIsRefused()
        {
            var slots = Expanded();
            Assert.IsTrue(slots.TryAdd(SiloPart.RocketPad));
            Assert.IsTrue(slots.HasRoom);
            Assert.IsTrue(slots.TryAdd(SiloPart.Missiles));
            Assert.IsFalse(slots.HasRoom);
            Assert.IsFalse(slots.TryAdd(SiloPart.Missiles));
            CollectionAssert.AreEqual(new[] { SiloPart.RocketPad, SiloPart.Missiles }, slots.Parts);
        }

        [TestCase(SiloPart.Missiles)]
        [TestCase(SiloPart.RocketPad)]
        public void BothSlotsMayHoldTheSamePart_AndTakeTurns(SiloPart part)
        {
            var slots = Expanded();
            slots.TryAdd(part);
            slots.TryAdd(part);
            Assert.AreEqual(2, slots.Count(part));
            int first = slots.Next(part);
            Assert.AreEqual(0, first);
            Assert.AreEqual(1, slots.Next(part, first));
            Assert.AreEqual(0, slots.Next(part, 1));
        }

        [Test]
        public void InAMixedSilo_TheSameSlotKeepsItsTurn()
        {
            var slots = Expanded();
            slots.TryAdd(SiloPart.RocketPad);
            slots.TryAdd(SiloPart.Missiles);
            Assert.AreEqual(1, slots.Next(SiloPart.Missiles));
            Assert.AreEqual(1, slots.Next(SiloPart.Missiles, 1));
        }

        [Test]
        public void OnlyARocketPadBecomesASpaceplanePad()
        {
            var silo = new SiloSlots();
            silo.TryExpand();
            silo.TryAdd(SiloPart.Missiles);
            silo.TryAdd(SiloPart.RocketPad);
            Assert.IsFalse(silo.TryReplace(0, SiloPart.SpaceplanePad));
            Assert.IsTrue(silo.TryReplace(1, SiloPart.SpaceplanePad));
            Assert.IsFalse(silo.TryReplace(1, SiloPart.SpaceplanePad));
            Assert.IsFalse(silo.TryReplace(2, SiloPart.SpaceplanePad));
            Assert.IsFalse(silo.Has(SiloPart.RocketPad));
            Assert.AreEqual(-1, new RocketYard(silo).FreePad);
        }
    }
}
