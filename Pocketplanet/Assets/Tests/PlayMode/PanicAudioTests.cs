#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
    public class PanicAudioTests
    {
        const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
        Component civilian;
        GameObject home;
        AudioSource[] sources;
        AudioClip[] calls;

        bool HeardPanic => sources.Any(s => s.isPlaying && s.volume > 0 && calls.Contains(s.clip));

        [UnitySetUp]
        public IEnumerator Load()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            home = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"));
            yield return null;
            yield return null;
            civilian = LeaveHome(home);
            sources = GameObject.Find("AudioManager").GetComponents<AudioSource>();
            calls = Resources.LoadAll<AudioClip>("Audio/Speech/Panic");
            Assert.IsFalse(HeardPanic);
        }

        static Component LeaveHome(GameObject building)
        {
            var residence = building.GetComponent("Building_Normal_Residence");
            var residents = (IList)residence.GetType().GetField("Inhabitants").GetValue(residence);
            var person = ((GameObject)residents[0]).GetComponent("Citizen_Civilian");
            var visit = person.GetType().GetField("CurrentAction").GetValue(person);
            visit.GetType().GetMethod("StopAction").Invoke(visit, null);
            return person;
        }

        [UnityTest]
        public IEnumerator NearbyBlockzillaStartlesAnOutdoorCivilian()
        {
            var spawn = System.Type.GetType("EventHandler, Assembly-CSharp").GetMethod("TriggerBlockZilla");
            var type = System.Enum.Parse(spawn.GetParameters()[0].ParameterType, "Blockzilla");
            spawn.Invoke(null, new object[] { type, (Vector2)civilian.transform.position,
                Resources.Load<GameObject>("Events/Blockzilla"), true });
            yield return new WaitForSeconds(.4f);
            Assert.IsTrue(HeardPanic);
        }

        [UnityTest]
        public IEnumerator AnotherRunnerCanCallIfTheFirstIsAlreadyAtTheDoor()
        {
            var other = Object.Instantiate(Resources.Load<GameObject>("Buildings/SmallHouses/Building_Small_001"));
            yield return null;
            yield return null;
            var second = LeaveHome(other);
            var manager = GameObject.Find("AudioManager").GetComponent("AudioManager");
            var speak = manager.GetType().GetMethod("Speak", Instance);
            var panic = System.Enum.Parse(speak.GetParameters()[0].ParameterType, "Panic");
            speak.Invoke(manager, new object[] { panic, civilian, null });
            Assert.IsTrue(HeardPanic);
            var inside = civilian.GetType().GetField("inBuilding");
            inside.SetValue(civilian, true);
            yield return null;
            Assert.IsFalse(HeardPanic);
            speak.Invoke(manager, new object[] { panic, second, null });
            Assert.IsTrue(HeardPanic);
            inside.SetValue(civilian, false);
        }

        [UnityTest]
        public IEnumerator DistantMeteorDoesNotEraseANearbyImpact()
        {
            var manager = GameObject.Find("AudioManager").GetComponent("AudioManager");
            var impact = manager.GetType().GetMethod("MeteorLanded", Instance);
            Vector2 point = civilian.transform.position;
            impact.Invoke(manager, new object[] { point + 2 * Vector2.right, 1f });
            impact.Invoke(manager, new object[] { point + 30 * Vector2.right, 1f });
            yield return new WaitForSeconds(.35f);
            Assert.IsTrue(HeardPanic);
        }

        [UnityTest]
        public IEnumerator FireStartlesWitnessesWithoutBlockingResponders()
        {
            civilian.transform.position = home.transform.position;
            home.SendMessage("StartFire");
            yield return new WaitForSeconds(.35f);
            Assert.IsTrue(HeardPanic);
            var manager = GameObject.Find("AudioManager").GetComponent("AudioManager");
            var speak = manager.GetType().GetMethod("Speak", Instance);
            var action = System.Enum.Parse(speak.GetParameters()[0].ParameterType, "Firefighting");
            speak.Invoke(manager, new object[] { action, civilian, null });
            var responses = Resources.LoadAll<AudioClip>("Audio/Speech/Firefighting");
            Assert.IsTrue(sources.Any(s => s.volume > 0 && responses.Contains(s.clip)));
            home.SendMessage("StopFire");
        }

        [UnityTest]
        public IEnumerator ShelterDrillStaysQuietUntilRealDanger()
        {
            var districts = Object.FindAnyObjectByType(System.Type.GetType("PlanetDistricts, Assembly-CSharp"));
            var network = districts.GetType().GetProperty("Network", Instance).GetValue(districts);
            var emergency = districts.GetType().GetProperty("Emergency", Instance).GetValue(districts);
            var entrance = Resources.Load<GameObject>("Buildings/Landmarks/BunkerEntrance");
            var planet = PlanetHost.Active.Planet;
            var land = new LandMap(planet.Surface.Profile);
            var vacant = network.GetType().GetMethod("Vacant", Instance);
            var spot = planet.Placement.FindAnywhere(PlanetFootprint.For(entrance), 0f, arc =>
                Enumerable.Range(-8, 17).All(step => !land.IsSea(arc + step * .4f)) && (bool)vacant.Invoke(network, new object[] { arc }));
            Assert.IsTrue(spot.HasValue, "Main needs room for an entrance with land around it");
            float place = spot.Value.Range.Center;
            var bunker = (Component)network.GetType().GetMethod("Build", Instance).Invoke(network, new object[] { place });
            Assert.IsNotNull(bunker);
            Vector3 position = planet.Frame.ToWorld(new PlanetCoord(place, 0f));
            Object.Instantiate(entrance, position, Quaternion.identity);
            yield return null;
            yield return null;
            civilian.transform.position = position + Vector3.Cross(position.normalized, Vector3.forward) * 2.8f;
            emergency.GetType().GetMethod("CallDrill", Instance).Invoke(emergency, new object[] { bunker });
            yield return new WaitForSeconds(.35f);
            Assert.IsTrue((bool)civilian.GetType().GetField("isRunning").GetValue(civilian));
            Assert.IsFalse(HeardPanic);
            emergency.GetType().GetMethod("Alert", Instance).Invoke(emergency, new object[] { 4f });
            yield return new WaitForSeconds(.35f);
            Assert.IsTrue(HeardPanic);
        }
    }
}
#endif
