#if UNITY_EDITOR
using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
    public class CityMoodTests
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

        static Type Game(string name) => Type.GetType(name + ", Assembly-CSharp", true);
        static object Call(object target, string name, params object[] values) =>
            target.GetType().GetMethod(name, Any).Invoke(target, values);
        static object Read(object target, string name) => target.GetType().GetProperty(name, Any).GetValue(target);
        static float PlanetMood => PlanetHost.Active.GetComponent<ManualMoodSource>().TargetMood;

        object bank;
        object mood;
        object resident;

        [UnityTest]
        public IEnumerator EachBudgetDayAddsOrTakesFiveUpToTheCap()
        {
            yield return LoadCity();
            var replay = Read(bank, "Current");
            foreach (var (day, morale) in new[] { (1, 5), (2, 10), (3, 5), (9, -25), (17, 15), (281, -50), (1, 5) })
            {
                Call(replay, "Seek", day);
                Assert.AreEqual(morale, Read(replay, "Morale"), $"Day {day}");
            }
        }

        [UnityTest]
        public IEnumerator ThePlanetFollowsItsResidents()
        {
            yield return LoadCity();
            Assert.IsTrue((bool)Call(bank, "SimulateDay", 1));
            int happiness = (int)Read(resident, "Happiness");
            Call(mood, "Refresh");
            float before = PlanetMood;
            Assert.AreEqual((Convert.ToSingle(Read(mood, "Average")) - 50) / 50, before, .001f);

            mood.GetType().GetProperty("BudgetMorale").SetValue(mood, -25);
            Assert.AreEqual(happiness - 30, Read(resident, "Happiness"), "Every resident feels the budget");
            Call(mood, "Refresh");
            Assert.AreEqual(before - .6f, PlanetMood, .001f, "So does the planet");
        }

        [UnityTest]
        public IEnumerator LosingTheLastResidentsDoesNotBrightenThePlanet()
        {
            yield return LoadCity();
            Assert.IsTrue((bool)Call(bank, "SimulateDay", 1));
            foreach (var person in Object.FindObjectsByType(Game("Citizens.PersonMood")))
                person.GetType().GetField("happiness", Any).SetValue(person, 0);
            Call(mood, "Refresh");
            float gloomy = PlanetMood;
            Assert.Less(gloomy, 0);
            foreach (var person in Object.FindObjectsByType(Game("Citizens.Citizen_Civilian")))
                Object.DestroyImmediate(((Component)person).gameObject);
            Call(mood, "Refresh");
            Assert.AreEqual(gloomy, PlanetMood, .001f);
        }

        IEnumerator LoadCity()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            Component person = null;
            for (float wait = 0; person == null && wait < 3; wait += Time.deltaTime)
            {
                yield return null;
                person = (Component)Object.FindAnyObjectByType(Game("Citizens.Citizen_Civilian"));
            }
            Assert.IsNotNull(person, "Somebody lives here");
            yield return null;
            resident = person.GetComponent("PersonMood");
            bank = Object.FindAnyObjectByType(Game("BankEventHandler"));
            mood = Object.FindAnyObjectByType(Game("Citizens.CityMood"));
        }
    }
}
#endif
