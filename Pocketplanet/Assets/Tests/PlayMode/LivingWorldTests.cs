#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class LivingWorldTests
    {
        [UnityTest]
        public IEnumerator AHomeSmokesAndBreathesOnlyWhileSomebodyIsInside()
        {
            yield return LoadCity();
            var house = Build("SmallHouses/Building_Small_001");
            var guest = new GameObject("Guest");
            var home = house.GetComponent("Building_Normal_Residence");
            var inside = (List<GameObject>)home.GetType().GetField("PeopleInside").GetValue(home);
            var graphics = house.transform.Find("Graphics");
            yield return null;
            yield return null;

            var smoke = house.GetComponentsInChildren<ParticleSystem>().Single(p => p.name == "Smoke");
            inside.Clear();
            yield return null;
            Assert.IsFalse(smoke.emission.enabled);

            inside.Add(guest);
            float low = 1f, high = 1f;
            for (float end = Time.time + 4f; Time.time < end;)
            {
                yield return null;
                low = Mathf.Min(low, graphics.localScale.y);
                high = Mathf.Max(high, graphics.localScale.y);
            }
            Assert.IsTrue(smoke.emission.enabled);
            Assert.Greater(smoke.particleCount, 0);
            Assert.Greater(high - low, .01f);
            Object.Destroy(guest);
            Object.Destroy(house);
        }

        [UnityTest]
        public IEnumerator AFlagWavesOverThePoliceStationAndLeavesWithIt()
        {
            yield return LoadCity();
            var station = Build("Special/Special_Building_Politi");
            yield return null;
            yield return null;

            var flag = station.transform.Find("Graphics/RoofFlag");
            Assert.IsNotNull(flag);
            var tip = flag.Cast<Transform>().Last(part => part.name == "Flag");
            var heights = new HashSet<float>();
            for (float end = Time.time + 1.5f; Time.time < end;)
            {
                yield return null;
                heights.Add(tip.localPosition.y);
            }
            Assert.Greater(heights.Count, 2);

            station.SendMessage("Kill");
            yield return null;
            yield return null;
            Assert.IsTrue(flag == null);
            Object.Destroy(station);
        }

        [UnityTest]
        public IEnumerator TheMissileSiloIsLeftAlone()
        {
            yield return LoadCity();
            var silo = Build("Special/Special_Building_Missile_Silo");
            yield return null;
            yield return null;
            Assert.IsNull(silo.GetComponent("BuildingLife"));
            Object.Destroy(silo);
        }

        [UnityTest]
        public IEnumerator ThePowerPlantSmokesFromAllThreeStacks()
        {
            yield return LoadCity();
            var plant = Resources.Load<GameObject>("Buildings/Utilities/PowerPlant");
            if (plant == null)
                Assert.Ignore("This checkout has no power plant yet.");
            var built = Object.Instantiate(plant);
            yield return new WaitForSeconds(2f);
            var plumes = built.GetComponentsInChildren<ParticleSystem>().Where(p => p.name == "Smoke").ToArray();
            Assert.AreEqual(3, plumes.Length);
            Assert.IsTrue(plumes.All(plume => plume.particleCount > 0));
            Object.Destroy(built);
        }

        [UnityTest]
        public IEnumerator TheBarbersBulbsBlinkInTurnUntilTheShopIsGrey()
        {
            yield return LoadCity();
            var shop = Build("Special/Building_Normal_Store_Barber");
            yield return null;
            yield return null;
            var facade = shop.transform.Find("Graphics/Building").GetComponent<SpriteRenderer>();
            if (facade.sprite.name != "Barber")
                Assert.Ignore("This checkout has no lit shop signs yet.");
            var lights = facade.transform.Find("Sign lights").GetComponentsInChildren<SpriteRenderer>()
                .Where(light => light.color.a > 0f).ToArray();
            Assert.AreEqual(2, lights.Length);
            var seen = new HashSet<string>();
            for (float end = Time.time + 1.5f; Time.time < end;)
            {
                yield return null;
                seen.Add($"{lights[0].color.a < 1f} {lights[1].color.a < 1f}");
            }
            CollectionAssert.AreEquivalent(new[] { "True False", "False True" }, seen);

            facade.sharedMaterial = new Material(facade.sharedMaterial);
            yield return null;
            Assert.IsTrue(lights.All(light => light.color.a == 0f));
            Object.Destroy(shop);
        }

        static IEnumerator LoadCity() => Wait(EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
            new LoadSceneParameters(LoadSceneMode.Single)));

        static IEnumerator Wait(AsyncOperation load)
        {
            yield return load;
        }

        static GameObject Build(string path) => Object.Instantiate(Resources.Load<GameObject>("Buildings/" + path));
    }
}
#endif
