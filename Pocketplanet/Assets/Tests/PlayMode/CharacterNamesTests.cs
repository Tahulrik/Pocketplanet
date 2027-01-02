#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class CharacterNamesTests
	{
		[UnitySetUp]
		public IEnumerator StartTown()
		{
			yield return TestTown.Load();
			yield return null;
		}

		[UnityTest]
		public IEnumerator SpecialCharactersShowAReadableNameAndKeepTheirKey(
			[Values("Special_Charector_Ulrik", "Doctor Who 11.2", "Ninja_03", "Tronald Dump", "Blockwoman_002")] string key)
		{
			string expected = key switch
			{
				"Special_Charector_Ulrik" => "Ulrik",
				"Doctor Who 11.2" => "Doctor Who",
				"Ninja_03" => "Ninja",
				"Blockwoman_002" => "Blockwoman",
				"Tronald Dump" => "The Greatest business president",
				_ => key
			};
			var person = new GameObject(key);
			Assert.AreEqual(expected, NameOf(person));
			Assert.AreEqual(key, person.name);
			Object.Destroy(person);
			yield return null;
		}

		[UnityTest]
		public IEnumerator NoResidentCharacterShowsItsKey()
		{
			foreach (var special in Resources.LoadAll<GameObject>("CitizenParts/Special").Where(IsBonus))
				StringAssert.IsMatch(@"^[A-Za-z ]+$", NameOf(special));
			yield return null;
		}

		[UnityTest]
		public IEnumerator OrdinaryPeopleKeepTheirName()
		{
			var person = new GameObject("Freja Jensen(Clone)");
			Assert.AreEqual("Freja Jensen", NameOf(person));
			Object.Destroy(person);
			yield return null;
		}

		[UnityTest]
		public IEnumerator TheHeroNameMatchesTheResident([Values(0, 1)] int gender)
		{
			var hero = TestTown.FlyOut(Vector2.up * 2f, gender);
			yield return null;
			Assert.AreEqual(gender == 0 ? "Blockman" : "Blockwoman", NameOf(hero.gameObject));
		}

		static bool IsBonus(GameObject prefab)
		{
			var special = prefab.GetComponent(GameType("Special"));
			return special.GetType().GetField("type").GetValue(special).ToString() == "BonusCitizen";
		}

		static string NameOf(GameObject person) => (string)GameType("CharacterNames").GetMethod("Of").Invoke(null, new object[] { person });
		static Type GameType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
	}
}
#endif
