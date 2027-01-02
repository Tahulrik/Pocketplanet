using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class MissileCourseTests
    {
        const float Step = .02f;
        const float StartHeight = 35f;
        const float SmallestReach = .8f;
        readonly PlanetFrame frame = new(new Vector2(3f, -2f), 48f / (2f * Mathf.PI));

        [Test]
        public void FromOneSilo_EveryMeteorIsHitAboveTheRoofs([NUnit.Framework.Range(0f, 48f, 1.5f)] float arc, [Values(4f, 4.8f)] float speed)
        {
            var outward = frame.Outward(arc);
            Assert.IsTrue(Reaches(frame.Center + outward * StartHeight, -outward * speed));
        }

        [Test]
        public void AMeteorAboutToLand_IsOutOfReach()
        {
            var outward = frame.Outward(10f);
            Assert.IsFalse(Reaches(frame.ToWorld(new PlanetCoord(10f, 8f)), -outward * 4.4f));
        }

        [Test]
        public void OnItsWayToTheOtherSide_ItNeverTouchesTheGround()
        {
            float half = frame.Circumference / 2f;
            var target = frame.ToWorld(new PlanetCoord(half, 10f));
            var course = new MissileCourse(frame, frame.ToWorld(new PlanetCoord(0f, 0f)), frame.Outward(0f));
            bool arrived = false;
            for (float time = 0f; time < 6f && !arrived; time += Step)
            {
                course.Chase(target, Vector2.zero, Step);
                if (time > MissileCourse.Climb)
                    Assert.Greater(frame.ToCoord(course.Position).Height, .5f);
                arrived = (course.Position - target).magnitude < SmallestReach;
            }
            Assert.IsTrue(arrived);
        }

        [Test]
        public void ItClimbsStraightOutOfTheShaftFirst()
        {
            var course = new MissileCourse(frame, frame.ToWorld(new PlanetCoord(0f, 0f)), frame.Outward(0f));
            for (float time = 0f; time < MissileCourse.Climb - Step; time += Step)
                course.Chase(frame.ToWorld(new PlanetCoord(12f, 10f)), Vector2.zero, Step);
            Assert.AreEqual(0f, Vector2.Angle(frame.Outward(0f), course.Heading), .01f);
        }

        bool Reaches(Vector2 target, Vector2 velocity) => MissileCourse.Reaches(frame,
            frame.ToWorld(new PlanetCoord(0f, -.4f)), frame.Outward(0f), target, velocity, SmallestReach, Step);
    }
}
