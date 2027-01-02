#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
    public class BlockzillaFightTests
    {
        const int PlanetOrder = -2;
        const float RisingSeconds = 3f;
        const float SecondsPerRound = 2.5f;

        [UnityTest]
        public IEnumerator BlockzillaRisesBehindThePlanetAndWalksInFrontOfIt()
        {
            yield return LoadCity();
            var monster = Summon("BlockZilla", "Blockzilla", "BlockZillaBehaviour", Vector2.up);
            var picture = monster.GetComponentInChildren<SpriteRenderer>();
            yield return null;
            Assert.AreEqual(RowDepth.BehindPlanet, picture.sortingOrder);
            Assert.Less(picture.sortingOrder, PlanetOrder);

            yield return new WaitForSeconds(RisingSeconds + .2f);
            Assert.Greater(picture.sortingOrder, PlanetOrder);
        }

        [UnityTest]
        public IEnumerator BlockmanKeepsStrikingInEveryRound()
        {
            yield return LoadCity();
            var monster = Summon("BlockZilla", "Blockzilla", "BlockZillaBehaviour", Vector2.up);
            yield return new WaitForSeconds(RisingSeconds + .2f);
            var hero = Summon("Blockman", "BlockMan", "Citizen_Blockman", monster.transform.position + monster.transform.right);
            var body = hero.GetComponentInChildren<Animator>().transform;
            yield return Engage(monster);

            monster.GetType().GetField("Health").SetValue(monster, 5000f);
            var stats = hero.GetComponent(Type.GetType("Citizens.CitizenStats, Assembly-CSharp"));
            stats.GetType().GetField("Health").SetValue(stats, 5000f);
            var picture = monster.GetComponentInChildren<SpriteRenderer>();
            float side = 1f;
            bool inFront = false, behind = false;
            for (int round = 0; round < 5; round++)
            {
                int crossings = 0;
                for (float end = Time.time + SecondsPerRound; Time.time < end;)
                {
                    yield return null;
                    int layer = hero.GetComponentInChildren<SortingGroup>().sortingOrder;
                    inFront |= layer > picture.sortingOrder;
                    behind |= layer < picture.sortingOrder;
                    float now = Vector3.Dot(body.position - monster.transform.position, monster.transform.right);
                    if (now * side < 0f)
                    {
                        crossings++;
                    }
                    side = now;
                }
                Assert.GreaterOrEqual(crossings, 2, $"round {round}");
            }
            Assert.IsTrue(inFront && behind);
        }

        [UnityTest]
        public IEnumerator AfterAWinBlockmanTakesOnTheNextBlockzillaAndThenFliesOn()
        {
            yield return LoadCity();
            var first = Summon("BlockZilla", "Blockzilla", "BlockZillaBehaviour", Vector2.up);
            var second = Summon("BlockZilla", "Blockzilla", "BlockZillaBehaviour", new Vector2(1f, 1f));
            yield return new WaitForSeconds(RisingSeconds + .2f);
            var hero = Summon("Blockman", "BlockMan", "Citizen_Blockman", first.transform.position + first.transform.right);
            foreach (var monster in new[] { first, second })
            {
                yield return Engage(monster);
                monster.GetType().GetField("Health").SetValue(monster, 0f);
            }

            for (float end = Time.time + 12f; Time.time < end && second;)
                yield return null;
            Assert.IsFalse((bool)(Object)second);
            var place = hero.transform.position;
            yield return new WaitForSeconds(2f);
            Assert.Greater(Vector3.Distance(place, hero.transform.position), 1f);
        }

        [UnityTest]
        public IEnumerator BlockzillaUsesAllHisAttacks()
        {
            yield return LoadCity();
            var monster = Summon("BlockZilla", "Blockzilla", "BlockZillaBehaviour", Vector2.up);
            yield return new WaitForSeconds(RisingSeconds + .2f);
            // Otherwise an attack of his own on a nearby house replaces the one that is looked at.
            ((Behaviour)monster).enabled = false;
            var body = monster.GetComponentInChildren<Animator>();
            var attacks = Activator.CreateInstance(Type.GetType("BlockzillaAttacks, Assembly-CSharp"), new object[] { body });
            var unseen = new[] { "Blockzilla_Attack", "Blockzilla_Slam", "Blockzilla_TailSweep", "Blockzilla_Fireballs" }.ToList();
            for (int i = 0; i < 4; i++)
            {
                attacks.GetType().GetMethod("Strike").Invoke(attacks, null);
                yield return new WaitForSeconds(.5f);
                Assert.AreEqual(1, unseen.RemoveAll(name => body.GetCurrentAnimatorStateInfo(0).IsName(name)));
                yield return new WaitForSeconds(1f);
            }
        }

        static IEnumerator Engage(Component monster)
        {
            var engaged = monster.GetType().GetProperty("IsIntercepted", BindingFlags.NonPublic | BindingFlags.Instance);
            for (float end = Time.time + 40f; Time.time < end && !(bool)engaged.GetValue(monster);)
                yield return null;
            Assert.IsTrue((bool)engaged.GetValue(monster));
        }

        static Component Summon(string trigger, string category, string behaviour, Vector2 place)
        {
            var type = Type.GetType(behaviour + ", Assembly-CSharp");
            var before = Object.FindObjectsByType(type, FindObjectsInactive.Exclude);
            var kind = Type.GetType("EventCategory, Assembly-CSharp");
            if (trigger == "Blockman")
                return TestTown.FlyOut(place);
            var prefab = Resources.Load<GameObject>("Events/Blockzilla");
            Type.GetType("EventHandler, Assembly-CSharp").GetMethod("Trigger" + trigger, BindingFlags.Public | BindingFlags.Static)
                .Invoke(null, new[] { Enum.Parse(kind, category), place, prefab, true });
            return (Component)Object.FindObjectsByType(type, FindObjectsInactive.Exclude).Except(before).Single();
        }

        static IEnumerator LoadCity()
        {
            yield return TestTown.Load();
            yield return null;
        }
    }
}
#endif
