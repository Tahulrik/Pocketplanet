#if UNITY_EDITOR
using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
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
            Assert.GreaterOrEqual(before, 0, "A new city starts on the good side");

            Call(mood, "Feel", -75, 100);
            Assert.AreEqual(happiness - 75, Read(resident, "Happiness"), "Everybody feels it");
            Call(mood, "Refresh");
            Assert.AreEqual((Convert.ToSingle(Read(mood, "Average")) + 20) / 80, PlanetMood, .001f, "So does the planet");
            Assert.Less(PlanetMood, -.3f);
        }

        [UnityTest]
        public IEnumerator ABankDayIsFeltOnce()
        {
            yield return LoadCity();
            int before = (int)Read(resident, "Happiness");
            Assert.IsTrue((bool)Call(bank, "SimulateDay", 1));
            Assert.AreEqual(before + 5, Read(resident, "Happiness"), "On budget");
            Assert.IsTrue((bool)Call(bank, "SimulateDay", 3));
            Assert.AreEqual(before, Read(resident, "Happiness"), "Over budget");
        }

        [UnityTest]
        public IEnumerator LosingTheLastResidentsDoesNotBrightenThePlanet()
        {
            yield return LoadCity();
            Assert.IsTrue((bool)Call(bank, "SimulateDay", 1));
            foreach (var person in Object.FindObjectsByType(Game("Citizens.PersonMood")))
                person.GetType().GetField("happiness", Any).SetValue(person, -100);
            Call(mood, "Refresh");
            float gloomy = PlanetMood;
            Assert.Less(gloomy, 0);
            foreach (var person in Object.FindObjectsByType(Game("Citizens.Citizen_Civilian")))
                Object.DestroyImmediate(((Component)person).gameObject);
            Call(mood, "Refresh");
            Assert.AreEqual(gloomy, PlanetMood, .001f);
        }

        [Test]
        public void NothingLooksBadBeforeMinusTwenty([Values(-20, -5, 0, 10)] int value) => Assert.AreEqual(0, Look(value));

        [Test]
        public void TheLookReachesBothEnds()
        {
            Assert.Less(Look(-21), 0);
            Assert.AreEqual(-1, Look(-100));
            Assert.Greater(Look(11), 0);
            Assert.AreEqual(1, Look(60));
        }

        [UnityTest]
        public IEnumerator AnOlderSaveKeepsItsDistanceFromTheStart()
        {
            yield return LoadCity();
            foreach (var (old, now) in new[] { (50, 10), (100, 60), (0, -40) })
            {
                var saved = Activator.CreateInstance(Game("Saving.SavedValues"));
                saved.GetType().GetMethod("Set", new[] { typeof(string), typeof(int) }).Invoke(saved, new object[] { "happiness", old });
                Call(resident, "Load", saved);
                Assert.AreEqual(now, resident.GetType().GetField("happiness", Any).GetValue(resident));
            }
        }

        static float Look(float value) => (float)Game("CityScale").GetMethod("Look", Any).Invoke(null, new object[] { value, 60f });

        IEnumerator LoadCity()
        {
            yield return TestTown.Load();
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
