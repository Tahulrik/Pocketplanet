#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
    public class FacadeOpeningTests
    {
        const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        static T Get<T>(object target, string name) =>
            (T)target.GetType().GetProperty(name, Instance).GetValue(target);

        [Test]
        public void EveryBuildingHasSeparateWindowsAndADoorInsideItsArtwork()
        {
            var building = Type.GetType("Buildings.Building, Assembly-CSharp", true);
            var lookup = Type.GetType("Buildings.FacadeMap, Assembly-CSharp", true).GetMethod("For");
            var prefabs = Resources.LoadAll<GameObject>("Buildings").Where(one => one.GetComponent(building) != null && one.GetComponent("Bridge") == null).ToArray();
            Assert.IsNotEmpty(prefabs);
            foreach (var prefab in prefabs)
            {
                var facade = Get<SpriteRenderer>(prefab.GetComponent(building), "Facade");
                var art = facade.sprite.name;
                var map = lookup.Invoke(null, new object[] { art });
                Assert.NotNull(map, art);
                var windows = Get<IReadOnlyList<Rect>>(map, "Windows");
                Assert.IsNotEmpty(windows, art);
                var door = Get<Rect>(map, "Door");
                var size = facade.localBounds.size;
                CheckRect(door, size, art);
                for (int i = 0; i < windows.Count; i++)
                {
                    var pane = windows[i];
                    CheckRect(pane, size, art);
                    pane.xMin += .0001f;
                    pane.xMax -= .0001f;
                    Assert.IsFalse(pane.Overlaps(door), art);
                    for (int j = 0; j < i; j++)
                        Assert.IsFalse(pane.Overlaps(windows[j]), art);
                }
            }
        }

        static void CheckRect(Rect rect, Vector2 size, string art)
        {
            Assert.Greater(rect.width, 0, art);
            Assert.Greater(rect.height, 0, art);
            Assert.GreaterOrEqual(rect.xMin, 0, art);
            Assert.GreaterOrEqual(rect.yMin, 0, art);
            Assert.LessOrEqual(rect.xMax, size.x + .001f, art);
            Assert.LessOrEqual(rect.yMax, size.y + .001f, art);
        }

        [UnityTest]
        public IEnumerator ChangingTradeReplacesTheOpeningsBeforeAbandonment()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            var shop = Object.Instantiate(Resources.Load<GameObject>("Buildings/Special/Building_Normal_Store_Hardware"));
            yield return null;
            var store = shop.GetComponent("Building_Normal_Service_Store");
            var old = Get<Component>(store, "Openings");
            var trades = Get<IEnumerable>(Get<object>(store, "Branch"), "Choices");
            var bakery = trades.Cast<object>().Single(trade => Get<string>(trade, "Name") == "Doughnuts");
            Assert.IsTrue((bool)store.GetType().GetMethod("TryUpgrade", Instance)
                .Invoke(store, new[] { bakery, null }));
            var work = store.GetType().GetField("conversion", Instance).GetValue(store);
            work.GetType().GetMethod("End", Instance).Invoke(work, new object[] { true });

            Assert.IsFalse(old.gameObject.activeSelf);
            var openings = Get<Component>(store, "Openings");
            var map = Get<object>(openings, "Map");
            Assert.AreEqual("Bakery", Get<string>(map, "BoardArt"));
            Assert.AreEqual(21, Get<IReadOnlyList<Rect>>(map, "Windows").Count);
            Assert.IsTrue((bool)store.GetType().GetMethod("TryAbandon", Instance).Invoke(store, null));
            Assert.IsTrue(Get<bool>(openings, "Closed"));
            var boards = openings.transform.parent.Find("Boarded windows").GetComponent<SpriteRenderer>();
            Assert.AreEqual("Bakery", boards.sprite.name);
            yield return null;
            var shade = openings.GetComponent<MeshFilter>().sharedMesh;
            var before = shade.colors32[0];
            float brightness = boards.color.r;
            var selection = Object.FindAnyObjectByType(Type.GetType(
                "PocketPlanet.Planet.BuildRowSelection, PocketPlanet.Planet", true));
            ((Component)selection).SendMessage("PushForward");
            yield return null;
            Assert.AreNotEqual(before.r, shade.colors32[0].r);
            Assert.AreEqual(before.r * boards.color.r / brightness, shade.colors32[0].r, 1.5f);
            Object.Destroy(shop);
        }

        [UnityTest]
        public IEnumerator HeatCracksThenBreaksTheFirstWindowAndExtinguishingKeepsTheDamage()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            var house = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"));
            yield return null;
            var building = house.GetComponent("Building_Normal_Residence");
            house.SendMessage("StartFire");
            var openings = Get<object>(building, "Openings");
            string Pane(int index) => openings.GetType().GetMethod("GetWindow")
                .Invoke(openings, new object[] { index }).ToString();

            Assert.AreEqual("Intact", Pane(0));
            yield return new WaitForSeconds(1.6f);
            Assert.AreEqual("Cracked", Pane(0));
            Assert.AreEqual("Intact", Pane(1));
            yield return new WaitForSeconds(2.8f);
            Assert.AreEqual("Broken", Pane(0));
            house.SendMessage("StopFire");
            yield return null;
            Assert.AreEqual("Broken", Pane(0));
            Assert.IsFalse(Get<bool>(openings, "Closed"));
            Object.Destroy(house);
        }
    }
}
#endif
