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
	public class WorkUniformTests
	{
		const BindingFlags Members = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;
		const string Looks = "GraphicsParent/Graphics/Close/";

		[UnitySetUp]
		public IEnumerator StartTown()
		{
			yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/Scenes/Main.unity",
				new LoadSceneParameters(LoadSceneMode.Single));
			yield return null;
			yield return null;
		}

		[UnityTest]
		public IEnumerator CrewKeepTheirFaceAndHair_AndWearTheUniform(
			[Values("Special_Building_Politi", "Special_Building_Hospital_White", "Special_Building_BrandStation")] string prefab)
		{
			var station = Object.Instantiate(Resources.Load<GameObject>("Buildings/Special/" + prefab)).GetComponent(GameType("EmergencyStation"));
			yield return null;
			yield return null;
			var recruit = GameType("EmergencyStation").GetMethod("Recruit", Members);
			for (int i = 0; i < 15; i++)
				recruit.Invoke(station, null);
			yield return null;
			var crew = People("Citizens.Citizen_PublicServant");
			Assert.AreEqual(15, crew.Length);
			var hair = Resources.LoadAll<GameObject>("CitizenParts/Bodypart/Hair").Select(part => part.GetComponent<SpriteRenderer>().sprite).ToArray();
			var masks = new[] { "FaceAccessory/Accessories_Face_BandannaGangster", "GlassesAccessory/Accessories_Face_Skull" }
				.Select(part => Resources.Load<GameObject>("CitizenParts/Accessories/" + part).GetComponent<SpriteRenderer>().sprite).ToArray();
			foreach (var member in crew)
			{
				Assert.IsTrue(Layer(member, "Bodypart/BodyType").enabled);
				Assert.IsTrue(Layer(member, "Bodypart/Eyes").enabled);
				Assert.IsFalse(Layer(member, "Clothes/Shirt").enabled);
				Assert.IsTrue(Layer(member, "Uniform").enabled);
				Assert.IsNotNull(Layer(member, "Uniform").sprite);
				foreach (var worn in new[] { Layer(member, "Accessories/Face"), Layer(member, "Accessories/Glasses") })
					Assert.IsFalse(worn.enabled && masks.Contains(worn.sprite), "A mask covers the face");
				var own = Layer(member, "Bodypart/Hair");
				Assert.IsTrue(own.sprite == null || hair.Contains(own.sprite), "The hair is not the citizen's own");
				Assert.AreEqual(!prefab.EndsWith("BrandStation"), own.enabled);
			}
		}

		[UnityTest]
		public IEnumerator ACitizenGetsTheirOwnClothesBackAfterWork()
		{
			var person = People("Citizens.Citizen_Civilian")[0];
			var before = Shown(person);
			var uniform = person.gameObject.AddComponent(GameType("Citizens.WorkUniform"));
			foreach (var job in new[] { "Police", "Doctor", "Firefighter" })
			{
				Call(uniform, "Wear", Enum.Parse(GameType("Special").GetNestedType("SpecialType"), job));
				CollectionAssert.AreNotEqual(before, Shown(person));
			}
			Call(uniform, "TakeOff");
			CollectionAssert.AreEqual(before, Shown(person));
			yield return null;
		}

		static string[] Shown(Component person) => person.GetComponentsInChildren<SpriteRenderer>(true)
			.Where(layer => layer.enabled && layer.sprite != null).Select(layer => layer.name + ":" + layer.sprite.name).ToArray();

		static SpriteRenderer Layer(Component person, string path) => person.transform.Find(Looks + path).GetComponent<SpriteRenderer>();
		static Component[] People(string type) => Object.FindObjectsByType(GameType(type)).Cast<Component>().ToArray();
		static Type GameType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
		static object Call(object target, string name, params object[] arguments) =>
			target.GetType().GetMethod(name, Members).Invoke(target, arguments);
	}
}
#endif
