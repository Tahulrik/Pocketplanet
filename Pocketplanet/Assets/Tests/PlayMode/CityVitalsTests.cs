#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace PocketPlanet.PlayTests
{
	public class CityVitalsTests : TownTest
	{
		static string State(string name) => Object.FindObjectsByType<Text>().Single(text => text.name == name + " state").text;

		static void Fix(object reading, object level) => reading.GetType().GetProperty("Fixed", Members).SetValue(reading, level);

		[UnityTest]
		public IEnumerator TheMainScreenFollowsHappinessAndWealth()
		{
			var vitals = (Component)Object.FindAnyObjectByType(GameType("CityVitals"));
			Fix(Get<object>(Game, "Mood"), 20);
			Fix(Game.GetComponent(GameType("Buildings.WealthGrowth")), System.Enum.Parse(GameType("Buildings.WealthLevel"), "Poor"));
			Call(vitals, "Refresh");
			yield return null;
			Assert.AreEqual("Happy 20", State("Happiness"));
			Assert.AreEqual("Poor", State("Wealth"));
		}
	}
}
#endif
