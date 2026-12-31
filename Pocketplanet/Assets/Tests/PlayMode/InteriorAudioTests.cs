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
    public class InteriorAudioTests
    {
        GameObject manager;

        [UnitySetUp]
        public IEnumerator Load()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            manager = GameObject.Find("AudioManager");
        }

        static Component Find(string type) =>
            (Component)Object.FindAnyObjectByType(System.Type.GetType(type + ", Assembly-CSharp", true));

        static GameObject Place(string path) => Object.Instantiate(Resources.Load<GameObject>("Buildings/" + path));

        [UnityTest]
        public IEnumerator InteriorFollowsTheVisibleRoomAndFadesOnExit()
        {
            var open = System.Type.GetType("CityInterior, Assembly-CSharp", true).GetMethod("Open");
            var rooms = new[]
            {
                ("SmallHouses/Building_Small_001", "Home"),
                ("Special/Building_Small_Bank", "Bank"),
                ("Special/Building_Normal_Store_Barber", "Barber"),
                ("Special/Building_Normal_Store_Donut", "Bakery"),
                ("Special/Building_Normal_Store_Hardware", "Tools"),
                ("Special/Building_Normal_Store_Electric", "Electronics"),
                ("Special/Building_Special_ItalianRestaurant", "Dining"),
                ("Special/Special_Building_Politi", "Police"),
                ("Special/Special_Building_BrandStation", "FireStation"),
                ("Special/Special_Building_Hospital_White", "Hospital"),
                ("Special/Special_Building_Missile_Silo", "Silo"),
                ("Utilities/PowerPlant", "Power"),
                ("Utilities/WaterPlant", "Water")
            };
            int initialSources = manager.GetComponents<AudioSource>().Length;
            foreach (var (path, sound) in rooms)
            {
                var building = Place(path);
                yield return null;
                Assert.IsTrue((bool)open.Invoke(null, new object[] { building }), path);
                yield return new WaitForSecondsRealtime(.65f);
                var source = manager.GetComponents<AudioSource>().Single(s => s.clip && s.clip.name == sound);
                Assert.IsTrue(source.loop, path);
                Assert.Greater(source.volume, 0, path);
                Object.Destroy(Find(sound == "Bank" ? "BankDialog" : "HouseInterior").gameObject);
                Object.Destroy(building);
                yield return new WaitForSecondsRealtime(.55f);
                Assert.AreEqual(0, source.volume, path);
            }
            Assert.LessOrEqual(manager.GetComponents<AudioSource>().Length, initialSources + 2);
        }

        [UnityTest]
        public IEnumerator CustomersAreHeardOnlyInTheObservedShop()
        {
            var home = Place("SmallHouses/Building_Small_001").GetComponent("Building_Normal_Residence");
            var observed = Place("Special/Building_Normal_Store_Donut");
            var other = Place("Special/Building_Normal_Store_Hardware");
            yield return null;
            yield return null;
            var people = (IList)home.GetType().GetField("Inhabitants").GetValue(home);
            var customer = ((GameObject)people[0]).GetComponent("Citizen_Civilian");
            var current = customer.GetType().GetField("CurrentAction");
            var visit = current.GetValue(customer);
            visit.GetType().GetMethod("StopAction").Invoke(visit, null);
            var open = System.Type.GetType("CityInterior, Assembly-CSharp", true).GetMethod("Open");
            Assert.IsTrue((bool)open.Invoke(null, new object[] { observed }));
            var shopping = System.Type.GetType("Citizens.Actions.BuyFromStore, Assembly-CSharp", true);
            var lines = Resources.LoadAll<AudioClip>("Audio/Speech/Shopping");
            foreach (var shop in new[] { other, observed })
            {
                customer.transform.position = shop.transform.position;
                var action = System.Activator.CreateInstance(shopping, customer, shop.GetComponent("Building_Normal_Service_Store"));
                current.SetValue(customer, action);
                shopping.GetMethod("ExecuteAction").Invoke(action, null);
                Assert.IsTrue((bool)customer.GetType().GetField("inBuilding").GetValue(customer));
                bool audible = manager.GetComponents<AudioSource>().Any(s => lines.Contains(s.clip) && s.volume > 0);
                Assert.AreEqual(shop == observed, audible);
                shopping.GetMethod("StopAction").Invoke(action, null);
            }
        }

        [UnityTest]
        public IEnumerator OfficerCallsOncePerPursuitEvenWhenReused()
        {
            var station = Place("Special/Special_Building_Politi");
            var house = Place("SmallHouses/Building_Small_001");
            yield return null;
            yield return null;
            var residence = house.GetComponent("Building_Normal_Residence");
            var spawn = residence.GetType().GetMethod("SpawnRobber", System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic);
            var police = station.GetComponent("Building_PublicService_PoliceStation");
            var dispatch = police.GetType().GetMethod("DispatchOfficer");
            var inactive = (IList)police.GetType().GetField("InactiveOfficers").GetValue(police);
            var shouts = Resources.LoadAll<AudioClip>("Audio/Speech/Pursuit");
            var call = manager.GetComponents<AudioSource>().Single(s => shouts.Contains(s.clip));
            AudioClip last = null;
            GameObject firstOfficer = null;
            for (int i = 0; i < 2; i++)
            {
                var suspect = (Behaviour)spawn.Invoke(residence, null);
                suspect.enabled = false;
                suspect.transform.position = station.transform.position + 5 * Vector3.right;
                call.volume = 0;
                dispatch.Invoke(police, new object[] { station, suspect.gameObject });
                yield return new WaitForSeconds(.2f);
                Assert.Greater(call.volume, 0);
                Assert.IsFalse(call.loop);
                CollectionAssert.Contains(shouts, call.clip);
                Assert.AreNotSame(last, call.clip);
                last = call.clip;
                Object.Destroy(suspect.gameObject);
                yield return new WaitForSecondsRealtime(3.2f);
                Assert.AreEqual(1, inactive.Count);
                if (i == 0)
                    firstOfficer = (GameObject)inactive[0];
                else
                    Assert.AreSame(firstOfficer, inactive[0]);
            }
        }
    }
}
#endif
