#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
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
    [Category("NeedsGraphics")]
    public class FrontDoorTests
    {
        const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        const float LongestWalk = 3f;
        const float LongestMoveIn = 30f;
        static Camera eye;
        static Component house;
        static Component person;
        static SpriteRenderer facade;
        static GameObject look;
        static object errand;

        [UnityTest]
        public IEnumerator TheDoorOpensForSomebodyGoingInAndOutAndShutsBehindThem()
        {
            yield return Visit("Buildings/SmallHouses/Building_Small_001", "Building_Normal_Residence");
            Call(errand, "EnterBuilding", house);
            Assert.IsFalse(look.activeSelf);
            yield return Until(() => Openness(facade) >= 1f);
            Assert.NotNull(GameObject.Find("On the doorstep"));
            yield return Until(() => Openness(facade) <= 0f);
            yield return Until(() => GameObject.Find("On the doorstep") == null);

            Call(errand, "ExitBuilding", house);
            Assert.IsFalse(look.activeSelf);
            yield return Until(() => look.activeSelf);
            Assert.Greater(Openness(facade), 0f);
            yield return Until(() => Openness(facade) <= 0f);
        }

        [UnityTest]
        public IEnumerator ADoorOffToTheSideKeepsPeopleAtTheirHeight()
        {
            yield return Visit("Buildings/Landmarks/Factory", "Factory");
            float height = Height();
            Call(errand, "EnterBuilding", house);
            Call(errand, "ExitBuilding", house);
            yield return Until(() => look.activeSelf);
            Assert.AreEqual(height, Height(), .001f);
        }

        [UnityTest]
        public IEnumerator SomebodyStunnedOnTheDoorstepLiesDown()
        {
            yield return Visit("Buildings/SmallHouses/Building_Small_001", "Building_Normal_Residence");
            Call(errand, "EnterBuilding", house);
            Call(errand, "ExitBuilding", house);
            Assert.IsFalse(look.activeSelf);
            var stun = Activator.CreateInstance(Game("Citizens.Actions.StunAction"), person, person.gameObject, 5f, Vector2.zero, errand);
            person.GetType().GetField("CurrentAction").SetValue(person, stun);
            yield return Until(() => look.activeSelf);
            yield return Until(() => person.GetComponentInChildren<Animator>().GetBool("Stunned"));
        }

        static float Height() => Vector2.Distance(person.transform.position, PlanetHost.Active.transform.position);

        static IEnumerator Visit(string prefab, string kind)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSeconds(.5f);
            house = Object.Instantiate(Resources.Load<GameObject>(prefab)).GetComponent(kind);
            yield return new WaitForSeconds(.5f);
            facade = house.transform.Find("Graphics/Building").GetComponent<SpriteRenderer>();
            LookAt(facade);
            yield return Until(() => facade.isVisible);
            person = null;
            yield return Until(() => person = (Component)Object.FindAnyObjectByType(Game("Citizens.Citizen_Civilian")), LongestMoveIn);
            if (Value<bool>(person, "inBuilding"))
                ComeOut(person);
            look = person.transform.GetChild(0).gameObject;
            yield return Until(() => look.activeSelf);
            errand = Activator.CreateInstance(Game("Citizens.Actions.WaitAction"), person, person.gameObject, 60f);
            person.GetType().GetField("CurrentAction").SetValue(person, errand);
            person.transform.position = house.transform.position - house.transform.right * .2f;
        }

        static void ComeOut(Component person)
        {
            var errand = person.GetType().GetField("CurrentAction").GetValue(person);
            errand.GetType().GetMethod("StopAction").Invoke(errand, null);
        }

        static void LookAt(SpriteRenderer facade)
        {
            eye = new GameObject("Eye").AddComponent<Camera>();
            eye.CopyFrom(Camera.main);
            eye.targetTexture = new RenderTexture(64, 64, 24);
            eye.orthographicSize = 1f;
            eye.transform.position = facade.bounds.center + Vector3.back * 15f;
        }

        static IEnumerator Until(Func<bool> reached, float seconds = LongestWalk)
        {
            for (float end = Time.time + seconds; Time.time < end && !reached();)
            {
                if (eye != null)
                    eye.Render();
                yield return null;
            }
            Assert.IsTrue(reached());
        }

        static float Openness(SpriteRenderer facade) =>
            facade.GetComponent("FrontDoor") is { } door ? Value<float>(door, "openness") : 0f;

        static Type Game(string name) => Type.GetType(name + ", Assembly-CSharp", true);
        static void Call(object target, string method, object argument) => target.GetType().GetMethod(method, Any).Invoke(target, new[] { argument });
        static T Value<T>(object target, string field) => (T)target.GetType().GetField(field, Any).GetValue(target);
    }
}
#endif
