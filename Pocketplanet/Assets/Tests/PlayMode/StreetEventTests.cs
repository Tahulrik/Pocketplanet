#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class StreetEventTests : TownTest
    {
        static object Infection(Component person) => Get<object>(person, "Sickness");
        static bool Infect(Component person, bool severe = false) =>
            (bool)Call(GameType("Citizens.ZombieSickness"), "Infect", person, severe);

        Component[] walkers;

        IEnumerator Gather()
        {
            yield return StreetOfHomes();
            yield return Until(() => (walkers = People("Citizen_Civilian").Where(person =>
                (bool)Call(GameType("Citizens.ZombieSickness"), "Susceptible", person)).Take(3).ToArray()).Length == 3, 120);
            foreach (var person in walkers)
                Put(person, Middle(Here));
        }

        [UnityTest]
        public IEnumerator EvenSevereCasesCannotPassItOnImmediately([Values(false, true)] bool severe)
        {
            yield return Gather();
            var first = walkers[0];
            Assert.IsTrue(Infect(first, severe));
            var sickness = Infection(first);
            Assert.AreEqual(-100, Get<int>(Get<Component>(first, "mood"), "Happiness"));
            Assert.IsFalse((bool)Call(GameType("Citizens.Actions.TalkPartner"), "IsFree", first));
            Call(sickness, "Walk");
            Assert.AreEqual(1, walkers.Count(one => Infection(one) != null));
            Set(sickness, "contagiousAt", 0f);
            Call(sickness, "Walk");
            var second = walkers.Skip(1).Single(one => Infection(one) != null);
            Call(Infection(second), "Walk");
            Call(sickness, "Walk");
            Assert.AreEqual(2, walkers.Count(one => Infection(one) != null));
            Assert.AreEqual(severe ? 15 : 45, Get<float>(Infection(second), "contagiousAt") - Time.time, .01f);
        }

        [UnityTest]
        public IEnumerator OnlyCompletingTreatmentCuresTheResident()
        {
            yield return Gather();
            var first = walkers[0];
            var home = Get<Component>(first, "HomeBuilding");
            Assert.IsTrue(Infect(first));
            float health = Get<float>(Get<Component>(first, "stats"), "Health");
            Call(Infection(first), "KnockOut");
            Assert.AreEqual("Incapacitated", StatusOf(first));
            Assert.IsNotNull(Infection(first));
            var ward = Make("Buildings.HospitalWard", Home);
            Call(ward, "Admit", first);
            Call(ward, "Tick", 14f);
            Assert.IsNotNull(Infection(first));
            var record = Make("Saving.SavedValues");
            Call(first, "Save", record);
            Assert.AreEqual(1, Call(record, "Whole", "infection", 0));
            Assert.AreEqual(health, Call(record, "Number", "health", -1f));
            Assert.IsTrue((bool)Call(record, "Flag", "knockedOut"));
            Call(ward, "Tick", 2f);
            Assert.IsNull(Infection(first));
            Assert.AreEqual("Alive", StatusOf(first));
            Assert.AreSame(home, Get<Component>(first, "HomeBuilding"));
        }

        [UnityTest]
        public IEnumerator TheWerewolfFrightensAWalkerOnlyAtNight()
        {
            yield return Gather();
            var first = walkers[0];
            var wolf = Make("Citizens.Werewolf", first);
            var clock = Call(GameType("Buildings.Daylight"), "For", PlanetHost.Active);
            var mood = Get<Component>(walkers[1], "mood");
            int before = Get<int>(mood, "Setbacks");
            Call(clock, "Hold", 0f, (Vector2)first.transform.position);
            Call(wolf, "Check");
            Assert.AreEqual(before, Get<int>(mood, "Setbacks"));
            Call(clock, "Hold", 180f, (Vector2)first.transform.position);
            Call(wolf, "Check");
            Assert.AreEqual(before + 8, Get<int>(mood, "Setbacks"));
            Assert.IsTrue((bool)Call(GameType("Citizens.Fright"), "Run", walkers[1]));
            Call(clock, "Release");
        }

        [UnityTest]
        public IEnumerator BlockulaPatrolsOnlyAfterLocalSunset()
        {
            yield return Build("BlockulaMansion", Middle(Here) + 2);
            var clock = Call(GameType("Buildings.Daylight"), "For", PlanetHost.Active);
            var local = (Vector2)Made.transform.position;
            var count = Get<Transform>(Made, "count");
            Call(clock, "Hold", 180f, local);
            yield return null;
            Assert.IsTrue(count.gameObject.activeSelf);
            Call(clock, "Hold", 0f, local);
            yield return null;
            Assert.IsFalse(count.gameObject.activeSelf);
            Call(clock, "Release");
        }
    }
}
#endif
