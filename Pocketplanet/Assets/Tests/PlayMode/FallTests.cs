#if UNITY_EDITOR
using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
    public class FallTests
    {
        const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        const float FallSeconds = 1.6f;
        const float StunSeconds = 3f;
        const float Near = .3f;
        static Component person;
        static Animator body;

        [UnityTest]
        public IEnumerator PeopleFallAwayFromABlow([Values(1f, -1f)] float side)
        {
            yield return Meet();
            Stun(side);
            yield return new WaitForSeconds(FallSeconds);
            Assert.Less(Lean() * side, -.7f);
        }

        [UnityTest]
        public IEnumerator PeopleFallAwayFromAShot([Values(1f, -1f)] float side, [Values(0f, 180f)] float facing)
        {
            yield return Meet();
            person.transform.GetChild(0).localRotation = Quaternion.Euler(0f, facing, 0f);
            Shoot(side);
            yield return new WaitForSeconds(FallSeconds);
            Assert.Less(Lean() * side, -.7f);
        }

        [UnityTest]
        public IEnumerator ABlowFromTheOtherSideDoesNotFlipSomebodyLyingDown()
        {
            yield return Meet();
            Shoot(1f);
            yield return new WaitForSeconds(FallSeconds);
            Stun(-1f);
            yield return null;
            Assert.Less(Lean(), -.7f);
        }

        [UnityTest]
        public IEnumerator SomebodyWhoComesRoundGetsUpAndStaysDownTheNextTime()
        {
            yield return Meet();
            Stun(1f);
            Shoot(1f);
            yield return new WaitForSeconds(FallSeconds);
            Call(Value<object>("stats"), "Recover", 1000f);
            yield return new WaitForSeconds(FallSeconds);
            Assert.IsFalse(Value<bool>("isStunned"));
            Assert.Less(Mathf.Abs(Lean()), .5f);

            Stun(-1f);
            yield return new WaitForSeconds(StunSeconds - .3f);
            Assert.Greater(Lean(), .7f);
        }

        [UnityTest]
        public IEnumerator BlockzillasAttacksKnockPeopleOverUnharmed(
            [Values("SlamImpact", "SweepTail", "AttackParticle", "SpitFireball")] string attack)
        {
            yield return Meet();
            var type = Game("EventCategory");
            Game("EventHandler").GetMethod("TriggerBlockZilla", BindingFlags.Public | BindingFlags.Static)
                .Invoke(null, new[] { Enum.Parse(type, "Blockzilla"), Vector2.up, Resources.Load<GameObject>("Events/Blockzilla"), true });
            yield return new WaitForSeconds(3.2f);
            var monster = (MonoBehaviour)Object.FindAnyObjectByType(Game("BlockZillaBehaviour"));
            monster.enabled = false;
            monster.GetComponentInChildren<Animator>().enabled = false;
            var limbs = monster.GetComponentInChildren(Game("Blockzilla_AnimationCaller"));
            var mouth = (Transform)limbs.GetType().GetField("mouth", Any).GetValue(limbs);
            float side = Mathf.Sign(Vector3.Dot(mouth.position - monster.transform.position, monster.transform.right));
            var place = monster.transform.position + monster.transform.right * side;
            person.transform.position = new Vector3(place.x, place.y, person.transform.position.z);
            yield return new WaitForSeconds(.2f);
            var stats = Value<object>("stats");
            var health = stats.GetType().GetField("Health", Any);
            object before = health.GetValue(stats);
            Assert.Less(Mathf.Abs(Lean()), .5f);

            Call(limbs, attack, attack == "SpitFireball" ? new object[] { .8f } : new object[0]);
            yield return new WaitForSeconds(.7f + FallSeconds);
            Assert.Greater(Lean() * side, .7f);
            Assert.AreEqual(before, health.GetValue(stats));
        }

        static IEnumerator Meet()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSeconds(.5f);
            Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"));
            person = null;
            for (float end = Time.time + 30f; Time.time < end && person == null;)
            {
                yield return null;
                person = (Component)Object.FindAnyObjectByType(Game("Citizens.Citizen_Civilian"));
            }
            yield return new WaitForSeconds(.5f);
            if (Value<bool>("inBuilding"))
                Call(Value<object>("CurrentAction"), "StopAction");
            var look = person.transform.GetChild(0).gameObject;
            for (float end = Time.time + 5f; Time.time < end && !look.activeInHierarchy;)
                yield return null;
            Assert.IsTrue(look.activeInHierarchy);
            body = person.GetComponentInChildren<Animator>();
            Act(Activator.CreateInstance(Game("Citizens.Actions.WaitAction"), person, person.gameObject, 60f));
            yield return new WaitForSeconds(.5f);
        }

        static void Stun(float side) => Act(Activator.CreateInstance(Game("Citizens.Actions.StunAction"),
            person, person.gameObject, StunSeconds, Beside(side), Value<object>("CurrentAction")));

        static void Shoot(float side) => Call(Value<object>("stats"), "TakeDamageFrom", Beside(side), 1000f);

        static Vector2 Beside(float side) => person.transform.position + person.transform.right * (Near * side);

        /// <summary>Which way their head lies: 1 to their planet-side right, -1 to the left, 0 while they stand.</summary>
        static float Lean() => Vector3.Dot(body.transform.up, person.transform.right);

        static void Act(object action) => person.GetType().GetField("CurrentAction", Any).SetValue(person, action);
        static Type Game(string name) => Type.GetType(name + ", Assembly-CSharp", true);
        static void Call(object target, string method, params object[] arguments) => target.GetType().GetMethod(method, Any).Invoke(target, arguments);
        static T Value<T>(string field) => (T)person.GetType().GetField(field, Any).GetValue(person);
    }
}
#endif
