#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class HouseFireTests
    {
        [UnityTest]
        public IEnumerator RelightingReusesTheEffectAndKeepsASingleDamageClock()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            var house = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"));
            yield return null;
            var building = house.GetComponent("Building_Normal_Residence");
            var health = building.GetType().GetField("Health");
            float before = (float)health.GetValue(building);
            house.SendMessage("StartFire");
            yield return new WaitForSeconds(.95f);

            var effect = house.GetComponentsInChildren<MeshFilter>().Single(m => m.name == "Flames");
            Assert.That(effect.sharedMesh.bounds.size.x, Is.InRange(.05f, .34f));
            house.SendMessage("StopFire");
            house.SendMessage("StartFire");
            yield return new WaitForSeconds(1.45f);
            Assert.AreEqual(before - 2, health.GetValue(building));
            Assert.AreEqual(1, house.GetComponentsInChildren<MeshFilter>().Count(m => m.name == "Flames"));

            house.SendMessage("StopFire");
            yield return new WaitForSeconds(.15f);
            Assert.Greater(effect.sharedMesh.vertexCount, 0, "Smoke should outlast the flames.");
            yield return new WaitForSeconds(1.9f);
            Assert.AreEqual(0, effect.sharedMesh.vertexCount);
            Assert.AreEqual(before - 2, health.GetValue(building));
            Object.Destroy(house);
        }
    }
}
#endif
