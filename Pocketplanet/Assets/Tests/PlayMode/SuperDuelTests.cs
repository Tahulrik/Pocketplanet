#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class SuperDuelTests : TownTest
    {
        [TestCase(0, 25, 50, 25)]
        [TestCase(1, 32, 50, 18)]
        [TestCase(-1, 18, 50, 32)]
        public void OddsOfAHundredEvenlySpacedRolls(int advantage, int hits, int blocks, int counters)
        {
            var results = new System.Collections.Generic.List<string>();
            for (int i = 0; i < 100; i++)
                results.Add(Call(GameType("Clash"), "Resolve", (i + .5f) / 100, advantage).ToString());
            Assert.AreEqual(hits, results.FindAll(x => x == "Hit").Count);
            Assert.AreEqual(blocks, results.FindAll(x => x == "Block").Count);
            Assert.AreEqual(counters, results.FindAll(x => x == "Counter").Count);
        }

        [UnityTest]
        public IEnumerator TheLairSurvivesDemolitionButNotDestruction()
        {
            yield return Build("VillainLair", Middle(Here) + 2);
            var lair = Made;
            Assert.IsFalse(Get<bool>(lair, "CanMove"));
            Assert.IsFalse(Get<bool>(lair, "CanBeDemolished"));
            Call(lair, "Kill");
            Assert.IsTrue(Get<bool>(lair, "Ready"));
            yield return Until(() => Get<Component>(GameType("VillainIdentity"), "Current") != null, 10);
            Call(lair, "TakeDamage", 10000f);
            Assert.IsFalse(Get<bool>(lair, "Ready"));
            Assert.IsNull(Get<Component>(GameType("VillainIdentity"), "Current"));
        }

        [UnityTest]
        public IEnumerator ADefeatedCitizenNeedsCareAndCannotRegainTheRole()
        {
            Component person = null;
            yield return Outside(Middle(Here), one => person = one);
            var identity = Call(GameType("HeroIdentity"), "Assign", person, false);
            Call(identity, "Change");
            Call(identity, "Defeat");
            Assert.AreEqual("Incapacitated", StatusOf(person));
            Assert.IsTrue((bool)Call(GameType("Citizens.Actions.HealPerson"), "NeedsCare", person));
            Assert.IsNull(Get<Component>(identity, "Avatar"));
            var record = Make("Saving.SavedValues");
            Call(person, "Save", record);
            Assert.IsTrue((bool)Call(record, "Flag", "retiredIdentity"));
            Assert.IsFalse((bool)Call(record, "Flag", "hero"));
            yield return null;
            Call(Stats(person), "Recover", 1000f);
            Assert.AreEqual("Alive", StatusOf(person));
            Assert.IsNull(Call(GameType("HeroIdentity"), "Assign", person, false));
        }

        [UnityTest]
        public IEnumerator OneHeroIsInterceptedAndBothBlockTheirFirstAttack()
        {
            yield return Build("VillainLair", Middle(Here) + 2);
            yield return Until(() => Get<Component>(GameType("VillainIdentity"), "Current") != null, 10);
            var identity = Get<Component>(GameType("VillainIdentity"), "Current");
            Assert.NotNull(identity);
            var hero = TestTown.FlyOut(identity.transform.position);
            var spare = TestTown.FlyOut(identity.transform.position);
            yield return null;
            Call(identity, "Change");
            var avatar = Get<Component>(identity, "Avatar");
            Assert.IsTrue((bool)Call(GameType("ActorActionProvider"), "IsAirborne", avatar.gameObject));
            bool Engaged(Component one) => (bool)Call(GameType("VillainFlight"), "Engages", one);
            var targets = Get<object>(avatar, "targets");
            Call(targets, "Recheck");
            Assert.AreNotEqual(Engaged(hero), Engaged(spare));
            var rival = Engaged(hero) ? hero : spare;
            var duel = Get<object>(avatar, "duel");
            Call(duel, "Strike", rival);
            Call(duel, "Strike", rival);
            Assert.AreEqual(0, Get<int>(duel, "HeroHits") + Get<int>(duel, "VillainHits"));
            Call(Made, "TakeDamage", 10000f);
            Assert.IsFalse(Engaged(hero));
            Assert.IsFalse(Engaged(spare));
        }

        [UnityTest]
        public IEnumerator LowHappinessDrawsOnceAndRemembersAcrossReload()
        {
            var events = Game.GetComponent(GameType("HappinessEvents"));
            var mood = Get<object>(Game, "Mood");
            int Threats() => Object.FindObjectsByType(GameType("BlockZillaBehaviour")).Length
                + Object.FindObjectsByType(GameType("Buildings.VillainLair")).Length;
            Set(mood, "average", -79f);
            Call(events, "Check");
            Assert.AreEqual(0, Threats());
            Set(mood, "average", -80f);
            Call(events, "Check");
            Assert.AreEqual(1, Threats());
            var record = Make("Saving.SavedValues");
            Call(events, "Save", record);
            Set(events, "lastBand", 0);
            Call(events, "Load", record);
            Call(events, "Check");
            Assert.AreEqual(1, Threats());
            yield return null;
        }
    }
}
#endif
