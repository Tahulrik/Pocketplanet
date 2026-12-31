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
    public class WallCrackTests
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

        static Type Game(string name) => Type.GetType($"Buildings.{name}, Assembly-CSharp", true);

        static T Get<T>(object target, string name) =>
            (T)target.GetType().GetProperty(name, Any).GetValue(target);

        static List<Rect> Cells(object pattern, string stage) =>
            ((IEnumerable<Rect>)pattern.GetType().GetMethod("Cells", Any)
                .Invoke(pattern, new[] { Enum.Parse(Game("DamageStage"), stage) })).ToList();

        [TestCase(100f, "Intact")]
        [TestCase(70f, "Intact")]
        [TestCase(69f, "Light")]
        [TestCase(35f, "Light")]
        [TestCase(34f, "Heavy")]
        [TestCase(0f, "Heavy")]
        public void HealthSetsTheDamageStage(float health, string stage)
        {
            var found = Game("BuildingDamage").GetMethod("StageFor", Any).Invoke(null, new object[] { health, 100f });
            Assert.AreEqual(stage, found.ToString());
        }

        [Test]
        public void EveryBuildingCracksOnItsWallsOnly()
        {
            var create = Game("CrackPattern").GetMethod("Create", Any);
            var lookup = Game("FacadeMap").GetMethod("For", Any);
            foreach (var prefab in Resources.LoadAll<GameObject>("Buildings").Where(one => one.GetComponent(Game("Building")) != null && one.GetComponent("Bridge") == null))
            {
                var facade = Get<SpriteRenderer>(prefab.GetComponent(Game("Building")), "Facade");
                var art = facade.sprite.name;
                var size = facade.localBounds.size;
                var map = lookup.Invoke(null, new object[] { art });
                var openings = Get<IReadOnlyList<Rect>>(map, "Windows").Append(Get<Rect>(map, "Door")).ToList();
                for (int seed = 0; seed < 20; seed++)
                {
                    var pattern = create.Invoke(null, new object[] { map, (Vector2)size, seed });
                    var light = Cells(pattern, "Light");
                    var heavy = Cells(pattern, "Heavy");

                    Assert.IsEmpty(Cells(pattern, "Intact"), art);
                    Assert.Greater(light.Count, 8, art);
                    Assert.Greater(heavy.Count, light.Count * 1.5f, art);
                    CollectionAssert.IsSubsetOf(light, heavy, art);
                    foreach (var cell in heavy)
                    {
                        Assert.IsFalse(openings.Any(cell.Overlaps), art);
                        Assert.IsTrue(cell.xMin >= 0 && cell.yMin >= 0 && cell.xMax <= size.x && cell.yMax <= size.y, art);
                    }
                }
            }
        }

        [UnityTest]
        public IEnumerator CracksAppearGrowAndStepBackWithHealth()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            var house = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"));
            yield return null;
            var health = Game("Building").GetField("Health");
            var building = house.GetComponent(Game("Building"));

            house.SendMessage("TakeDamage", 10f);
            yield return null;
            Assert.AreEqual(0, Drawn(house), "80% health");

            house.SendMessage("TakeDamage", 10f);
            yield return null;
            int light = Drawn(house);
            Assert.Greater(light, 0, "60% health");

            house.SendMessage("TakeDamage", 15f);
            yield return null;
            Assert.Greater(Drawn(house), light, "30% health");

            health.SetValue(building, 30f);
            yield return null;
            Assert.AreEqual(light, Drawn(house), "The same light cracks return");

            health.SetValue(building, 50f);
            yield return null;
            Assert.AreEqual(0, Drawn(house), "Full health");
            Object.Destroy(house);
        }

        static int Drawn(GameObject house) =>
            house.GetComponentsInChildren<MeshFilter>().Where(m => m.name == "Cracks").Sum(m => m.sharedMesh.vertexCount);
    }
}
#endif
