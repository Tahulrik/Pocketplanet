using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class SkiLiftTests
    {
        const float Radius = 48f / (2f * Mathf.PI);

        static SkiRun Run(float width = 4f, float height = 2f) =>
            new SkiRun(new MountainFeature(0, new ArcRange(10f, width, 48f), SurfaceRow.Front, height, 0.3f, 0), Radius);

        static float Book(ChairLift lift, float walk)
        {
            Assert.IsTrue(lift.TryBook(walk, float.PositiveInfinity, out var wait, out _));
            return wait;
        }

        static float NearestUpChair(ChairLift lift)
        {
            var nearest = float.PositiveInfinity;
            for (int i = 0; i < lift.Chairs; i++)
            {
                var (share, up) = lift.Chair(i);
                nearest = Mathf.Min(nearest, up ? share : 1f);
            }
            return nearest;
        }

        [TestCase(0f)]
        [TestCase(1.7f)]
        [TestCase(5f)]
        public void BookedRider_MeetsAChairAtTheBottom(float walk)
        {
            var lift = new ChairLift(2f, 0.3f, 4);
            lift.Advance(3.1f);
            lift.Advance(Book(lift, walk) + walk + 0.001f);
            Assert.AreEqual(0f, NearestUpChair(lift), 0.01f);
        }

        [Test]
        public void AFullLift_TakesEveryoneWithinOneRotation()
        {
            foreach (var chairs in new[] { 4, 6, 8 })
            {
                var lift = new ChairLift(2f, 0.3f, chairs);
                lift.Advance(3.1f);
                var previous = -1f;
                for (int rider = 0; rider < chairs; rider++)
                {
                    var wait = Book(lift, 1f);
                    Assert.Greater(wait, previous, "Two riders on one chair");
                    Assert.LessOrEqual(wait, lift.Rotation + 1e-3f);
                    previous = wait;
                }
            }
        }

        [Test]
        public void ARiderWhoLeaves_GivesTheChairBack()
        {
            var lift = new ChairLift(2f, 0.3f, 4);
            lift.Advance(1f);
            Assert.IsTrue(lift.TryBook(0f, lift.Rotation, out var wait, out var pass));
            for (int others = 0; others < 3; others++)
                Book(lift, 0f);
            lift.Release(pass);
            Assert.AreEqual(wait, Book(lift, 0f), 1e-4f);
        }

        [Test]
        public void AnImpatientRider_LeavesTheChairForTheNext()
        {
            var lift = new ChairLift(2f, 0.3f, 4);
            lift.Advance(1f);
            Assert.IsFalse(lift.TryBook(0f, 0.5f, out var wait, out _));
            Assert.AreEqual(wait, Book(lift, 0f), 1e-4f);
        }

        [Test]
        public void NewChairs_LeaveTheOldOnesInPlace_AndComeMoreOften()
        {
            var lift = new ChairLift(2f, 0.3f, 4);
            lift.Advance(4.3f);
            var before = new[] { lift.Chair(0), lift.Chair(1), lift.Chair(2), lift.Chair(3) };
            var taken = Book(lift, 0f);
            lift.Chairs = 8;
            for (int i = 0; i < before.Length; i++)
                Assert.AreEqual(before[i], lift.Chair(i));
            Assert.AreEqual(taken - lift.Interval, Book(lift, 0f), 1e-3f);
            Assert.AreEqual(taken + lift.Interval, Book(lift, 0f), 1e-3f);
        }

        [TestCase(2.4f, 1.4f)]
        [TestCase(4.2f, 2.6f)]
        public void Lap_StartsAndEndsAtTheLodge_AndReachesThePeak(float width, float height)
        {
            var run = Run(width, height);
            var highest = 0f;
            var previous = run.At(0f).Position;
            Assert.AreEqual(Vector2.zero, previous);
            for (float time = 0f; time <= run.Duration; time += 0.05f)
            {
                var position = run.At(time).Position;
                Assert.Less(Vector2.Distance(previous, position), 0.05f, $"Jump at {time}");
                Assert.GreaterOrEqual(position.y, run.Piste.Ground(position.x) - 1e-3f, $"Below ground at {time}");
                highest = Mathf.Max(highest, position.y);
                previous = position;
            }
            Assert.AreEqual(height, highest, 1e-3f);
            Assert.Less(run.At(run.Duration).Position.magnitude, 1e-3f);
        }

        [Test]
        public void Rider_TravelsAtTheSpeedOfTheLift()
        {
            var run = Run();
            Assert.AreEqual(SkiMove.Riding, run.At(run.SecondsToLift + 0.1f).Move);
            var halfway = run.At(run.SecondsToLift + run.LiftLength / SkiRun.LiftSpeed / 2f);
            Assert.Less(Vector2.Distance(Vector2.Lerp(run.Base, run.Top, 0.5f), halfway.Position), 0.01f);
        }

        [TestCase(2.4f, 1.4f)]
        [TestCase(4.2f, 2.6f)]
        public void Skier_StaysOnTheSnow_AndNeverClimbs(float width, float height)
        {
            var run = Run(width, height);
            var previous = float.PositiveInfinity;
            for (float time = 0f; time < run.Duration; time += 0.05f)
            {
                var (position, _, move) = run.At(time);
                if (move != SkiMove.Skiing)
                    continue;
                Assert.IsTrue(run.Piste.Covers(position), $"Off the snow at {time}");
                Assert.LessOrEqual(position.y, previous + 1e-3f, $"Uphill at {time}");
                previous = position.y;
            }
        }

        [TestCase(2.4f, 1.4f)]
        [TestCase(2.4f, 2.6f)]
        [TestCase(4.2f, 2.6f)]
        public void Piste_StaysOnTheFaceOfEveryMountainSprite(float width, float height)
        {
            // Lowest outline of the three sprites, per twentieth of the width from the left.
            var outline = new[]
            {
                0.05f, 0.09f, 0.14f, 0.23f, 0.45f, 0.5f, 0.77f, 1f, 1f, 1f,
                1f, 1f, 1f, 0.86f, 0.59f, 0.5f, 0.32f, 0.27f, 0.18f, 0.05f
            };
            var piste = Run(width, height).Piste;
            var sink = RimFit.SinkDepth(width, Radius);
            for (float x = -width / 2f + 0.01f; x < width / 2f; x += 0.02f)
            {
                var rock = outline[(int)((x / width + 0.5f) * outline.Length)] * (height + sink) - sink;
                for (float y = rock + 0.02f; y < height; y += 0.02f)
                    Assert.IsFalse(piste.Covers(new Vector2(x, y)), $"Snow in the air at {x}, {y}");
            }
        }
    }
}
