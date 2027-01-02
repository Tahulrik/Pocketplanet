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
    public class BuildingWealthTests
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

        static Type Game(string name) => Type.GetType(name + ", Assembly-CSharp", true);
        static object Call(object target, string name, params object[] values) =>
            target.GetType().GetMethod(name, Any).Invoke(target, values);
        static object Read(object target, string name) => target.GetType().GetProperty(name, Any).GetValue(target);
        static object NewWealth() => Activator.CreateInstance(Game("Buildings.BuildingWealth"));
        static float Value(object wealth) => (float)Read(wealth, "Value");
        static string Level(object wealth) => Read(wealth, "Level").ToString();

        static void Follow(object wealth, float points, int seconds, bool recovers = false)
        {
            for (int i = 0; i < seconds; i++)
                Call(wealth, "Follow", points, 1f, recovers);
        }

        [Test]
        public void ItMovesGraduallyToWhatItStandsFor()
        {
            var wealth = NewWealth();
            Assert.AreEqual("Modest", Level(wealth));
            Follow(wealth, 100, 15);
            Assert.AreEqual(30, Value(wealth), .01f);
            Assert.AreEqual("Comfortable", Level(wealth));
            Follow(wealth, 100, 60);
            Assert.AreEqual(100, Value(wealth));
            Assert.AreEqual("Wealthy", Level(wealth));
            Assert.IsFalse((bool)Read(wealth, "CanRise"));
        }

        [Test]
        public void EventsAddUpAndFillInOverTime()
        {
            var wealth = NewWealth();
            Call(wealth, "Lower");
            Call(wealth, "Lower");
            Assert.AreEqual(10, Value(wealth));
            Follow(wealth, 10, 30);
            Assert.AreEqual(-30, Value(wealth), .01f);
            Follow(wealth, 10, 31);
            Assert.AreEqual(-70, Value(wealth), .01f);
            Call(wealth, "Lower");
            Assert.IsFalse((bool)Read(wealth, "CanFall"));
            Follow(wealth, 10, 31);
            Assert.AreEqual(-100, Value(wealth), .01f);
            Call(wealth, "Raise");
            Follow(wealth, 10, 31);
            Assert.AreEqual("Poor", Level(wealth));
        }

        [Test]
        public void ABadDayWearsOff_OnlyWithinTheBudget()
        {
            var wealth = NewWealth();
            Call(wealth, "Lower");
            Follow(wealth, 10, 400);
            Assert.AreEqual(-30, Value(wealth), .01f);
            Follow(wealth, 10, 180, true);
            Assert.AreEqual(-10, Value(wealth), .1f);
            Follow(wealth, 10, 181, true);
            Assert.AreEqual(10, Value(wealth), .01f);
        }

        [UnityTest]
        public IEnumerator BudgetEventsMoveWealth()
        {
            yield return LoadCity();
            var bank = Object.FindAnyObjectByType(Game("BankEventHandler"));
            ResetWealth();
            Call(bank, "SimulateDay", 2);
            Assert.AreEqual(1, Settling(), "One building gains");
            StringAssert.Contains("Wealth up: 1", (string)Read(bank, "Outcome"));
            yield return LoadCity();
            bank = Object.FindAnyObjectByType(Game("BankEventHandler"));
            ResetWealth();
            Call(bank, "SimulateDay", 25);
            Assert.GreaterOrEqual(Settling(), 2, "Half the buildings lose");
            StringAssert.Contains("Wealth down", (string)Read(bank, "Outcome"));
        }

        // Loading the city already plays today's bank day, which may change wealth.
        static void ResetWealth()
        {
            foreach (var building in Object.FindObjectsByType(Game("Buildings.Building")))
                Game("Buildings.Building").GetProperty("Wealth", Any).SetValue(building, NewWealth());
        }

        static int Settling() => Object.FindObjectsByType(Game("Buildings.Building"))
            .Count(building => IsPushed(Read(building, "Wealth")));

        static bool IsPushed(object wealth) => Mathf.Abs((float)wealth.GetType().GetField("push", Any).GetValue(wealth)) > 20f;

        [UnityTest]
        public IEnumerator AnUpgradedHomeKeepsItsWealth()
        {
            yield return LoadCity();
            var home = GameObject.Find("Building_Small_001").GetComponent(Game("Buildings.Building"));
            var wealth = Read(home, "Wealth");
            Call(wealth, "Set", 90f);
            var game = Game("GameHandler").GetField("Instance", Any).GetValue(null);
            var handler = game.GetType().GetField("ConstructionHandler").GetValue(game);
            var medium = Resources.Load<GameObject>("Buildings/MediumHouses/Building_Medium");
            Assert.IsTrue((bool)Call(handler, "UpgradeSelectedBuilding", home, medium));
            Call(Read(home, "Work"), "End", true);
            yield return null;
            Assert.AreEqual("Medium", home.GetType().GetField("buildingSize", Any).GetValue(home).ToString());
            Assert.AreSame(wealth, Read(home, "Wealth"));
        }

        [Test]
        public void AnOlderSaveKeepsItsLookAndLevel([Values(0, .5f, 1, 1.9f, 2, 2.5f, 3, 4)] float levels)
        {
            var saved = Activator.CreateInstance(Game("Saving.SavedValues"));
            saved.GetType().GetMethod("Set", new[] { typeof(string), typeof(float) }).Invoke(saved, new object[] { "wealth", levels });
            var wealth = NewWealth();
            Call(wealth, "Load", saved);
            Assert.AreEqual(levels, (float)Read(wealth, "Look"), .001f);
            Assert.GreaterOrEqual((int)Read(wealth, "Level"), Mathf.FloorToInt(levels));
        }

        static IEnumerator LoadCity()
        {
            yield return TestTown.Load();
            yield return null;
            yield return null;
            yield return null;
        }

        [TearDown]
        public void ResetTime() => Time.timeScale = 1;
    }
}
#endif
