using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class StationPlanTests
    {
        StationPlan plan;

        [SetUp]
        public void SetUp() => plan = new StationPlan();

        [Test]
        public void TheCoreComesFirst_AndOnlyOnce()
        {
            Assert.IsFalse(plan.CanSend(StationPart.Habitation));
            Assert.IsTrue(plan.TrySend(StationPart.Core, out int core));
            Assert.IsFalse(plan.CanSend(StationPart.Core));
            Assert.IsFalse(plan.CanSend(StationPart.Habitation));
            Assert.IsTrue(plan.TryDock(core));
            Assert.IsTrue(plan.HasCore);
            Assert.IsFalse(plan.CanSend(StationPart.Core));
        }

        [Test]
        public void WingsOnTheWayTakeUpADock()
        {
            Add(StationPart.Core);
            for (int i = 0; i < 4; i++)
                Assert.IsTrue(plan.TrySend(StationPart.Habitation, out _));
            Assert.AreEqual(0, plan.FreeDocks);
            Assert.AreEqual(0, plan.Count(StationPart.Habitation));
            Assert.IsFalse(plan.TrySend(StationPart.Habitation, out _));
        }

        [Test]
        public void ALostRocketFreesItsDock()
        {
            Add(StationPart.Core);
            plan.TrySend(StationPart.Habitation, out int dock);
            plan.Cancel(dock);
            Assert.AreEqual(4, plan.FreeDocks);
            Assert.IsFalse(plan.TryDock(dock));
        }

        [Test]
        public void ALostCoreCanBeSentAgain()
        {
            plan.TrySend(StationPart.Core, out int core);
            plan.Cancel(core);
            Assert.IsTrue(plan.CanSend(StationPart.Core));
        }

        [Test]
        public void AHitTakesTheNewestWing_ThenTheCore()
        {
            Add(StationPart.Core);
            int first = Add(StationPart.Habitation);
            int second = Add(StationPart.Habitation);
            Assert.AreEqual(second, plan.TakeHit());
            int replacement = Add(StationPart.Habitation);
            Assert.AreEqual(replacement, plan.TakeHit());
            Assert.AreEqual(first, plan.TakeHit());
            Assert.AreEqual(StationPlan.CoreDock, plan.TakeHit());
            Assert.AreEqual(StationPlan.None, plan.TakeHit());
            Assert.IsFalse(plan.HasCore);
        }

        [Test]
        public void AShieldIsLostBeforeNewerWings()
        {
            Add(StationPart.Core);
            int shield = Add(StationPart.Shield);
            int garden = Add(StationPart.Garden);
            Assert.AreEqual(shield, plan.TakeHit());
            Assert.AreEqual(garden, plan.TakeHit());
            Assert.AreEqual(StationPlan.CoreDock, plan.TakeHit());
        }

        [Test]
        public void AShieldOnTheWayProtectsNothing()
        {
            Add(StationPart.Core);
            int wing = Add(StationPart.Habitation);
            plan.TrySend(StationPart.Shield, out _);
            Assert.AreEqual(wing, plan.TakeHit());
        }

        [Test]
        public void AnyMixOfWingsFillsTheFourDocks([Values(StationPart.Habitation, StationPart.Garden, StationPart.Shield,
            StationPart.Laboratory, StationPart.Laser, StationPart.MedicalBay)] StationPart kind)
        {
            Add(StationPart.Core);
            Add(StationPart.Garden);
            for (int i = 0; i < 3; i++)
                Add(kind);
            Assert.AreEqual(4, plan.Wings);
            Assert.IsFalse(plan.CanSend(StationPart.Habitation) || plan.CanSend(StationPart.Garden) || plan.CanSend(StationPart.Shield));
        }

        [Test]
        public void OnlyHabitationTakesPlanes()
        {
            Add(StationPart.Core);
            Add(StationPart.Garden);
            Add(StationPart.Shield);
            Assert.IsFalse(plan.HasFreeBerth);
        }

        [Test]
        public void WithoutCrew_AShieldProtectsNothing()
        {
            Add(StationPart.Core);
            Add(StationPart.Shield);
            int garden = Add(StationPart.Garden);
            Assert.AreEqual(garden, plan.TakeHit(shieldsUp: false));
        }

        [Test]
        public void TheCoreTakesAPlane_OnlyWithoutAHabitationWing()
        {
            Assert.IsNull(plan.ReserveCore());
            Add(StationPart.Core);
            var berth = plan.ReserveCore();
            Assert.AreEqual(StationPlan.CoreDock, berth.Dock);
            Assert.IsNull(plan.ReserveCore());
            plan.Release(berth);
            Add(StationPart.Habitation);
            Assert.IsNull(plan.ReserveCore());
        }

        [Test]
        public void AWingWithoutACoreIsLost()
        {
            Add(StationPart.Core);
            plan.TrySend(StationPart.Habitation, out int dock);
            plan.TakeHit();
            Add(StationPart.Core);
            Assert.AreEqual(3, plan.FreeDocks);
            Assert.IsFalse(plan.TryDock(dock), "A new core does not receive an old wing");
            Assert.AreEqual(4, plan.FreeDocks);
        }

        [Test]
        public void RetiredSolarWingsCannotBeSentOrRestored()
        {
            Add(StationPart.Core);
            const StationPart retired = (StationPart)7;
            Assert.IsFalse(plan.CanSend(retired));
            Assert.IsFalse(plan.TrySend(retired, out _));
            Assert.IsFalse(plan.TryRestore(1, retired));
            Assert.AreEqual(4, plan.FreeDocks);
        }

        int Add(StationPart part)
        {
            Assert.IsTrue(plan.TrySend(part, out int dock));
            Assert.IsTrue(plan.TryDock(dock));
            return dock;
        }

        [Test]
        public void EveryWingIsKeptForOnePlane()
        {
            Assert.IsNull(plan.Reserve());
            Add(StationPart.Core);
            Assert.IsNull(plan.Reserve());
            Add(StationPart.Habitation);
            var berth = plan.Reserve();
            Assert.IsNotNull(berth);
            Assert.IsNull(plan.Reserve());
            berth.Visitors = 3;
            Assert.AreEqual(3, plan.Visitors);
            plan.Release(berth);
            Assert.AreEqual(0, plan.Visitors);
            Assert.IsTrue(plan.HasFreeBerth);
        }

        [Test]
        public void TheTopWingIsTheLastChoice()
        {
            const int top = 3;
            Add(StationPart.Core);
            for (int i = 0; i < 3; i++)
                Add(StationPart.Habitation);
            Assert.AreNotEqual(top, plan.Reserve().Dock);
            Assert.AreNotEqual(top, plan.Reserve().Dock);
            Assert.AreEqual(top, plan.Reserve().Dock);
        }

        [Test]
        public void ALostWingLosesItsBerth_AndItsReplacementStartsFree()
        {
            Add(StationPart.Core);
            Add(StationPart.Habitation);
            var lost = plan.Reserve();
            plan.TakeHit();
            Assert.IsTrue(lost.Lost);
            Assert.IsFalse(plan.HasFreeBerth);
            Add(StationPart.Habitation);
            var next = plan.Reserve();
            Assert.IsFalse(next.Lost);
            plan.Release(lost);
            Assert.IsFalse(plan.HasFreeBerth, "An old berth must not free the new wing");
        }
    }
}
