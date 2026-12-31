#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class PlanetUtilityTests
    {
        [UnityTest]
        public IEnumerator TownNeedsBothServicesAndCanRecover()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            yield return null;

            var bankType = System.Type.GetType("Buildings.Building_Normal_Service_Bank, Assembly-CSharp", true);
            var bank = Object.FindAnyObjectByType(bankType);
            Assert.IsNotNull(bank);
            var operational = bankType.GetProperty("IsOperational");
            Assert.IsTrue((bool)operational.GetValue(bank));

            foreach (string name in new[] { "PowerPlant", "WaterPlant" })
            {
                var plant = GameObject.Find(name);
                Assert.IsNotNull(plant, name);
                var prefab = Resources.Load<GameObject>("Buildings/Utilities/" + name);
                Assert.IsNotNull(prefab);
                plant.SetActive(false);
                yield return null;
                Assert.IsFalse((bool)operational.GetValue(bank), name);

                var replacement = Object.Instantiate(prefab, plant.transform.position, plant.transform.rotation);
                var provider = replacement.GetComponent("UtilityPlant");
                Assert.IsNotNull(provider);
                provider.GetType().GetField("fromConstruction").SetValue(provider, true);
                yield return null;
                Assert.IsFalse((bool)operational.GetValue(bank), "Unfinished " + name);
                replacement.SendMessage("BuildingConstructed");
                Assert.IsTrue((bool)operational.GetValue(bank), "Completed " + name);
                plant.SetActive(true);
                Object.Destroy(replacement);
                yield return null;
                Assert.IsTrue((bool)operational.GetValue(bank), "Remaining " + name);
            }
        }
    }
}
#endif
