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
    public class MotionTests
    {
        [UnityTest]
        public IEnumerator SomeoneStepsExactlyWhileTheyMove()
        {
            yield return LoadCity();
            var person = Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Person.prefab"));
            person.AddComponent(System.Type.GetType("Citizens.Citizen_Civilian, Assembly-CSharp"));
            yield return null;
            yield return null;
            foreach (var part in person.GetComponents<MonoBehaviour>().Where(p => p.GetType().Name != "CitizenGait"))
                part.enabled = false;
            var body = person.GetComponentInChildren<Animator>();

            yield return Move(person.transform, .5f, .4f);
            Assert.AreEqual(1, body.GetInteger("Movement"));
            float strolling = body.GetFloat("Pace");

            yield return Move(person.transform, .5f, .7f);
            Assert.Greater(body.GetFloat("Pace"), strolling);

            yield return Move(person.transform, .5f, 0f);
            Assert.AreEqual(0, body.GetInteger("Movement"));
            Object.Destroy(person);
        }

        [UnityTest]
        public IEnumerator ADemolishedBuildingComesDownFasterAndFasterAndIsGone()
        {
            yield return LoadCity();
            var house = Object.Instantiate(Resources.Load<GameObject>("Buildings/MediumHouses/Building_Medium"));
            yield return new WaitForSeconds(.5f);
            var wall = house.transform.Find("Graphics/Building");
            float standing = wall.localPosition.y;
            house.GetComponent("Building_Normal_Residence").SendMessage("Kill");

            yield return new WaitForSeconds(.9f);
            float early = standing - wall.localPosition.y;
            Assert.Greater(early, 0f);
            yield return new WaitForSeconds(.65f);
            Assert.Greater(standing - wall.localPosition.y, 2f * early);
            yield return new WaitForSeconds(1f);
            Assert.IsFalse(wall.gameObject.activeInHierarchy);
            Object.Destroy(house);
        }

        static IEnumerator Move(Transform person, float seconds, float speed)
        {
            for (float end = Time.time + seconds; Time.time < end;)
            {
                person.position += Vector3.right * (speed * Time.deltaTime);
                yield return null;
            }
        }

        static IEnumerator LoadCity()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity", new LoadSceneParameters(LoadSceneMode.Single));
        }
    }
}
#endif
