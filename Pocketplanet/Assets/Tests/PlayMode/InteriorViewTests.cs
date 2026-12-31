using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

namespace PocketPlanet.PlayTests
{
    public class InteriorViewTests
    {
        static readonly Rect Frame = new Rect(100, 200, 800, 1000);
        object view;

        [SetUp]
        public void Create() => view = Activator.CreateInstance(Type.GetType("InteriorView, Assembly-CSharp", true));

        object Call(string name, params object[] values) =>
            view.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Public).Invoke(view, values);
        Rect Area(float pull = 0) => (Rect)Call("Area", Frame, pull);
        void ZoomTo(float zoom, Vector2 pivot) => Call("ZoomTo", Frame, zoom, pivot);
        void Move(float x, float y) => Call("Move", Frame, new Vector2(x, y));

        [Test]
        public void StartsWithTheWholeBuilding() => Assert.AreEqual(Frame, Area());

        [Test]
        public void ZoomKeepsThePointUnderTheFingersInPlace()
        {
            var pivot = new Vector2(300, 900);
            var before = Rect.PointToNormalized(Frame, pivot);
            ZoomTo(2, pivot);
            var after = Rect.PointToNormalized(Area(), pivot);
            Assert.AreEqual(before.x, after.x, .001f);
            Assert.AreEqual(before.y, after.y, .001f);
        }

        [Test]
        public void ZoomStaysBetweenTheWholeBuildingAndItsLimit()
        {
            ZoomTo(50, Frame.center);
            Assert.AreEqual(Frame.width * 3, Area().width, .01f);
            ZoomTo(.1f, Frame.center);
            Assert.AreEqual(Frame.width, Area().width, .01f);
        }

        [Test]
        public void TheWholeBuildingStillMovesALittle()
        {
            Move(0, 150);
            Assert.AreEqual(Frame.center.y + 150, Area().center.y, .01f);
            Move(0, 5000);
            Assert.AreEqual(Frame.center.y + 200, Area().center.y, .01f);
        }

        [Test]
        public void EveryCornerIsReachableWhenZoomedIn()
        {
            ZoomTo(3, Frame.center);
            Move(5000, 5000);
            Assert.GreaterOrEqual(Area().xMin, Frame.xMin);
            Assert.GreaterOrEqual(Area().yMin, Frame.yMin);
        }

        [Test]
        public void ZoomingOutBringsADraggedViewBack()
        {
            ZoomTo(3, Frame.center);
            Move(5000, 5000);
            ZoomTo(1, Frame.center);
            Assert.LessOrEqual(Mathf.Abs(Area().center.y - Frame.center.y), 200.01f);
        }
    }
}
