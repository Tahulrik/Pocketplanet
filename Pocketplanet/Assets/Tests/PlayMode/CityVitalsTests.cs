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

		static string Sign()
		{
			var sign = Object.FindObjectsByType<Image>().Single(image => image.name == "Population change");
			return !sign.enabled ? "" : sign.sprite == Get<Sprite>(GameType("PixelIcon"), "Plus") ? "+" : "-";
		}

		[UnityTest]
		public IEnumerator TheNumberOfCitizens_ShowsWhetherItGrewOrShrankInTheLastMinute()
		{
			yield return new WaitForSeconds(62);
			Assert.AreEqual("", Sign(), "No change for a while");
			Call(Home, "SpawnRobber");
			yield return new WaitForSeconds(3);
			Assert.AreEqual("", Sign(), "A robber is no citizen");
			Object.Destroy(People("Citizen_Civilian")[0].gameObject);
			yield return new WaitForSeconds(3);
			Assert.AreEqual("-", Sign());
			yield return new WaitForSeconds(62);
			Assert.AreEqual("", Sign());
			yield return PlaceHome(Middle(Here) + 3);
			yield return Until(() => Sign() == "+", 30);
		}

		[UnityTest]
		public IEnumerator TheMainScreenFollowsHappinessAndWealth()
		{
			var vitals = (Component)Object.FindAnyObjectByType(GameType("CityVitals"));
			Fix(Get<object>(Game, "Mood"), -35);
			Fix(Game.GetComponent(GameType("Buildings.WealthGrowth")), 40f);
			Call(vitals, "Refresh");
			yield return null;
			Assert.AreEqual("Mood −35", State("Happiness"));
			Assert.AreEqual("Wealth +40", State("Wealth"));
		}
	}
}
#endif
