using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class MissileStockTests
    {
        SiloSlots slots;
        MissileStock stock;

        [SetUp]
        public void EmptySilo()
        {
            slots = new SiloSlots();
            slots.TryExpand();
            stock = new MissileStock(slots);
        }

        [Test]
        public void WithoutALauncher_ThereIsNothingToTakeOrRefill()
        {
            stock.Refill();
            Assert.AreEqual(0, stock.Capacity);
            Assert.IsFalse(stock.TryTake());
        }

        [Test]
        public void EachLauncherComesWithFourMissiles_AndNeverMakesMore()
        {
            AddLauncher();
            for (int i = 0; i < 4; i++)
                Assert.IsTrue(stock.TryTake());
            Assert.IsFalse(stock.TryTake());
            AddLauncher();
            Assert.AreEqual(4, stock.Count);
            Assert.AreEqual(8, stock.Capacity);
        }

        [TestCase(0, 0)]
        [TestCase(1, 1)]
        [TestCase(2, 1)]
        [TestCase(3, 2)]
        [TestCase(4, 2)]
        public void APointBuysTwoMissiles(int fired, int price)
        {
            AddLauncher();
            for (int i = 0; i < fired; i++)
                stock.TryTake();
            Assert.AreEqual(price, stock.RefillPrice);
            stock.Refill();
            Assert.AreEqual(4, stock.Count);
        }

        [Test]
        public void TheLaunchBayAddsPlaces_AlsoWhenItCameBeforeTheLauncher()
        {
            stock.Enlarge(1);
            Assert.AreEqual(0, stock.Count);
            AddLauncher();
            Assert.AreEqual(5, stock.Count);
            stock.Enlarge(1);
            Assert.AreEqual((6, 6), (stock.Count, stock.Capacity));
        }

        [Test]
        public void TheLaunchersShareTheStock()
        {
            AddLauncher();
            AddLauncher();
            stock.Enlarge(1);
            stock.Restore(5);
            Assert.AreEqual((3, 5), stock.At(0));
            Assert.AreEqual((2, 4), stock.At(1));
        }

        [TestCase(-3, 0)]
        [TestCase(99, 4)]
        public void ARestoredStockFitsTheSilo(int saved, int count)
        {
            AddLauncher();
            stock.Restore(saved);
            Assert.AreEqual(count, stock.Count);
        }

        void AddLauncher()
        {
            slots.TryAdd(SiloPart.Missiles);
            stock.AddLauncher();
        }
    }
}
