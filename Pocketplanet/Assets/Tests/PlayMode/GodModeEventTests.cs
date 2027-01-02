#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class GodModeEventTests : TownTest
	{
		static object[] Events => ((IEnumerable)GameType("GodModeEvent").GetField("All", Members).GetValue(null)).Cast<object>().ToArray();

		static GameObject CardOf(object happening)
		{
			var tray = (Component)Object.FindAnyObjectByType(GameType("EventCards"), FindObjectsInactive.Include);
			return tray.transform.Find(Get<string>(happening, "Name") + " Button").gameObject;
		}

		static void GodMode(bool on) => GameType("GodMode").GetProperty("Enabled", Members).SetValue(null, on);

		[TearDown]
		public void LeaveGodMode() => GodMode(false);

		[UnityTest]
		public IEnumerator TheEntireEventsMenu_IsOnlyShownInGodMode()
		{
			yield return null;
			Assert.IsNotEmpty(Events);
			var hud = (Component)Object.FindAnyObjectByType(GameType("CityHudLayout"));
			var trigger = Get<GameObject>(hud, "eventsButton");
			var panel = Get<RectTransform>(hud, "eventsPanel");
			foreach (bool on in new[] { false, true, false, true })
			{
				GodMode(on);
				yield return null;
				yield return null;
				Assert.AreEqual(on, trigger.activeInHierarchy);
				Assert.AreEqual(on, panel.gameObject.activeInHierarchy);
				Assert.AreEqual(0, panel.anchoredPosition.x, .1f);
				if (!on)
					continue;
				Assert.IsNotNull(panel.GetComponentsInChildren(GameType("DragObjectToWorld")).Single(card => card.transform.parent.name == "Fire Button"));
				foreach (var happening in Events)
					Assert.IsTrue(CardOf(happening).activeInHierarchy, Get<string>(happening, "Name"));
				trigger.GetComponent<Button>().onClick.Invoke();
				yield return null;
			}
		}

		[UnityTest]
		public IEnumerator ATap_StartsTheEvent()
		{
			GodMode(true);
			yield return null;
			yield return null;
			CardOf(Events.Single(one => Get<string>(one, "Name") == "Bird strike")).GetComponentInChildren<Button>().onClick.Invoke();
			Assert.IsTrue(Get<bool>(Game.GetComponent("AirAccidents"), "birdsAreWaiting"));
		}

		[UnityTest]
		public IEnumerator StarterParkCanBuildACoasterBeforeTheFirstExpansion()
		{
			yield return Build("ThemePark", Middle(Here) - 3);
			var coaster = System.Enum.Parse(GameType("Buildings.Exhibit"), "Coaster");
			Assert.IsFalse((bool)Call(Made, "Buy", 1, coaster, Game));
			GodMode(true);
			Set(Game, "gamePoints", 0);
			Assert.IsTrue((bool)Call(Made, "Buy", 1, coaster, Game));
			var facade = Get<SpriteRenderer>(Made, "Facade").transform;
			Assert.IsFalse(facade.Find("Coaster2").gameObject.activeSelf);
			Assert.That(Get<float>(Get<object>(Made, "Work"), "SecondsLeft"), Is.InRange(5f, 10f));
			yield return Until(() => Get<object>(Made, "Work") == null, 11);
			Assert.IsTrue(facade.Find("Tracks").GetComponent<SpriteRenderer>().sprite);
			Assert.IsTrue(facade.Find("Coaster2").gameObject.activeSelf);
		}

		[Test]
		public void EachHasAnIcon()
		{
			foreach (var happening in Events)
				Assert.IsNotNull(Call(GameType("BuildingIcons"), "Menu", Get<string>(happening, "Icon")), Get<string>(happening, "Name"));
		}
	}
}
#endif
