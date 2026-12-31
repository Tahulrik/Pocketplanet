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
    public class PunchSoundTests
    {
        [UnityTest]
        public IEnumerator BlockmanPunchesOnlyWhenHeCrossesHisOpponent()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var strike = GameObject.Find("AudioManager").GetComponents<AudioSource>().Single(s => s.clip.name == "Strike");
            var opponent = new GameObject("Opponent").transform;
            var body = new GameObject("Hero").transform;
            body.position = Vector3.right;
            var punches = body.gameObject.AddComponent(System.Type.GetType("BlockmanPunches, Assembly-CSharp"));
            void Call(string method, params object[] arguments) => punches.GetType().GetMethod(method).Invoke(punches, arguments);
            Call("Follow", body);
            Call("Begin", opponent);

            body.position = Vector3.right * .2f;
            yield return null;
            Assert.IsFalse(strike.isPlaying);

            foreach (var side in new[] { Vector3.left, Vector3.right })
            {
                strike.Stop();
                yield return new WaitForSecondsRealtime(.05f);
                body.position = side;
                yield return null;
                Assert.IsTrue(strike.isPlaying);
            }

            strike.Stop();
            Call("End");
            yield return new WaitForSecondsRealtime(.05f);
            body.position = Vector3.left;
            yield return null;
            Assert.IsFalse(strike.isPlaying);
        }
    }
}
#endif
