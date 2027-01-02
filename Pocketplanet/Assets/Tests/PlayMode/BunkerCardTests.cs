#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class BunkerCardTests : TownTest
	{
		static object Network => District("Network");
		static int Count => ((IEnumerable)Get<object>(Network, "Shelters")).Cast<object>().Count();
		static object Selector => Object.FindAnyObjectByType(GameType("WorldTapSelector"));
		static object Selection => Get<object>(Selector, "Selection");
		int Points => Get<int>(Game, "gamePoints");

		Component spawner;
		object finger;

		[TearDown]
		public void LetGoOfCard()
		{
			if (spawner != null)
				Object.Destroy(spawner.gameObject);
		}

		IEnumerator HoldOver(float arc)
		{
			Time.timeScale = 1;
			var rig = (Component)Get<object>(GameType("CameraRig"), "Controller");
			rig.GetType().GetMethod("FocusOn", new[] { typeof(Vector2) }).Invoke(rig, new object[] { Frame.ToWorld(new PlanetCoord(arc, -.6f)) });
			yield return new WaitForSecondsRealtime(3f);
			var card = new GameObject("Held card", typeof(SpriteRenderer));
			card.SetActive(false);
			spawner = card.AddComponent(GameType("ObjectSpawner"));
			var prefab = Prefab("Bunker");
			var type = spawner.GetType();
			finger = System.Activator.CreateInstance(type.GetField("SpawnFinger").FieldType);
			finger.GetType().GetField("ScreenPosition").SetValue(finger, (Vector2)Camera.main.WorldToScreenPoint(Frame.ToWorld(new PlanetCoord(arc, -.5f))));
			type.GetField("SpawnFinger").SetValue(spawner, finger);
			type.GetField("prefab").SetValue(spawner, prefab);
			type.GetField("costScript").SetValue(spawner, prefab.GetComponent(GameType("EventCost")));
			type.GetField("currentType").SetValue(spawner, System.Enum.Parse(GameType("EventCategory"), "Building"));
			card.SetActive(true);
			yield return null;
			yield return null;
		}

		bool Fits => Get<bool>(Get<object>(spawner, "Spot"), "Fits");

		[UnityTest]
		public IEnumerator Card_BuildsWhereItIsLetGo_AndChargesOnce([Values(0f, .37f, .81f)] float shift)
		{
			Call(Game, "AddGamePoints", 10);
			int points = Points;
			float arc = Middle(Here) + shift;
			yield return HoldOver(arc);
			Assert.IsTrue(Fits);
			Call(spawner, "OnFingerUp", finger);
			yield return null;
			Assert.AreEqual(1, Count);
			Assert.IsTrue(Get<bool>(((IEnumerable)Get<object>(Network, "Shelters")).Cast<object>().Single(), "IsUnderConstruction"));
			Assert.AreEqual(points - 2, Points);
			Assert.AreEqual(arc, ArcOf(((IEnumerable)Get<object>(Network, "Shelters")).Cast<Component>().Single()), .02f);
		}

		[UnityTest]
		public IEnumerator OccupiedGround_RefusesForFree()
		{
			Call(Game, "AddGamePoints", 10);
			float arc = Middle(Here);
			Call(Network, "Build", arc);
			int points = Points;
			yield return HoldOver(arc + .3f);
			Assert.IsFalse(Fits);
			Call(spawner, "OnFingerUp", finger);
			Assert.AreEqual(1, Count);
			Assert.AreEqual(points, Points);
		}

		[UnityTest]
		public IEnumerator CancelledCard_BuildsNothing_AndIsFree()
		{
			Call(Game, "AddGamePoints", 10);
			int points = Points;
			yield return HoldOver(Middle(Here));
			Call(spawner, "CancelPlacement");
			yield return null;
			Assert.AreEqual(0, Count);
			Assert.AreEqual(points, Points);
		}

		[UnityTest]
		public IEnumerator RemovingASelectedBunker_ClearsTheSelection_AndItsTunnel()
		{
			float arc = Middle(Here);
			var bunker = (Component)Call(Network, "Build", arc);
			var other = Call(Network, "Build", arc + 1.4f);
			Assert.IsTrue((bool)Call(Network, "Link", bunker, other));
			var tunnel = ((IEnumerable)Get<object>(Network, "Tunnels")).Cast<Component>().Single();
			Call(Selection, "Select", bunker.gameObject);
			Call(Network, "Remove", bunker);
			yield return null;
			yield return null;
			Assert.IsFalse(Get<bool>(Selection, "HasTarget"));
			Assert.IsTrue(tunnel == null);
		}

		[UnityTest]
		public IEnumerator CallingShelter_DuringAnAlarm_KeepsTheAlarm()
		{
			var emergency = District("Emergency");
			var bunker = Call(Network, "Build", Middle(Here));
			Call(emergency, "Alert", 5f);
			Call(emergency, "CallDrill", bunker);
			Assert.IsTrue(Get<bool>(emergency, "Active"));
			Call(emergency, "AllClear");
			Assert.IsFalse(Get<bool>(emergency, "Active"));
			yield return null;
		}
	}
}
#endif
