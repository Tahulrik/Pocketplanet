#if UNITY_EDITOR
using System;
using System.Collections;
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

        static void Pass(object wealth, string how, int seconds)
        {
            for (int i = 0; i < seconds; i++)
                Call(wealth, how, 1f);
        }

        [Test]
        public void GrowthIsGradualAndStopsAtTheTop()
        {
            var wealth = NewWealth();
            Assert.AreEqual("Modest", Level(wealth));
            Pass(wealth, "Grow", 60);
            Assert.AreEqual(2.5f, Value(wealth), .01f);
            Pass(wealth, "Grow", 62);
            Assert.AreEqual("Comfortable", Level(wealth));
            Pass(wealth, "Grow", 500);
            Assert.AreEqual(4f, Value(wealth));
            Assert.IsFalse((bool)Read(wealth, "CanRise"));
        }

        [Test]
        public void EventsAddUpAndFillInOverTime()
        {
            var wealth = NewWealth();
            Call(wealth, "Lower");
            Call(wealth, "Lower");
            Assert.AreEqual(2f, Value(wealth));
            Assert.IsFalse((bool)Read(wealth, "CanFall"));
            Pass(wealth, "Settle", 30);
            Assert.AreEqual(1f, Value(wealth), .01f);
            Pass(wealth, "Settle", 31);
            Assert.AreEqual(0f, Value(wealth));
            Assert.IsFalse((bool)Read(wealth, "IsSettling"));
            Call(wealth, "Raise");
            Pass(wealth, "Settle", 31);
            Assert.AreEqual("Poor", Level(wealth));
        }

        [Test]
        public void ABadDayTakesExactlyOneLevel()
        {
            var wealth = NewWealth();
            Pass(wealth, "Grow", 60);
            Call(wealth, "Lower");
            Pass(wealth, "Settle", 31);
            Assert.AreEqual(1.5f, Value(wealth), .01f);
            Assert.AreEqual("Poor", Level(wealth));
        }

        [UnityTest]
        public IEnumerator NeighboursHappinessAndBudgetDecideGrowth()
        {
            yield return LoadCity();
            var bank = Object.FindAnyObjectByType(Game("BankEventHandler"));
            Assert.IsTrue((bool)Call(bank, "SimulateDay", 1), "Within budget");
            var growth = Object.FindAnyObjectByType(Game("Buildings.WealthGrowth"));
            ((Behaviour)growth).enabled = false;
            ResetWealth();
            var home = GameObject.Find("Building_Small_001").GetComponent(Game("Buildings.Building"));
            var residents = (IList)home.GetType().GetField("Inhabitants").GetValue(home);
            for (float wait = 0; residents.Count == 0 && wait < 3; wait += Time.deltaTime)
                yield return null;
            var mood = ((GameObject)residents[0]).GetComponent("PersonMood");
            var happiness = mood.GetType().GetField("happiness", Any);

            happiness.SetValue(mood, 90);
            float before = Value(Read(home, "Wealth"));
            Call(growth, "Advance", 12f);
            Assert.AreEqual(before + .1f, Value(Read(home, "Wealth")), .001f, "Two services and happy");

            happiness.SetValue(mood, 20);
            before = Value(Read(home, "Wealth"));
            Call(growth, "Advance", 12f);
            Assert.AreEqual(before, Value(Read(home, "Wealth")), "Unhappy");

            happiness.SetValue(mood, 90);
            var lonely = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"))
                .GetComponent(Game("Buildings.Building"));
            yield return null;
            lonely.transform.position = home.transform.position * 5;
            before = Value(Read(lonely, "Wealth"));
            Call(growth, "Advance", 12f);
            Assert.AreEqual(before, Value(Read(lonely, "Wealth")), "No services in range");
            Object.Destroy(lonely.gameObject);

            Assert.IsTrue((bool)Call(bank, "SimulateDay", 3), "Over budget");
            before = Value(Read(home, "Wealth"));
            bool settling = (bool)Read(Read(home, "Wealth"), "IsSettling");
            Assert.IsFalse(settling);
            Call(growth, "Advance", 12f);
            Assert.AreEqual(before, Value(Read(home, "Wealth")), "Over budget");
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
            .Count(building => (bool)Read(Read(building, "Wealth"), "IsSettling"));

        [UnityTest]
        public IEnumerator AnUpgradedHomeKeepsItsWealth()
        {
            yield return LoadCity();
            var home = GameObject.Find("Building_Small_001").GetComponent(Game("Buildings.Building"));
            var wealth = Read(home, "Wealth");
            Pass(wealth, "Grow", 200);
            var game = Game("GameHandler").GetField("Instance", Any).GetValue(null);
            var handler = game.GetType().GetField("ConstructionHandler").GetValue(game);
            var medium = Resources.Load<GameObject>("Buildings/MediumHouses/Building_Medium");
            Assert.IsTrue((bool)Call(handler, "UpgradeSelectedBuilding", home, medium));
            Time.timeScale = 10;
            object replacement = null;
            for (float wait = 0; replacement == null && wait < 60; wait += Time.deltaTime)
            {
                yield return null;
                replacement = Object.FindObjectsByType(Game("Buildings.Building"))
                    .FirstOrDefault(b => b != home && ReferenceEquals(Read(b, "Wealth"), wealth));
            }
            Time.timeScale = 1;
            Assert.IsNotNull(replacement);
        }

        static IEnumerator LoadCity()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            yield return null;
            yield return null;
        }

        [TearDown]
        public void ResetTime() => Time.timeScale = 1;
    }
}
#endif
