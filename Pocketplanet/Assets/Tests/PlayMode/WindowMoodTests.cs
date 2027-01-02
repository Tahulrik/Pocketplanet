#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class WindowMoodTests : TownTest
	{
		Component Mood => Home.GetComponent(GameType("Buildings.WindowMood"));
		IReadOnlyList<Rect> Windows => Get<IReadOnlyList<Rect>>(Call(GameType("Buildings.FacadeMap"), "For", Get<SpriteRenderer>(Home, "Facade").sprite.name), "Windows");
		int Open => Windows.Count(window => (bool)Call(Mood, "IsOpen", window));
		int Drawn => Home.GetComponentsInChildren<MeshFilter>().Single(part => part.name == "Window mood").sharedMesh.vertexCount;

		IEnumerator Feel(int happiness)
		{
			var city = Get<object>(Game, "Mood");
			city.GetType().GetProperty("Fixed", Members).SetValue(city, happiness);
			yield return new WaitForSeconds(2.2f);
		}

		[UnityTest]
		public IEnumerator Shutters_CloseOneByOne_OnlyBelowMinusTwenty()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30);
			yield return Feel(-18);
			Assert.AreEqual(Windows.Count, Open);
			Assert.AreEqual(0, Drawn);
			yield return Feel(-50);
			Assert.That(Open, Is.GreaterThan(0).And.LessThan(Windows.Count));
			yield return Feel(-90);
			Assert.AreEqual(0, Open);
		}

		[UnityTest]
		public IEnumerator HappyPeople_PutOutMoreFlowers_AndWealthDoesNot()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30);
			yield return Feel(10);
			Call(Get<object>(Home, "Wealth"), "Set", 100f);
			yield return null;
			Assert.AreEqual(0, Drawn);
			yield return Feel(30);
			int some = Drawn;
			Assert.Greater(some, 0);
			yield return Feel(60);
			Assert.Greater(Drawn, some);
			Assert.AreEqual(Windows.Count, Open);
		}
	}
}
#endif
