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
    public class BuildingRepairTests
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

        static readonly Type BuildingType = Type.GetType("Buildings.Building, Assembly-CSharp", true);
        static readonly Type GameType = Type.GetType("GameHandler, Assembly-CSharp", true);

        GameObject house;
        Component building;
        object game;

        float Health
        {
            get => (float)BuildingType.GetField("Health").GetValue(building);
            set => BuildingType.GetField("Health").SetValue(building, value);
        }

        int Points
        {
            get => (int)GameType.GetField("gamePoints").GetValue(game);
            set => GameType.GetField("gamePoints").SetValue(game, value);
        }

        bool UnderRepair => (bool)BuildingType.GetProperty("IsUnderRepair", Any).GetValue(building);

        bool TryRepair() => (bool)BuildingType.GetMethod("TryRepair", Any).Invoke(building, new[] { game });

        bool HasScaffold => house.GetComponentsInChildren<MeshFilter>()
            .Any(mesh => mesh.name == "Repair scaffold" && mesh.sharedMesh.vertexCount > 0);

        IEnumerator Place(string path)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            game = GameType.GetField("Instance", Any)?.GetValue(null) ?? GameType.GetProperty("Instance", Any).GetValue(null);
            house = Object.Instantiate(Resources.Load<GameObject>("Buildings/" + path));
            yield return null;
            building = house.GetComponent(BuildingType);
            Points = 10;
        }

        [TearDown]
        public void Restore()
        {
            Time.timeScale = 1;
            Object.Destroy(house);
        }

        [Test]
        public void TheSheetingHidesEveryCrackAndWindow()
        {
            Type Named(string name) => Type.GetType($"Buildings.{name}, Assembly-CSharp", true);
            var heavy = Enum.Parse(Named("DamageStage"), "Heavy");
            foreach (var prefab in Resources.LoadAll<GameObject>("Buildings").Where(one => one.GetComponent(BuildingType) != null && one.GetComponent("Bridge") == null))
            {
                var facade = (SpriteRenderer)BuildingType.GetProperty("Facade", Any).GetValue(prefab.GetComponent(BuildingType));
                var size = (Vector2)facade.localBounds.size;
                var map = Named("FacadeMap").GetMethod("For", Any).Invoke(null, new object[] { facade.sprite.name });
                var cover = (Rect)Named("WorkScaffold").GetMethod("CoverOf", Any).Invoke(null, new[] { map, size });
                var pattern = Named("CrackPattern").GetMethod("Create", Any).Invoke(null, new[] { map, size, 7 });
                var cracks = (IEnumerable<Rect>)pattern.GetType().GetMethod("Cells", Any).Invoke(pattern, new[] { heavy });
                var windows = (IEnumerable<Rect>)map.GetType().GetProperty("Windows", Any).GetValue(map);
                foreach (var part in cracks.Concat(windows))
                    Assert.IsTrue(cover.Contains(part.min) && cover.Contains(part.max), facade.sprite.name);
            }
        }

        [UnityTest]
        public IEnumerator LightDamageCostsOnePointAndHealsOverFiveSeconds()
        {
            yield return Place("SmallHouses/Building_Small_001");
            Assert.IsFalse(TryRepair(), "Nothing to repair");
            Health = 25;
            Assert.IsTrue(TryRepair());
            Assert.AreEqual(9, Points);
            Assert.IsFalse(TryRepair(), "Already under repair");
            Assert.AreEqual(9, Points);
            yield return new WaitForSeconds(2.5f);
            Assert.That(Health, Is.InRange(35f, 40f));
            Assert.IsTrue(HasScaffold);
            Assert.IsTrue((bool)BuildingType.GetProperty("Ready", Any).GetValue(building), "Stays open");
            yield return new WaitForSeconds(2.8f);
            Assert.AreEqual(50, Health);
            Assert.IsFalse(UnderRepair);
            yield return new WaitForSeconds(2);
            Assert.IsFalse(HasScaffold);
        }

        [UnityTest]
        public IEnumerator HeavyDamageCostsTwoPointsAndTakesTenSeconds()
        {
            yield return Place("SmallHouses/Building_Small_001");
            Health = 10;
            Points = 1;
            Assert.IsFalse(TryRepair(), "Too expensive");
            Assert.AreEqual(1, Points);
            Points = 2;
            Assert.IsTrue(TryRepair());
            Assert.AreEqual(0, Points);
            Time.timeScale = 4;
            yield return new WaitForSeconds(9);
            Assert.IsTrue(UnderRepair);
            yield return new WaitForSeconds(1.6f);
            Assert.AreEqual(50, Health);
            Assert.IsFalse(UnderRepair);
        }

        [UnityTest]
        public IEnumerator AHitDuringRepairRestartsTheClock()
        {
            yield return Place("SmallHouses/Building_Small_001");
            Health = 49;
            Assert.IsTrue(TryRepair());
            yield return new WaitForSeconds(1);
            house.SendMessage("TakeDamage", 40f);
            Time.timeScale = 4;
            yield return new WaitForSeconds(9);
            Assert.IsTrue(UnderRepair);
            yield return new WaitForSeconds(1.6f);
            Assert.AreEqual(50, Health);
        }

        [UnityTest]
        public IEnumerator FirePausesRepairAndFinishingMendsTheWindows()
        {
            yield return Place("SmallHouses/Building_Small_001");
            Health = 30;
            Assert.IsTrue(TryRepair());
            house.SendMessage("StartFire");
            yield return new WaitForSeconds(4.5f);
            Assert.Less(Health, 30, "Fire hurts and repair waits");
            Assert.IsTrue(UnderRepair);
            Assert.AreEqual("Broken", FirstWindow());
            house.SendMessage("StopFire");
            yield return new WaitForSeconds(6.5f);
            Assert.AreEqual(50, Health);
            Assert.AreEqual("Intact", FirstWindow());
        }

        [UnityTest]
        public IEnumerator RepairCannotStartDuringAFireAndEndsWithTheBuilding()
        {
            yield return Place("SmallHouses/Building_Small_001");
            Health = 30;
            house.SendMessage("StartFire");
            Assert.IsFalse(TryRepair());
            Assert.AreEqual(10, Points);
            house.SendMessage("StopFire");
            Assert.IsTrue(TryRepair());
            house.SendMessage("TakeDamage", 1000f);
            yield return null;
            yield return null;
            Assert.IsFalse(UnderRepair);
            Assert.IsFalse(HasScaffold);
            Assert.LessOrEqual(Health, 0);
        }

        [UnityTest]
        public IEnumerator AShopUnderRepairKeepsSellingButCannotChange()
        {
            yield return Place("Special/Building_Normal_Store_Barber");
            var type = building.GetType();
            var branch = type.GetProperty("Branch", Any).GetValue(building);
            var choices = (IEnumerable)branch.GetType().GetProperty("Choices", Any).GetValue(branch);
            var next = choices.Cast<object>().First(choice =>
                (bool)type.GetMethod("Offers", Any).Invoke(building, new[] { choice }));
            bool Upgrade() => (bool)type.GetMethod("TryUpgrade", Any).Invoke(building, new[] { next, null });
            bool open = (bool)type.GetProperty("Open", Any).GetValue(building);

            Health = 30;
            Assert.IsTrue(TryRepair());
            Assert.AreEqual(open, type.GetProperty("Open", Any).GetValue(building));
            Assert.IsFalse(Upgrade());
            yield return new WaitForSeconds(5.3f);
            Assert.AreEqual(open, Upgrade());
        }

        string FirstWindow()
        {
            var openings = BuildingType.GetProperty("Openings", Any).GetValue(building);
            return openings.GetType().GetMethod("GetWindow", Any).Invoke(openings, new object[] { 0 }).ToString();
        }
    }
}
#endif
