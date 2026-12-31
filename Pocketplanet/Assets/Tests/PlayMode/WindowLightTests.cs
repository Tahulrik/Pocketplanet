#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class WindowLightTests : TownTest
	{
		static int LitAt(Array plan, float hour) => plan.Cast<object>().Count(window => (bool)Call(window, "Include", hour));

		[Test]
		public void WindowsSwitchOneByOne_OnAroundSunset_AndOffAroundSunrise()
		{
			var plan = (Array)Call(GameType("Buildings.LightHours"), "Plan", 40, 7);
			Assert.AreEqual(0, LitAt(plan, 0), "Noon");
			int night = LitAt(plan, 180);
			Assert.That(night, Is.InRange(20, 39), "Midnight");
			Assert.That(LitAt(plan, 97), Is.InRange(1, night - 1), "Sunset");
			Assert.That(LitAt(plan, 275), Is.InRange(1, night - 1), "Sunrise");
			Assert.AreEqual(0, LitAt(plan, 310), "Morning");
		}

		[Test]
		public void ASmallShop_LightsEveryWindow()
		{
			for (int seed = 0; seed < 50; seed++)
				Assert.AreEqual(5, LitAt((Array)Call(GameType("Buildings.LightHours"), "Plan", 5, seed), 180));
		}

		[UnityTest]
		public IEnumerator AHomeIsLitAtNight_DarkByDay_AndDarkWithoutPower()
		{
			Time.timeScale = 1;
			TurnSunTo(180);
			yield return new WaitForSeconds(.4f);
			Assert.Greater(LitWindows(), 0, "Night");
			TurnSunTo(0);
			yield return new WaitForSeconds(.4f);
			Assert.AreEqual(0, LitWindows(), "Day");
			TurnSunTo(180);
			foreach (Component plant in Object.FindObjectsByType(GameType("Buildings.UtilityPlant")))
				if (Get<object>(plant, "Service").ToString() == "Power")
					Call(plant, "Kill");
			yield return new WaitForSeconds(.4f);
			Assert.AreEqual(0, LitWindows(), "Power cut");
		}

		int LitWindows() => Get<bool[]>(Home.GetComponent(GameType("Buildings.WindowLights")), "lit").Count(on => on);

		void TurnSunTo(float degreesFromHome)
		{
			var sky = GameObject.Find("Sun").transform.parent;
			var sun = sky.Find("Sun");
			float turn = Vector2.SignedAngle(sun.position, Home.transform.position) + degreesFromHome;
			sky.RotateAround(Vector3.zero, Vector3.forward, turn);
		}
	}
}
#endif
