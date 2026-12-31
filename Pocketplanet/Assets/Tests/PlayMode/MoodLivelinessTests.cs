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
    public class MoodLivelinessTests
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
        static Type Game(string name) => Type.GetType(name + ", Assembly-CSharp", true);

        [TearDown]
        public void ResetTime() => Time.timeScale = 1;

        [UnityTest, Category("NeedsGraphics")]
        public IEnumerator AHappyPlanetIsMoreColourfulOnScreen()
        {
            yield return LoadCity();
            PlanetHost.Active.GetComponent<WorldMoodController>().enabled = false;
            var grading = Object.FindAnyObjectByType<GlobalColorMoodEffect>();
            float[] vividness = new float[3];
            for (int i = 0; i < 3; i++)
            {
                grading.Apply(i - 1);
                yield return null;
                yield return null;
                vividness[i] = Vividness();
            }
            Assert.Less(vividness[0], vividness[1], "Gloomy is duller than normal");
            Assert.Greater(vividness[2], vividness[1], "Happy is richer than normal");
        }

        [UnityTest]
        public IEnumerator OnlyHappyPeopleHop()
        {
            yield return LoadCity();
            var mood = GameMood();
            var people = Object.FindObjectsByType(Game("Citizens.Citizen_Civilian")).Cast<Component>().ToArray();
            Assert.IsNotEmpty(people);
            Time.timeScale = 4;
            bool hopped = false;

            SetMorale(mood, -50);
            yield return Watch(people, 15, () => hopped = true);
            Assert.IsFalse(hopped, "Unhappy people keep their feet on the ground");

            SetMorale(mood, 50);
            for (int i = 0; i < 6 && !hopped; i++)
                yield return Watch(people, 15, () => hopped = true);
            Assert.IsTrue(hopped, "Happy people hop");
        }

        static IEnumerator LoadCity()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSeconds(3);
        }

        static object GameMood()
        {
            var game = Game("GameHandler").GetField("Instance", Any).GetValue(null);
            return game.GetType().GetProperty("Mood", Any).GetValue(game);
        }

        static void SetMorale(object mood, int morale) =>
            mood.GetType().GetProperty("BudgetMorale", Any).SetValue(mood, morale);

        static IEnumerator Watch(Component[] people, float seconds, Action onHop)
        {
            for (float end = Time.time + seconds; Time.time < end;)
            {
                yield return null;
                if (people.Any(person => person != null && person.transform.GetChild(0).localPosition.y > 0.01f))
                    onHop();
            }
        }

        static float Vividness()
        {
            var target = new RenderTexture(180, 320, 24);
            var camera = Camera.main;
            camera.targetTexture = target;
            camera.Render();
            camera.targetTexture = null;
            RenderTexture.active = target;
            var picture = new Texture2D(180, 320, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0, 0, 180, 320), 0, 0);
            RenderTexture.active = null;
            Object.Destroy(target);
            float spread = picture.GetPixels().Average(pixel => pixel.maxColorComponent - Mathf.Min(pixel.r, pixel.g, pixel.b));
            Object.Destroy(picture);
            return spread;
        }
    }
}
#endif
