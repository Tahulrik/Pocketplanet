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
		public IEnumerator TheirCards_AreOnlyShownInGodMode()
		{
			yield return null;
			Assert.IsNotEmpty(Events);
			foreach (bool on in new[] { false, true, false })
			{
				GodMode(on);
				yield return null;
				yield return null;
				foreach (var happening in Events)
					Assert.AreEqual(on, CardOf(happening).activeSelf, Get<string>(happening, "Name"));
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

		[Test]
		public void EachHasAnIcon()
		{
			foreach (var happening in Events)
				Assert.IsNotNull(Resources.Load<Sprite>("Icons/" + Get<string>(happening, "Icon")), Get<string>(happening, "Name"));
		}
	}
}
#endif
