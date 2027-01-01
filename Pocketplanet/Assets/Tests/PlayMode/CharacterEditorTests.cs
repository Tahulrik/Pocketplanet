#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class CharacterEditorTests : TownTest
	{
		const string Looks = "GraphicsParent/Graphics/Close/";

		Component person;
		Component body;
		object style;

		static Type Editor => GameType("CharacterEditor");
		static List<GameObject> WellKnown => Get<List<GameObject>>(Get<object>(GameType("CitizenManager"), "instance"), "spawnedBonusCitizens");
		static bool IsOpen => Get<bool>(Editor, "IsOpen");

		IEnumerator MeetSomebody()
		{
			person = null;
			yield return Until(() => (person = People("Citizen_Civilian").FirstOrDefault(one => !Get<bool>(one, "inBuilding") && !WellKnown.Contains(one.gameObject))) != null, 90);
			Put(person, ArcOf(Home) + 1);
			body = person.GetComponent(GameType("Citizen"));
			style = Call(GameType("Citizens.CitizenStyle"), "Of", body);
		}

		[TearDown]
		public void CloseEditor()
		{
			foreach (var editor in Object.FindObjectsByType(Editor))
				Object.DestroyImmediate(editor is Component open ? open.gameObject : editor);
			Time.timeScale = 1f;
		}

		object Slot(string title)
		{
			var wardrobe = Activator.CreateInstance(GameType("CharacterWardrobe"), (object)body);
			return Get<IEnumerable>(wardrobe, "Tabs").Cast<object>().SelectMany(tab => Get<IEnumerable>(tab, "Slots").Cast<object>())
				.Single(slot => Get<string>(slot, "Title") == title);
		}

		static void Wear(object slot, int piece) =>
			Get<Delegate>(slot, "Wear").DynamicInvoke(Get<IEnumerable>(slot, "Pieces").Cast<object>().ElementAt(piece));

		SpriteRenderer Layer(string path) => person.transform.Find(Looks + path).GetComponent<SpriteRenderer>();

		void SetAge(int age) => style.GetType().GetProperty("Age").SetValue(style, age);

		object Saved()
		{
			var values = Activator.CreateInstance(GameType("Saving.SavedValues"));
			Call(Files(), "Save", body, values);
			return values;
		}

		static object Files() => Activator.CreateInstance(GameType("Saving.SavedLooks"),
			Activator.CreateInstance(GameType("Saving.CitizenWardrobe"), Get<object>(GameType("CitizenManager"), "instance")));

		[UnityTest]
		public IEnumerator TheCityWaitsWhileTheScreenIsOpen()
		{
			yield return MeetSomebody();
			float pace = Time.timeScale;
			Assert.IsTrue((bool)Call(Editor, "Open", person));
			yield return null;
			Assert.IsTrue(IsOpen);
			Assert.AreEqual(0f, Time.timeScale);
			Assert.IsTrue(Get<bool>(GameType("CityInterior"), "IsOpen"));
			Call(Object.FindAnyObjectByType(Editor), "Close");
			yield return null;
			yield return null;
			Assert.IsFalse(IsOpen);
			Assert.AreEqual(pace, Time.timeScale);
		}

		[UnityTest]
		public IEnumerator LookingWithoutChangingKeepsALongName()
		{
			yield return MeetSomebody();
			person.name = "Somebody With A Name Longer Than The Field";
			Call(Editor, "Open", person);
			yield return null;
			Call(Object.FindAnyObjectByType(Editor), "Close");
			yield return null;
			Assert.IsNull(Get<string>(style, "ChosenName"));
		}

		[UnityTest]
		public IEnumerator ABaldPersonGetsABlackBeard()
		{
			yield return MeetSomebody();
			Wear(Slot("Beard"), 1);
			Layer("Bodypart/Hair").sprite = null;
			Layer("Bodypart/Hair").color = Color.magenta;
			Call(style, "Begin");
			SetAge(25);
			Assert.AreEqual(Color.black, Layer("Accessories/Face").color);
		}

		[UnityTest]
		public IEnumerator HairTurnsGrayWithAge_UnlessThePlayerDyedIt()
		{
			yield return MeetSomebody();
			SetAge(25);
			var young = Layer("Bodypart/Hair").color;
			SetAge(85);
			Assert.AreNotEqual(young, Layer("Bodypart/Hair").color);
			Assert.IsNotNull(Layer("Lines").sprite);
			SetAge(25);
			Assert.AreEqual(young, Layer("Bodypart/Hair").color);
			Assert.IsFalse(Layer("Lines").gameObject.activeSelf);
			Call(style, "DyeHair", Color.red);
			SetAge(85);
			Assert.AreEqual(Color.red, Layer("Bodypart/Hair").color);
		}

		[UnityTest]
		public IEnumerator PickedClothesGoBeforeWealth_ButNotBeforeAUniform()
		{
			yield return MeetSomebody();
			Call(Get<object>(Home, "Wealth"), "Set", Enum.Parse(GameType("Buildings.WealthLevel"), "Wealthy"));
			yield return new WaitForSeconds(1.2f);
			Assert.IsTrue(Layer("Wealth outfit").enabled);
			Wear(Slot("Top"), 2);
			yield return new WaitForSeconds(1.2f);
			Assert.IsFalse(Layer("Wealth outfit").enabled);

			if (!person.TryGetComponent(GameType("Citizens.WorkUniform"), out var uniform))
				uniform = person.gameObject.AddComponent(GameType("Citizens.WorkUniform"));
			Call(uniform, "Wear", Enum.Parse(GameType("Special").GetNestedType("SpecialType"), "Police"));
			Assert.IsTrue(Layer("Uniform").enabled);
			Assert.IsFalse(Layer("Clothes/Shirt").enabled);
		}

		[UnityTest]
		public IEnumerator ASuitTakesThePlaceOfTrousersAndJacket()
		{
			yield return MeetSomebody();
			Wear(Slot("Jacket"), 1);
			Assert.IsTrue(Layer("Clothes/Jacket").gameObject.activeSelf);
			Wear(Slot("Suit, dress"), 1);
			Assert.IsFalse(Layer("Clothes/Jacket").gameObject.activeSelf);
			Assert.IsFalse(Layer("Clothes/Pants").gameObject.activeSelf);
			Wear(Slot("Suit, dress"), 0);
			Assert.IsTrue(Layer("Clothes/Pants").gameObject.activeSelf);
			Assert.IsNotNull(Layer("Clothes/Pants").sprite);
			Wear(Slot("Suit, dress"), 1);
			Wear(Slot("Top"), 1);
			Assert.IsFalse(Layer("Clothes/Suit").gameObject.activeSelf);
		}

		[UnityTest]
		public IEnumerator ANameIsShown_AndAnEmptyOneGivesTheOldOneBack()
		{
			yield return MeetSomebody();
			string own = person.name;
			Call(style, "Rename", " <b>Planet ");
			Assert.AreEqual("bPlanet", Call(GameType("CharacterNames"), "Of", person.gameObject));
			Assert.AreEqual(own, person.name);
			Call(style, "Rename", "  ");
			Assert.AreEqual(own, Call(GameType("CharacterNames"), "Of", person.gameObject));
		}

		[UnityTest]
		public IEnumerator UndoBringsBackEverything()
		{
			yield return MeetSomebody();
			var before = Shown();
			var snapshot = Activator.CreateInstance(GameType("LooksSnapshot"), (object)body);
			SetAge(Get<int>(style, "Age") > 50 ? 20 : 80);
			Wear(Slot("Suit, dress"), 2);
			Wear(Slot("Tie and belt"), 11);
			Wear(Slot("Mouth"), 1);
			CollectionAssert.AreNotEqual(before, Shown());
			Call(snapshot, "Return");
			CollectionAssert.AreEqual(before, Shown());
		}

		[UnityTest]
		public IEnumerator ChoicesSurviveSaving()
		{
			yield return MeetSomebody();
			SetAge(67);
			Call(style, "Rename", "Grandpa");
			Wear(Slot("Jacket"), 2);
			Wear(Slot("Mouth"), 2);
			Call(style, "DyeHair", Color.blue);
			var saved = Saved();
			var before = Shown();
			SetAge(20);
			Call(style, "Rename", "");
			Wear(Slot("Jacket"), 0);
			Wear(Slot("Mouth"), 0);
			Call(Files(), "Load", body, saved);
			CollectionAssert.AreEqual(before, Shown());
			Assert.AreEqual(67, Get<int>(style, "Age"));
			Assert.AreEqual("Grandpa", Get<string>(style, "ChosenName"));
			Assert.IsTrue(Get<bool>(style, "HasChosenClothes"));
		}

		[UnityTest]
		public IEnumerator SomebodyFromAnOlderSaveOnlyGetsAnAge()
		{
			yield return MeetSomebody();
			SetAge(20);
			var old = Activator.CreateInstance(GameType("Saving.SavedValues"));
			var entries = Get<IList>(old, "entries");
			foreach (var entry in Get<IList>(Saved(), "entries"))
				if (!new[] { "age", "chosen name", "chosen clothes", "natural hair", "dyed hair" }.Contains(Get<string>(entry, "name")))
					entries.Add(entry);
			var clothes = Shown().Where(layer => layer.StartsWith("Shirt") || layer.StartsWith("Eyes") || layer.StartsWith("BodyType")).ToArray();
			Call(Files(), "Load", body, old);
			CollectionAssert.AreEqual(clothes, Shown().Where(layer => layer.StartsWith("Shirt") || layer.StartsWith("Eyes") || layer.StartsWith("BodyType")));
			Assert.That(Get<int>(style, "Age"), Is.InRange(18, 90));
			Assert.IsNull(Get<string>(style, "ChosenName"));
			Assert.IsFalse(Get<bool>(style, "HasChosenClothes"));
		}

		[UnityTest]
		public IEnumerator SpecialCharactersCannotBeEdited()
		{
			yield return MeetSomebody();
			Assert.IsNotNull(Call(Editor, "Editable", person));
			var known = WellKnown;
			known.Add(person.gameObject);
			var editable = Call(Editor, "Editable", person);
			known.Remove(person.gameObject);
			Assert.IsNull(editable);
		}

		string[] Shown() => person.transform.Find(Looks).GetComponentsInChildren<SpriteRenderer>()
			.Where(layer => layer.sprite != null && !layer.name.StartsWith("Wealth"))
			.Select(layer => $"{layer.name}:{layer.sprite.name}:{ColorUtility.ToHtmlStringRGB(layer.color)}:{layer.sortingOrder}").ToArray();
	}
}
#endif
