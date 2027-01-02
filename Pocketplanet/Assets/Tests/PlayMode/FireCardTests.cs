#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class FireCardTests : TownTest
    {
        Component held;
        object finger;
        int Points => Get<int>(Game, "gamePoints");
        Vector2 Centre => Get<SpriteRenderer>(Home, "Facade").bounds.center;
        bool Fits => Get<bool>(Get<object>(held, "Spot"), "Fits");

        static void Switch(string name, bool on) => GameType("GodMode").GetProperty(name, Members).SetValue(null, on);

        [TearDown]
        public void ResetTools()
        {
            if (held != null)
                Call(held, "CancelPlacement");
            Switch("Enabled", false);
            Switch("ProtectCity", false);
        }

        IEnumerator HoldFire()
        {
            Switch("Enabled", true);
            Call(Game, "AddGamePoints", 10);
            if (Home.GetComponent<RowDepthStyle>() is { } style)
                BuildRowSelection.Active.Select(style.Row);
            var controller = Get<object>(GameType("CameraRig"), "Controller");
            controller.GetType().GetMethod("FocusOn", new[] { typeof(Vector2) }).Invoke(controller, new object[] { Centre });
            yield return null;
            yield return null;
            var card = Object.FindObjectsByType(GameType("DragObjectToWorld")).Cast<Component>()
                .Single(one => one.transform.parent.name == "Fire Button");
            finger = System.Activator.CreateInstance(GameType("ObjectSpawner").GetField("SpawnFinger").FieldType);
            PointAt(Centre);
            Call(card, "BeginPlacement", finger);
            held = Get<Component>(card, "placement");
            yield return null;
            yield return null;
        }

        void PointAt(Vector2 point) =>
            finger.GetType().GetField("ScreenPosition").SetValue(finger, (Vector2)Camera.main.WorldToScreenPoint(point));

        [UnityTest]
        public IEnumerator TheFireStartsOnReleaseAndCostsThreeEvenOnALethalHit([Values(true, false)] bool lethal)
        {
            yield return HoldFire();
            int before = Points;
            PointAt(Centre);
            if (lethal)
                Set(Home, "Health", .001f);
            Assert.IsFalse(Get<bool>(Home, "IsOnFire"));
            Call(held, "Place");
            Assert.AreEqual(before - 3, Points);
            Assert.IsTrue(Get<bool>(Home, lethal ? "destroyed" : "IsOnFire"));
        }

        [UnityTest]
        public IEnumerator AHouseThatAppearsDuringTheDragCanCatchFire()
        {
            yield return HoldFire();
            yield return PlaceHome(Middle(Here) + 2f);
            if (Made.GetComponent<RowDepthStyle>() is { } style)
                BuildRowSelection.Active.Select(style.Row);
            PointAt(Get<SpriteRenderer>(Made, "Facade").bounds.center);
            int before = Points;
            Call(held, "Place");
            Assert.IsTrue(Get<bool>(Made, "IsOnFire"));
            Assert.AreEqual(before - 3, Points);
        }

        [UnityTest]
        public IEnumerator MovingOffTheBuildingOrTurningProtectionOnRefusesForFree()
        {
            yield return HoldFire();
            int before = Points;
            PointAt(Frame.Center);
            Call(held, "Place");
            Assert.IsFalse(Fits);
            PointAt(Centre);
            Switch("ProtectCity", true);
            Call(held, "Place");
            Assert.IsFalse(Fits);
            Assert.IsFalse(Get<bool>(Home, "IsOnFire"));
            Assert.AreEqual(before, Points);
        }

        [UnityTest]
        public IEnumerator HidingEventsCancelsTheHeldCard()
        {
            yield return HoldFire();
            int before = Points;
            Switch("Enabled", false);
            yield return null;
            yield return null;
            Assert.IsTrue(held == null);
            Assert.IsFalse(Get<bool>(Home, "IsOnFire"));
            Assert.AreEqual(before, Points);
        }
    }
}
#endif
