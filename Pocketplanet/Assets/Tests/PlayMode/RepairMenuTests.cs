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
    public class RepairMenuTests
    {
        const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

        object arch;

        static Type Game(string name) => Type.GetType($"{name}, Assembly-CSharp", true);
        static object Field(object target, string name) => target.GetType().GetField(name, Any).GetValue(target);
        static object Property(object target, string name) => target.GetType().GetProperty(name, Any).GetValue(target);

        object Button(string label) => ((IEnumerable)Field(arch, "primary")).Cast<object>()
            .FirstOrDefault(button => (string)Property(Property(button, "Action"), "Label") == label);

        void Press(string label) => arch.GetType().GetMethod("Press", Any).Invoke(arch, new[] { Button(label) });

        bool SubmenuOpen => (bool)Property(arch, "SubmenuOpen");

        [UnityTest]
        public IEnumerator AHitKeepsTheOpenPanelAndOffersRepairAfterwards()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
                new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            yield return null;
            var game = Game("GameHandler").GetField("Instance", Any).GetValue(null);
            var camera = Field(game, "CameraController");
            var interactive = Type.GetType("PocketPlanet.Planet.RowDepthStyle, PocketPlanet.Planet", true).GetMethod("IsInteractiveObject", Any);
            var building = Object.FindObjectsByType(Game("Buildings.Building")).Cast<Component>()
                .First(candidate => (bool)interactive.Invoke(null, new object[] { candidate.gameObject }));
            camera.GetType().GetMethod("FocusOn", new[] { typeof(Transform) }).Invoke(camera, new object[] { building.transform });
            yield return new WaitForSeconds(2);
            var selection = Property(Object.FindAnyObjectByType(Game("WorldTapSelector")), "Selection");
            selection.GetType().GetMethod("Select", Any).Invoke(selection, new object[] { building.gameObject });
            arch = Field(Object.FindAnyObjectByType(Game("ArcMenuView")), "arch");
            yield return new WaitForSeconds(.5f);
            Assert.NotNull(Button("Demolish"), "The menu is open");
            Assert.IsNull(Button("Repair"), "Nothing to repair yet");

            Press("Demolish");
            building.SendMessage("TakeDamage", 1f);
            yield return null;
            Assert.IsTrue(SubmenuOpen);

            Press("Demolish");
            yield return null;
            Assert.NotNull(Button("Repair"));

            Press("Repair");
            yield return null;
            Assert.IsTrue((bool)Property(building, "IsUnderRepair"));
            Assert.IsNull(Button("Repair"));
        }
    }
}
#endif
