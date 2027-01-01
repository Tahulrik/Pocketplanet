#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class WindowWatchTests : TownTest
	{
		Component Watch => Home.GetComponent(GameType("Buildings.WindowWatch"));
		Component Opened => Get<Component>(Watch, "open");

		[UnitySetUp]
		public IEnumerator WaitForSomebodyAtHome()
		{
			yield return null;
			SetSun(0f);
			yield return Until(() => Residents().Any(), 120, "Nobody came home");
			Time.timeScale = 1;
			Set(Watch, "nextLook", float.PositiveInfinity);
			if (Opened != null)
				Object.Destroy(Opened.gameObject);
			yield return null;
			yield return null;
		}

		IEnumerable<GameObject> Residents() =>
			Get<List<GameObject>>(Home, "PeopleInside").Intersect(Get<List<GameObject>>(Home, "Inhabitants"));

		[UnityTest]
		public IEnumerator AResident_LooksOutAndGoesAwayAgain()
		{
			Call(Watch, "LookOut");
			Assert.IsTrue(Opened != null);
			Assert.Contains(Get<GameObject>(Watch, "onlooker"), Residents().ToArray());
			var onlooker = Opened.transform.Find("Onlooker");
			Assert.Less(Quaternion.Angle(Quaternion.identity, onlooker.GetChild(0).localRotation), .1f, "Leans over");
			yield return Until(() => Opened == null, 15, "The window stays open");
		}

		[UnityTest]
		public IEnumerator NobodyLooksOut_OfAnEmptyHome()
		{
			Get<List<GameObject>>(Home, "PeopleInside").Clear();
			Call(Watch, "LookOut");
			Assert.IsTrue(Opened == null);
			yield return null;
		}

		[UnityTest]
		public IEnumerator BehindClosedShutters_NobodyLooksOut()
		{
			Call(Watch, "LookOut");
			Assert.IsTrue(Opened != null);
			var mood = Home.GetComponent(GameType("Buildings.WindowMood"));
			((Behaviour)mood).enabled = false;
			Set(mood, "closed", 1000);
			Assert.IsEmpty((IEnumerable<int>)Call(Watch, "UsableWindows"));
			yield return Until(() => Opened == null, 4, "The window stays open");
		}

		[UnityTest]
		public IEnumerator AFire_EndsIt()
		{
			Call(Watch, "LookOut");
			Assert.IsTrue(Opened != null);
			Call(Home, "StartFire");
			yield return null;
			yield return null;
			Assert.IsTrue(Opened == null);
			Call(Watch, "LookOut");
			Assert.IsTrue(Opened == null);
		}

		[UnityTest]
		public IEnumerator AtNight_OnlyLitWindowsAreUsed()
		{
			SetSun(180f);
			yield return new WaitForSeconds(.5f);
			var lights = Home.GetComponent(GameType("Buildings.WindowLights"));
			foreach (int window in (IEnumerable<int>)Call(Watch, "UsableWindows"))
				Assert.IsTrue((bool)Call(lights, "IsLit", window));
			foreach (Component plant in Object.FindObjectsByType(GameType("Buildings.UtilityPlant")))
				if (Get<object>(plant, "Service").ToString() == "Power")
					Call(plant, "Kill");
			yield return new WaitForSeconds(.5f);
			Assert.IsEmpty((IEnumerable<int>)Call(Watch, "UsableWindows"));
		}

		void SetSun(float degreesFromHome)
		{
			var sky = GameObject.Find("Sun").transform.parent;
			float turn = Vector2.SignedAngle(sky.Find("Sun").position, Home.transform.position) + degreesFromHome;
			sky.RotateAround(Vector3.zero, Vector3.forward, turn);
		}
	}
}
#endif
