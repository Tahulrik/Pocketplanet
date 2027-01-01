using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class SurfaceStopTests
    {
        const float View = 4f;
        const float Needed = View * SurfaceStop.BreakShare;
        SurfaceStop stop;

        [SetUp]
        public void Begin()
        {
            stop = new SurfaceStop();
            stop.BeginDrag();
        }

        float Drag(float height, float rise, int steps = 20)
        {
            for (int i = 0; i < steps; i++)
                height = stop.Move(height, rise / steps, 0f, View);
            return height;
        }

        [Test]
        public void ShortPullDown_DrawsTheViewALittle_ButStaysAtTheStreet()
        {
            Assert.AreEqual(0f, Drag(0f, -Needed * .9f));
            Assert.Less(stop.Stretch, -SurfaceStop.Give * .9f);
            Assert.GreaterOrEqual(stop.Stretch, -SurfaceStop.Give);
            stop.BeginDrag();
            Assert.AreEqual(0f, stop.Stretch);
        }

        [Test]
        public void Pull_GivesLessAndLess()
        {
            Drag(0f, -Needed * .4f);
            float first = stop.Stretch;
            Drag(0f, -Needed * .4f);
            Assert.Less(first, 0f);
            Assert.Less(stop.Stretch, first);
            Assert.Less(first - stop.Stretch, -first);
        }

        [Test]
        public void FirmPullDown_BreaksThrough_AndGoesOnDown()
        {
            Assert.AreEqual(SurfaceStop.Ceiling, stop.Move(0f, -Needed * 1.1f, 0f, View));
            Assert.IsTrue(stop.BrokeThrough);
            Assert.AreEqual(0f, stop.Stretch);
            Assert.AreEqual(SurfaceStop.Ceiling - 1f, stop.Move(SurfaceStop.Ceiling, -1f, 0f, View), .001f);
            Assert.IsFalse(stop.BrokeThrough);
        }

        [Test]
        public void ShortPullUp_StaysUnderTheGround()
        {
            Assert.AreEqual(SurfaceStop.Ceiling, Drag(-1.5f, 1.5f + SurfaceStop.Ceiling + Needed * .8f), .001f);
            Assert.Greater(stop.Stretch, 0f);
        }

        [Test]
        public void FirmPullUp_StopsAtTheStreet_AndTheNextDragGoesOn()
        {
            Assert.AreEqual(0f, Drag(-1.5f, 1.5f + Needed * 3f));
            Assert.AreEqual(0f, stop.Stretch);
            stop.BeginDrag();
            Assert.AreEqual(3f, stop.Move(0f, 3f, 0f, View));
            Assert.AreEqual(9f, stop.Move(3f, 6f, 0f, View));
        }

        [Test]
        public void PullTakenBack_LetsGo_AndMayTurnTheOtherWay()
        {
            Drag(0f, -Needed * .5f);
            Assert.Greater(Drag(0f, Needed), .1f);
            Assert.AreEqual(0f, stop.Stretch);
        }

        [Test]
        public void DragDownFromTheSky_StopsAtTheStreet_AndTheNextOneHasToPull()
        {
            Assert.AreEqual(0f, stop.Move(5f, -9f, 0f, View));
            Assert.AreEqual(0f, stop.Stretch);
            stop.BeginDrag();
            Assert.AreEqual(0f, Drag(0f, -Needed * .5f));
            Assert.Less(stop.Stretch, 0f);
        }

        [Test]
        public void TinyWobbleDown_DoesNotBlockTheWayUp()
        {
            Assert.AreEqual(0f, stop.Move(0f, -.01f, 0f, View));
            Assert.AreEqual(.5f, stop.Move(0f, .5f, 0f, View));
        }

        [Test]
        public void SidewaysDrag_StaysAtTheStreet_UntilItTurnsUp()
        {
            for (int i = 0; i < 50; i++)
                Assert.AreEqual(0f, stop.Move(0f, -.02f, .1f, View));
            Assert.AreEqual(0f, stop.Stretch);
            Assert.Greater(Drag(0f, 1f, 10), .3f);
        }

        [Test]
        public void Spring_FollowsTheRestingPlace_WithoutAJump()
        {
            var spring = new ViewSpring();
            spring.Step(-SurfaceStop.Give, 1f);
            spring.RestMoved(SurfaceStop.Ceiling);
            Assert.AreEqual(-SurfaceStop.Give, SurfaceStop.Ceiling + spring.Offset, .001f);
            spring.Step(0f, 1f);
            Assert.AreEqual(0f, spring.Offset);
        }
    }
}
