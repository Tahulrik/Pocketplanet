#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
    public class ConstructionCraneTests
    {
        [UnityTest]
        public IEnumerator ACraneTowersOverTheSiteUntilTheBuildingIsDone()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            var prefab = Resources.Load<GameObject>("Buildings/MediumHouses/Building_Medium");
            var type = Type.GetType("Buildings.Building_ConstructionSite, Assembly-CSharp", true);
            var site = Object.Instantiate(Resources.Load<GameObject>("ConstructionSites/Building_Constructionsite_Medium"));
            var script = site.GetComponent(type);
            type.GetField("buildingPrefab").SetValue(script, prefab);
            yield return null;
            yield return null;

            var crane = site.GetComponentsInChildren<MeshFilter>().Single(mesh => mesh.name == "Construction crane");
            float roof = prefab.transform.Find("Graphics/Building").GetComponent<SpriteRenderer>().localBounds.size.y;
            Assert.Greater(crane.sharedMesh.bounds.max.y, roof);

            type.GetField("BuildingProgress").SetValue(script, 100f);
            yield return new WaitForSeconds(4);
            Assert.IsTrue(crane == null, "The crane leaves with the site");
        }

        [UnityTest]
        public IEnumerator AnUpgradeSiteIsGreenAndHasNoCrane()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            var type = Type.GetType("Buildings.Building_ConstructionSite, Assembly-CSharp", true);
            var site = Object.Instantiate(Resources.Load<GameObject>("ConstructionSites/Building_Constructionsite_Medium"));
            var script = site.GetComponent(type);
            type.GetField("buildingPrefab").SetValue(script, Resources.Load<GameObject>("Buildings/MediumHouses/Building_Medium"));
            type.GetProperty("IsUpgrade", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(script, true);
            yield return null;
            yield return new WaitForSeconds(.5f);

            var greens = Resources.LoadAll<Sprite>("UpgradeSites/Building_Constructionsite_Medium");
            CollectionAssert.Contains(greens, site.GetComponentInChildren<SpriteRenderer>().sprite);
            Assert.IsEmpty(site.GetComponentsInChildren<MeshFilter>().Where(mesh => mesh.name == "Construction crane"));
        }
    }
}
#endif
