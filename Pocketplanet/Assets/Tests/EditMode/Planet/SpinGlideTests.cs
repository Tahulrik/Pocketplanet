using NUnit.Framework;

namespace PocketPlanet.Planet.Tests
{
    public class SpinGlideTests
    {
        const float Frame = 1f / 60f;
        SpinGlide glide;

        [SetUp]
        public void Begin() => glide = new SpinGlide();

        void Drag(float degrees, float across, float along, int frames)
        {
            for (int i = 0; i < frames; i++)
                glide.Track(degrees, across, along, Frame);
        }

        [Test]
        public void QuickSwipe_KeepsTurningTheSameWay_AndComesToRest()
        {
            Drag(-2f, .04f, .005f, 8);
            glide.Release();
            Assert.IsTrue(glide.Moving);
            float first = glide.Advance(Frame);
            Assert.AreEqual(-2f, first, .1f);
            float total = first;
            for (int i = 0; i < 600 && glide.Moving; i++)
                total += glide.Advance(Frame);
            Assert.IsFalse(glide.Moving);
            Assert.Less(total, -60f);
        }

        [Test]
        public void HoldingStillBeforeLettingGo_DoesNotGlide()
        {
            Drag(2f, .04f, 0f, 8);
            Drag(0f, 0f, 0f, 8);
            glide.Release();
            Assert.IsFalse(glide.Moving);
        }

        [Test]
        public void SlowDrag_DoesNotGlide()
        {
            Drag(.3f, .006f, 0f, 20);
            glide.Release();
            Assert.IsFalse(glide.Moving);
        }

        [Test]
        public void SwipeUp_DoesNotGlide()
        {
            Drag(1f, .02f, .05f, 8);
            glide.Release();
            Assert.IsFalse(glide.Moving);
        }

        [Test]
        public void Stop_EndsTheGlideAtOnce()
        {
            Drag(2f, .04f, 0f, 8);
            glide.Release();
            glide.Stop();
            Assert.IsFalse(glide.Moving);
            Assert.AreEqual(0f, glide.Advance(Frame));
        }

        [Test]
        public void Glide_TurnsEquallyFarAtAnyFrameRate()
        {
            float Travel(float step)
            {
                Drag(2f, .04f, 0f, 8);
                glide.Release();
                float total = 0f;
                for (float t = 0f; t < .999f; t += step)
                    total += glide.Advance(step);
                return total;
            }
            Assert.AreEqual(Travel(.02f), Travel(.1f), .5f);
        }
    }
}
