using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class CrashDiveTests
    {
        const float Step = .02f;
        readonly PlanetFrame frame = new PlanetFrame(new Vector2(2f, -1f), 7.6f);

        CrashDive Fall(float arc, float height, float glide, out float seconds)
        {
            var dive = new CrashDive(frame, frame.ToWorld(new PlanetCoord(arc, height)), glide);
            for (seconds = 0f; !dive.HasLanded && seconds < 10f; seconds += Step)
                dive.Tick(Step);
            return dive;
        }

        [Test]
        public void ItComesDown_InASecondOrTwo([Values(1f, 2.6f, 4f)] float height)
        {
            var dive = Fall(5f, height, 6f, out float seconds);
            Assert.IsTrue(dive.HasLanded);
            Assert.That(seconds, Is.InRange(.5f, 2f));
            Assert.AreEqual(0f, frame.ToCoord(dive.Place).Height, .001f);
        }

        [Test]
        public void ItGlidesOnTheWayItFlew([Values(-6f, 6f)] float glide)
        {
            float way = ArcRange.SignedDelta(5f, Fall(5f, 2.6f, glide, out _).Coord.Arc, frame.Circumference);
            Assert.AreEqual(Mathf.Sign(glide), Mathf.Sign(way));
            Assert.That(Mathf.Abs(way), Is.InRange(1f, 5f));
        }

        [Test]
        public void ItsNosePointsWhereItGoes([Values(-3f, 3f)] float glide)
        {
            var dive = new CrashDive(frame, frame.ToWorld(new PlanetCoord(5f, 2.6f)), glide);
            dive.Tick(.5f);
            var before = dive.Place;
            dive.Tick(.01f);
            Assert.Less(Vector2.Angle(dive.Place - before, dive.Heading), 6f);
        }

        [Test]
        public void ItsNoseTurnsDown_TowardsTheSideItFlies()
        {
            var left = new CrashDive(frame, frame.ToWorld(new PlanetCoord(5f, 2.6f)), 3f);
            var right = new CrashDive(frame, frame.ToWorld(new PlanetCoord(5f, 2.6f)), -3f);
            Assert.AreEqual(0f, left.Tilt);
            left.Tick(.5f);
            right.Tick(.5f);
            Assert.That(left.Tilt, Is.InRange(10f, 89f));
            Assert.AreEqual(-left.Tilt, right.Tilt, .001f);
        }
    }
}
