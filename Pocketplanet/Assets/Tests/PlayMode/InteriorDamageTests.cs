#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
    public class InteriorDamageTests
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

        static Type Game(string name) => Type.GetType(name + ", Assembly-CSharp", true);
        static object Call(object target, string name, params object[] values) =>
            target.GetType().GetMethod(name, Any).Invoke(target, values);
        static object Read(object target, string name) => target.GetType().GetProperty(name, Any).GetValue(target);

        static object Ledger(int seed) => Activator.CreateInstance(Game("Buildings.RoomDamage"), seed);
        static float[] Losses(object ledger, int rooms) =>
            Enumerable.Range(0, rooms).Select(room => (float)Call(ledger, "LossOf", room)).ToArray();

        [Test]
        public void RoomLossesAlwaysMatchTheMissingHealth([Values(1, 2, 3, 4)] int rooms, [NUnit.Framework.Range(0, 9)] int seed)
        {
            var ledger = Ledger(seed);
            foreach (float health in new[] { 60f, 53f, 41f, 40.5f, 12f, .01f, 0f, -900f, 30f, 60f })
            {
                Call(ledger, "Settle", rooms, health, 60f);
                var losses = Losses(ledger, rooms);
                Assert.AreEqual(60 - Mathf.Max(0, health), losses.Sum(), .02f, $"Health {health}");
                Assert.That(losses, Is.All.InRange(0f, 60f / rooms + .001f));
            }
        }

        [Test]
        public void AShopGainingARoomMovesTheExcessThere()
        {
            var ledger = Ledger(1);
            Call(ledger, "Settle", 1, 20f, 60f);
            Call(ledger, "Settle", 2, 20f, 60f);
            CollectionAssert.AreEqual(new[] { 30f, 10f }, Losses(ledger, 2));
            Call(ledger, "Settle", 1, 20f, 60f);
            CollectionAssert.AreEqual(new[] { 40f }, Losses(ledger, 1));
        }

        [Test]
        public void HitsReachEveryRoom()
        {
            var hit = Enumerable.Range(0, 60).Select(seed =>
            {
                var ledger = Ledger(seed);
                Call(ledger, "Settle", 4, 55f, 60f);
                return Array.FindIndex(Losses(ledger, 4), loss => loss > 0);
            });
            CollectionAssert.AreEquivalent(new[] { 0, 1, 2, 3 }, hit.Distinct());
        }

        [UnityTest]
        public IEnumerator EveryBuildingHasDamageableRooms()
        {
            yield return LoadCity();
            foreach (var prefab in Resources.LoadAll<GameObject>("Buildings"))
            {
                if (prefab.GetComponent(Game("Buildings.Building")) == null || prefab.GetComponent("Resort") != null || prefab.GetComponent("SubwayStation") != null || prefab.GetComponent("Terminal") != null || prefab.GetComponent("BunkerEntrance") != null || prefab.GetComponent("Bridge") != null || prefab.GetComponent("TimeMachine") != null)
                    continue;
                // Block Luthor's lair has no rooms yet.
                if (prefab.GetComponent("VillainLair") != null)
                    continue;
                var placed = Object.Instantiate(prefab);
                yield return null;
                var building = placed.GetComponent(Game("Buildings.Building"));
                int rooms = ((IEnumerable)Read(building, "InteriorRooms")).Cast<object>().Count();
                Assert.Greater(rooms, 0, prefab.name);
                if (!(bool)Read(building, "TakesDamage"))
                {
                    Object.Destroy(placed);
                    continue;
                }
                float health = (float)building.GetType().GetField("MaxHealth").GetValue(building);
                Call(building, "TakeDamage", health * .9f);
                Assert.IsTrue(Enumerable.Range(0, rooms).Any(room =>
                    Call(building, "StageOfRoom", room).ToString() == "Heavy"), prefab.name);
                building.GetType().GetField("Health").SetValue(building, health);
                Assert.IsTrue(Enumerable.Range(0, rooms).All(room =>
                    Call(building, "StageOfRoom", room).ToString() == "Intact"), prefab.name + " repaired");
                Object.Destroy(placed);
                yield return null;
            }
        }

        [UnityTest]
        public IEnumerator AHitAfterRepairLandsInOneRoom()
        {
            yield return LoadCity();
            var house = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"));
            yield return null;
            var building = house.GetComponent(Game("Buildings.Building"));
            Call(building, "TakeDamage", 40f);
            building.GetType().GetField("Health").SetValue(building, 50f);
            Call(building, "TakeDamage", 20f);
            var stages = Enumerable.Range(0, 2).Select(room => Call(building, "StageOfRoom", room).ToString()).ToList();
            Assert.AreEqual(1, stages.Count(stage => stage == "Heavy"));
            Assert.AreEqual(1, stages.Count(stage => stage == "Intact"));
            Object.Destroy(house);
        }

        [UnityTest]
        public IEnumerator DamagedHomesLowerTheirResidentsHappiness()
        {
            yield return LoadCity();
            var house = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"));
            var building = house.GetComponent(Game("Buildings.Building"));
            var residents = (IList)building.GetType().GetField("Inhabitants").GetValue(building);
            for (float wait = 0; residents.Count == 0 && wait < 3; wait += Time.deltaTime)
                yield return null;
            Assert.Greater(residents.Count, 0, "Residents moved in");
            var mood = ((GameObject)residents[0]).GetComponent("PersonMood");
            var health = building.GetType().GetField("Health");
            Assert.IsTrue((bool)Call(Object.FindAnyObjectByType(Game("BankEventHandler")), "SimulateDay", 1));
            int whole = (int)Read(mood, "Happiness");
            health.SetValue(building, 30f);
            Notice(mood, 1);
            Assert.AreEqual(whole - 5, Read(mood, "Happiness"), "Damaged");
            Notice(mood, 500);
            Assert.AreEqual(whole - 5, Read(mood, "Happiness"), "It goes on, and costs nothing more");
            health.SetValue(building, 10f);
            Notice(mood, 1);
            Assert.AreEqual(whole - 10, Read(mood, "Happiness"), "Wrecked");
            health.SetValue(building, 50f);
            Notice(mood, 1);
            health.SetValue(building, 30f);
            Notice(mood, 1);
            Assert.AreEqual(whole - 10, Read(mood, "Happiness"), "Repaired for a moment only");
            health.SetValue(building, 50f);
            Notice(mood, 121);
            health.SetValue(building, 30f);
            Notice(mood, 1);
            Assert.AreEqual(whole - 15, Read(mood, "Happiness"), "Damaged anew");
            Object.Destroy(house);
        }

        static void Notice(object mood, float seconds)
        {
            var life = mood.GetType().GetField("life", Any).GetValue(mood);
            Call(mood, "Suffer", (int)Call(life, "NoticeTroubles", seconds));
        }

        static IEnumerator LoadCity()
        {
            yield return TestTown.Load();
            yield return null;
        }
    }
}
#endif
