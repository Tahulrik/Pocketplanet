using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.Planet.Tests
{
    public class ArchSectorTests
    {
        [Test]
        public void ATallerNamePlate_StillFitsInsideTheArch()
        {
            const float height = 90f;
            var screen = new Vector2(1080, 1920);
            var fit = new ActionArchFit(screen, 0.5f, 4f, 6.8f, false, nameWidth: 160f, objectHeight: 0.4f, nameHeight: height);
            float top = fit.NameOffset + height * 0.5f;
            Assert.Less(new Vector2(80f, top).magnitude, fit.Opening);
            Assert.GreaterOrEqual(fit.NameOffset - height * 0.5f, 0f);
        }

        [TestCase(720, 1280)]
        [TestCase(828, 1792)]
        [TestCase(1080, 1920)]
        public void SingleBandShrinksWithTheSubjectButKeepsItsTouchWidth(int width, int height)
        {
            float scale = Mathf.Sqrt(width * height / (1080f * 1920f));
            Vector2 size = new Vector2(width, height) / scale;
            var citizen = new ActionArchFit(size, 0.12f, 4f, 6.8f, false, nameWidth: 188f, objectHeight: 0.1f);
            var car = new ActionArchFit(size, 0.5f, 4f, 6.8f, false, nameWidth: 120f, objectHeight: 0.4f);
            var large = new ActionArchFit(size, 1.4f, 4f, 6.8f, false, nameWidth: 120f, objectHeight: 1.35f);
            Assert.Less(citizen.PrimaryEdge, car.PrimaryEdge);
            Assert.LessOrEqual(car.PrimaryEdge, large.PrimaryEdge);
            foreach (var fit in new[] { citizen, car, large })
            {
                Assert.GreaterOrEqual((fit.PrimaryEdge - fit.Opening) * fit.Scale * scale, 80f);
                Assert.AreEqual(fit.PrimaryEdge, fit.OuterEdge);
            }
        }

        [TestCase(0.1f, 204f, ArchShape.Surface)]
        [TestCase(0.1f, 120f, ArchShape.Circle)]
        [TestCase(0.5f, 168f, ArchShape.Surface)]
        public void NameFitsBetweenSubjectAndButtons(float height, float width, ArchShape shape)
        {
            var size = new Vector2(1080f, 1920f);
            var fit = new ActionArchFit(size, height, 4f, 6.8f, false, shape, width, height);
            float framed = Mathf.Max(4f, fit.MinimumOrtho);
            fit = new ActionArchFit(size, height, framed, 6.8f, false, shape, width, height);
            float half = ActionArchFit.NameHeight * 0.5f;
            Assert.Greater((fit.NameOffset - half) * fit.Scale, height * size.y / (2f * framed));
            var corner = new Vector2(width * 0.5f, fit.NameOffset + half);
            Assert.Less(corner.magnitude, fit.Opening);
        }

        [Test]
        public void FlyingActorsHaveAFullCircleWithAnOpenCenter()
        {
            var left = ArchSector.Circle.Slice(0, 2);
            var right = ArchSector.Circle.Slice(1, 2);
            Assert.That(left.Point(301f, 0f).y, Is.EqualTo(-301f).Within(0.001f));
            Assert.That(left.Point(301f, 1f).y, Is.EqualTo(301f).Within(0.001f));
            Assert.IsFalse(left.Contains(Vector2.zero, 226f, 376f, 0f));
            foreach (float y in new[] { -299f, 0f, 299f })
            {
                var point = new Vector2(y == 0f ? 301f : 1f, y);
                Assert.IsTrue(right.Contains(point, 226f, 376f, 0f));
                Assert.IsFalse(left.Contains(point, 226f, 376f, 0f));
                Assert.IsTrue(left.Contains(-point, 226f, 376f, 0f));
            }
        }

        [TestCase(600f)]
        [TestCase(3500f)]
        public void HangingEndsFollowTheGroundAboveThem(float planetRadius)
        {
            foreach (float radius in new[] { 226f, 301f, 376f })
                foreach (int side in new[] { -1, 1 })
                {
                    var wedge = ArchSector.Hanging.Slice(side < 0 ? 3 : 0, 4);
                    var angles = wedge.Angles(radius, 0f, planetRadius);
                    float angle = side < 0 ? angles.start : angles.end;
                    Vector2 end = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
                    Assert.That((end - Vector2.up * planetRadius).magnitude, Is.EqualTo(planetRadius).Within(0.01f));
                    Assert.IsTrue(wedge.Contains(end + new Vector2(-side, 2f), 220f, 380f, planetRadius));
                    Assert.IsFalse(wedge.Contains(end + Vector2.down * 3f, 220f, 380f, planetRadius));
                }
        }

        [Test]
        public void HangingMenuNeedsRoomBelowAndPutsItsNameOutside()
        {
            var screen = new Vector2(1080f, 1920f);
            Vector2 radial = Vector2.up * 1500f;
            var fit = new ActionArchFit(screen, 0.7f, 4f, 6.8f, true, ArchShape.Hanging, 120f, 0.56f);
            Assert.Less(fit.NameOffset, 0f);
            Assert.IsTrue(fit.ExtendsPastScreen(screen, new Vector2(540f, 150f), 1f, radial));
            Assert.IsFalse(fit.ExtendsPastScreen(screen, new Vector2(540f, 1900f), 1f, radial));
        }

        [Test]
        public void CircularSubmenusCanCrossTheBottomSeam()
        {
            var outer = ArchSector.Circle.Slice(0, 6).Submenu(4);
            Assert.IsTrue(outer.Contains(new Vector2(5f, -450f), 390f, 514f, 0f));
            Assert.IsTrue(outer.Contains(new Vector2(-5f, -450f), 390f, 514f, 0f));
            Assert.IsFalse(outer.Contains(Vector2.up * 450f, 390f, 514f, 0f));
        }

        [Test]
        public void FlyingActorsNeedRoomBelowTheSelection()
        {
            var screen = new Vector2(1080f, 1920f);
            var fit = new ActionArchFit(screen, 0.3f, 4f, 6.8f, false, ArchShape.Circle);
            Assert.IsTrue(fit.NeedsFraming(screen, new Vector2(540f, 150f), 1f, 4f));
            Assert.IsFalse(fit.NeedsFraming(screen, screen * 0.5f, 1f, 4f));
        }

        [TestCase(828, 1792)]
        [TestCase(720, 1280)]
        [TestCase(1080, 1920)]
        public void TowerCannotWidenTheMenuBeyondTheCreatureLimit(int width, int height)
        {
            const float widest = 6.7997f * 2.4f;
            float scale = Mathf.Sqrt(width * height / (1080f * 1920f));
            Vector2 size = new Vector2(width, height) / scale;
            var tower = new ActionArchFit(size, 5f, widest, widest, true, nameWidth: 168f, objectHeight: 4.8f);
            var initial = new ActionArchFit(size, 2f, 4f, widest, false, nameWidth: 128f, objectHeight: 1.8f);
            var creature = new ActionArchFit(size, 2f, initial.MinimumOrtho, widest, false, nameWidth: 128f, objectHeight: 1.8f);
            Assert.LessOrEqual(tower.PrimaryEdge * tower.Scale, size.x * 0.28f + 0.01f);
            Assert.LessOrEqual(tower.PrimaryEdge * tower.Scale, creature.PrimaryEdge * creature.Scale + 0.01f);
            Assert.Less(tower.OuterEdge * tower.Scale, size.x * 0.5f);
            Assert.Less(tower.Opening * tower.Scale, 4.8f * size.y / (2f * widest));
            Assert.Greater(creature.Opening * creature.Scale, 2f * size.y / (2f * initial.MinimumOrtho));
            Assert.Greater((creature.NameOffset - ActionArchFit.NameHeight / 2f) * creature.Scale,
                1.8f * size.y / (2f * initial.MinimumOrtho));
        }

        [Test]
        public void CloseBuildingOnlyNeedsAPanWhenItsButtonsWouldBeClipped()
        {
            var screen = new Vector2(1080f, 1920f);
            var tower = new ActionArchFit(screen, 5f, 2f, 16f, true, nameWidth: 168f, objectHeight: 4.8f);
            Assert.Greater(tower.MinimumOrtho, 2f);
            Assert.IsFalse(tower.ExtendsPastScreen(screen, screen * 0.5f, 1f));
            Assert.IsTrue(tower.ExtendsPastScreen(screen, new Vector2(380f, 960f), 1f));
            Vector2 radial = Vector2.up * 7.64f * screen.y / 4f;
            Assert.IsTrue(tower.ExtendsPastScreen(screen, new Vector2(540f, 5f), 1f, radial));
            Assert.IsFalse(tower.ExtendsPastScreen(screen, new Vector2(540f, 50f), 1f, radial));
        }

        [TestCase(800, 800)]
        [TestCase(860, 1000)]
        [TestCase(1200, 1000)]
        public void ExpandedMenuLeavesSpaceForCenteredStatus(int width, int height)
        {
            float scale = Mathf.Sqrt(width * height / (1080f * 1920f));
            Vector2 size = new Vector2(width, height) / scale;
            var fit = new ActionArchFit(size, 5f, 2f, 16f, true, maxOuterRadius: size.y * .31f);
            Assert.LessOrEqual(fit.OuterEdge * fit.Scale, size.y * .31f + .01f);
            Assert.GreaterOrEqual(fit.Opening, 148f);
            Assert.IsFalse(fit.ExtendsPastScreen(size, size * .5f, 1f));
        }

        [Test]
        public void OpenBuildTrayCanCoverAnOtherwiseVisibleMenu()
        {
            var screen = new Vector2(1280f, 720f);
            var anchor = new Vector2(640f, 150f);
            Vector2 radial = Vector2.up * 610f;
            var fit = new ActionArchFit(new Vector2(1920, 1080), .5f, 4.5f, 6.8f, true);
            Assert.IsFalse(fit.ExtendsPastScreen(screen, anchor, 2f / 3f, radial));
            var viewport = new Rect(Vector2.zero, screen);
            Assert.IsTrue(fit.OverlapsTray(viewport, anchor, 2f / 3f, radial, 206f));
            Assert.IsFalse(fit.OverlapsTray(viewport, screen * .5f, 2f / 3f, radial, 206f));
            Assert.IsFalse(fit.OverlapsTray(viewport, new Vector2(640f, -300f), 2f / 3f, radial, 206f));
        }

        [Test]
        public void LandscapeTowerKeepsBothEndsOverThePlanet()
        {
            var size = new Vector2(2118f, 979f);
            const float radius = 7.64f;
            var tower = new ActionArchFit(size, 5f, 16.32f, 16.32f, true, nameWidth: 168f,
                objectHeight: 4.8f, planetRadius: radius);
            float projected = radius * size.y / (2f * tower.MinimumOrtho);
            Assert.Greater(projected, tower.PrimaryEdge * tower.Scale);
        }

        [Test]
        public void EverySurfaceWedgeFollowsOneSemicircle()
        {
            var surface = ArchSector.Surface;
            Assert.That(surface.HalfSpan * 2f, Is.EqualTo(Mathf.PI));
            foreach (float radius in new[] { 124f, 168f, 298f, 436f })
            {
                Assert.That(surface.Point(radius, 0f).x, Is.EqualTo(-radius).Within(0.001f));
                Assert.That(surface.Point(radius, 1f).x, Is.EqualTo(radius).Within(0.001f));
                Assert.That(surface.Point(radius, 0.5f).y, Is.EqualTo(radius).Within(0.001f));
                for (int i = 0; i < 5; i++)
                {
                    var wedge = surface.Slice(i, 5);
                    var point = wedge.Point(radius, 0.5f);
                    Assert.That(point.magnitude, Is.EqualTo(radius).Within(0.001f));
                    Assert.IsTrue(wedge.Contains(point, radius - 1f, radius + 1f, 900f));
                }
            }
        }

        [TestCase(600f)]
        [TestCase(330f)]
        public void TheMenuStaysOneCircle_HoweverSmallThePlanetIs(float planetRadius)
        {
            const float outer = 300f;
            var wedge = ArchSector.Surface.Slice(0, 4);
            Assert.IsTrue(wedge.Contains(new Vector2(-outer + 2f, 0f), 150f, outer, planetRadius));
            Assert.IsFalse(wedge.Contains(new Vector2(-outer + 2f, -60f), 150f, outer, planetRadius));
        }

        [Test]
        public void FramingAllowsRoomForUpgradeChoicesNearEitherEdge()
        {
            Vector2 screen = new Vector2(1080f, 1920f);
            var fit = new ActionArchFit(screen, 0.5f, 4f, 6.8f, true);
            Assert.IsTrue(fit.NeedsFraming(screen, new Vector2(380f, 960f), 1f, 4f));
            Assert.IsTrue(fit.NeedsFraming(screen, new Vector2(700f, 960f), 1f, 4f));
            Assert.IsFalse(fit.NeedsFraming(screen, screen * 0.5f, 1f, 4f));
        }

        [TestCase(600f)]
        [TestCase(3500f)]
        public void BothEndsFollowSurfaceAcrossBand(float planetRadius)
        {
            foreach (float radius in new[] { 226f, 301f, 376f, 514f })
                foreach (float end in new[] { 0f, 1f })
                {
                    var wedge = ArchSector.Surface.Slice(end == 0f ? 0 : 3, 4);
                    var angles = wedge.Angles(radius, 0f, planetRadius);
                    float angle = end == 0f ? angles.start : angles.end;
                    Vector2 point = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * radius;
                    Assert.IsTrue(wedge.Contains(point * 0.9999f + Vector2.up * 0.1f, 225f, 515f, planetRadius));
                    Assert.IsFalse(wedge.Contains(point + Vector2.down * 2f, 225f, 515f, planetRadius));
                    Assert.That((point + Vector2.up * planetRadius).magnitude, Is.EqualTo(planetRadius).Within(0.001f));
                }
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(5)]
        [TestCase(9)]
        public void ActionsTileTheWholeArchEvenly(int count)
        {
            float edge = -1f;
            for (int i = 0; i < count; i++)
            {
                var slice = ArchSector.Surface.Slice(i, count);
                Assert.That(slice.Start, Is.EqualTo(edge));
                Assert.That(slice.End - slice.Start, Is.EqualTo(2f / count).Within(0.00001f));
                edge = slice.End;
            }
            Assert.That(edge, Is.EqualTo(1f));
        }

        [Test]
        public void HitRegionExcludesTheTargetOtherActionsAndPlanet()
        {
            var left = ArchSector.Surface.Slice(0, 2);
            var point = left.Point(300f, 0.5f);
            Assert.IsTrue(left.Contains(point, 226f, 376f, 900f));
            Assert.IsFalse(left.Contains(Vector2.zero, 226f, 376f, 900f));
            Assert.IsFalse(left.Contains(new Vector2(-point.x, point.y), 226f, 376f, 900f));
            Assert.IsFalse(left.Contains(Vector2.down * 300f, 226f, 376f, 900f));
            Assert.IsFalse(left.Contains(point * 2f, 226f, 376f, 900f));
        }

        [TestCase(0)]
        [TestCase(2)]
        [TestCase(4)]
        public void SubmenuStaysAboveParentAndClearOfGround(int index)
        {
            var parent = ArchSector.Surface.Slice(index, 5);
            var outer = parent.Submenu(3);
            Assert.That(outer.Start, Is.GreaterThanOrEqualTo(-1f));
            Assert.That(outer.End, Is.LessThanOrEqualTo(1f));
            Assert.That(parent.Middle, Is.InRange(outer.Start, outer.End));
            Assert.That(outer.End - outer.Start, Is.EqualTo(0.66f).Within(0.00001f));
        }
    }
}
