#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class SoundscapeTests
    {
        AudioSource[] sources;

        IEnumerator Load(string scene)
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode($"Assets/Scenes/{scene}.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            sources = GameObject.Find("AudioManager").GetComponents<AudioSource>();
            Assert.IsTrue(sources.All(s => s.clip && s.clip.length > .1f));
            Assert.AreEqual(1, Object.FindObjectsByType<AudioListener>().Count(listener => listener.enabled));
            yield return new WaitForSecondsRealtime(.35f);
        }

        AudioSource Voice(string name) => sources.Single(s => s.clip.name == name);

        static void Spawn(string method, string category, string prefab, Vector2 position)
        {
            var spawn = System.Type.GetType("EventHandler, Assembly-CSharp").GetMethod(method);
            var type = System.Enum.Parse(spawn.GetParameters()[0].ParameterType, category);
            spawn.Invoke(null, new object[] { type, position, Resources.Load<GameObject>("Events/" + prefab), true });
        }

        [UnityTest]
        public IEnumerator DevelopmentSceneHasMusic()
        {
            yield return Load("Development_Main");
            Assert.IsTrue(Voice("Orbit").loop);
            Assert.Greater(Voice("Orbit").volume, 0);
        }

        [UnityTest]
        public IEnumerator AttackOverridesZoomUntilTheLastMonsterLeaves()
        {
            yield return Load("Main");
            Assert.Greater(Voice("Orbit").volume, 0);
            var controller = Object.FindAnyObjectByType(System.Type.GetType("CameraController, Assembly-CSharp"));
            var zoom = controller.GetType().GetField("CurrentZoomAmount");
            zoom.SetValue(controller, .8f);
            yield return new WaitForSecondsRealtime(1.3f);
            Assert.Greater(Voice("Planet").volume, .2f);
            Assert.Greater(Voice("Town").volume, 0);
            Assert.AreEqual(0, Voice("Orbit").volume);

            foreach (var point in new[] { Vector2.up, Vector2.down })
                Spawn("TriggerBlockZilla", "Blockzilla", "Blockzilla", point);

            yield return new WaitForSecondsRealtime(1);
            Assert.Greater(Voice("Blockzilla").volume, 0);
            Assert.Greater(Voice("Alarm").volume, 0);
            Assert.AreEqual(0, Voice("Planet").volume);
            var monsters = Object.FindObjectsByType(System.Type.GetType("BlockZillaBehaviour, Assembly-CSharp"));
            Assert.AreEqual(2, monsters.Length);
            ((Component)monsters[0]).SendMessage("Despawn");
            zoom.SetValue(controller, .1f);
            yield return new WaitForSecondsRealtime(1.3f);
            Assert.Greater(Voice("Blockzilla").volume, 0);
            Assert.AreEqual(0, Voice("Orbit").volume);
            ((Component)monsters[1]).SendMessage("Despawn");
            yield return new WaitForSecondsRealtime(1);
            Assert.AreEqual(0, Voice("Blockzilla").volume);
            Assert.Greater(Voice("Orbit").volume, .2f);
        }

        [UnityTest]
        public IEnumerator HeroFliesTowardTheSurvivingMonster()
        {
            yield return Load("Main");
            Spawn("TriggerBlockZilla", "Blockzilla", "Blockzilla", Vector2.up);
            Spawn("TriggerBlockZilla", "Blockzilla", "Blockzilla", Vector2.down);
            yield return null;
            var monsters = Object.FindObjectsByType(System.Type.GetType("BlockZillaBehaviour, Assembly-CSharp"));
            var departing = (Component)monsters[0];
            departing.SendMessage("Despawn");
            Spawn("TriggerBlockman", "BlockMan", "Blockman", departing.transform.position);
            yield return new WaitForSeconds(.4f);
            var hero = Object.FindAnyObjectByType(System.Type.GetType("Citizen_Blockman, Assembly-CSharp"));
            Assert.AreEqual(monsters[1], hero.GetType().GetField("currentTarget").GetValue(hero));
            Assert.Greater(Voice("Hero").volume, 0);
            Assert.Greater(Voice("Flight").volume, 0);
            Object.Destroy(((Component)hero).gameObject);
            yield return new WaitForSeconds(.4f);
            Assert.AreEqual(0, Voice("Flight").volume);
        }

        [UnityTest]
        public IEnumerator FlybyWaitsForAClosePass()
        {
            yield return Load("Main");
            var manager = sources[0].GetComponent("AudioManager");
            var fly = manager.GetType().GetMethod("Fly", System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic);
            var camera = Camera.main;
            foreach (float x in new[] { 1.221f, 1.219f, .75f })
            {
                var point = camera.ViewportToWorldPoint(new Vector3(x, .5f, 10));
                fly.Invoke(manager, new object[] { point, 1f, false });
                yield return null;
                if (x > 1)
                    Assert.AreEqual(0, Voice("Flyby").volume);
            }
            Assert.Greater(Voice("Flyby").volume, .1f);
        }

        [UnityTest]
        public IEnumerator MissileEngineFollowsLaunchAndDestruction()
        {
            yield return Load("Main");
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Missile.prefab");
            var missile = Object.Instantiate(prefab, Vector3.up * 10, Quaternion.identity);
            yield return new WaitForSeconds(.4f);
            Assert.AreEqual(0, Voice("Engine").volume);
            yield return new WaitForSeconds(2);
            Assert.Greater(Voice("Launch").volume, 0);
            Assert.Greater(Voice("Engine").volume, 0);
            Object.Destroy(missile);
            yield return new WaitForSeconds(.5f);
            Assert.AreEqual(0, Voice("Engine").volume);
        }
    }
}
#endif
