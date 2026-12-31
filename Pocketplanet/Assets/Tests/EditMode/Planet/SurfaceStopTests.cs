using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class SurfaceStopTests
    {
        SurfaceStop stop;

        [SetUp]
        public void Begin()
        {
            stop = new SurfaceStop();
            stop.BeginDrag();
        }

        [Test]
        public void DragOutOfTheGround_StopsAtTheSurface_AndTheNextOneGoesOn()
        {
            Assert.AreEqual(-.4f, stop.Move(-1.5f, 1.1f, 0f), .001f);
            Assert.AreEqual(0f, stop.Move(-.4f, 2f, 0f));
            Assert.AreEqual(0f, stop.Move(0f, 3f, 0f));
            stop.BeginDrag();
            Assert.AreEqual(3f, stop.Move(0f, 3f, 0f));
            Assert.AreEqual(9f, stop.Move(3f, 6f, 0f));
        }

        [Test]
        public void DragDownFromTheSky_StopsAtTheSurface_AndTheNextOneGoesOn()
        {
            Assert.AreEqual(0f, stop.Move(5f, -6f, 0f));
            stop.BeginDrag();
            Assert.AreEqual(-1f, stop.Move(0f, -1f, 0f));
        }

        [Test]
        public void TinyWobbleDown_DoesNotBlockTheWayUp()
        {
            Assert.AreEqual(0f, stop.Move(0f, -.01f, 0f));
            Assert.AreEqual(.5f, stop.Move(0f, .5f, 0f));
        }

        [Test]
        public void SidewaysDrag_StaysAtTheStreet_UntilItTurnsUp()
        {
            for (int i = 0; i < 50; i++)
                Assert.AreEqual(0f, stop.Move(0f, -.02f, .1f));
            float height = 0f;
            for (int i = 0; i < 10; i++)
                height = stop.Move(height, .1f, 0f);
            Assert.Greater(height, .3f);
        }
    }
}
