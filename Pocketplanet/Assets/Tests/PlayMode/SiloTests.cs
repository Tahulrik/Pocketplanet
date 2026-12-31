#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class SiloTests : SiloFixture
	{
		[UnityTest]
		public IEnumerator ANewSiloIsEmpty_AndIgnoresMeteors()
		{
			Assert.AreEqual(12, Get<int>(Prefab.GetComponent("EventCost"), "Cost"));
			Assert.AreEqual("No missiles or rocket pad yet", Contents());
			SpawnMeteor();
			yield return null;
			Assert.IsEmpty(Missiles());
		}

		[UnityTest]
		public IEnumerator PartsCostThreePoints_AndAThirdIsRefusedForFree()
		{
			int points = Points;
			Assert.IsTrue(Install(SiloPart.RocketPad));
			Assert.IsTrue(Install(SiloPart.Missiles));
			Assert.IsFalse(Install(SiloPart.Missiles));
			Assert.AreEqual(points - 2 * PartCost, Points);
			Assert.AreEqual("Rocket pad + Missiles", Contents());
			var facade = silo.transform.Find("Graphics/Building");
			Assert.IsNotNull(facade.Find("RocketPad 1").GetComponent<SpriteRenderer>().sprite);
			Assert.IsNotNull(facade.Find("Missiles 2").GetComponent<SpriteRenderer>().sprite);
			yield return null;
		}

		[UnityTest]
		public IEnumerator TheSecondBayNeedsTheCoreUpgrade()
		{
			yield return Build(made => silo = made);
			int points = Points;
			Assert.IsTrue(Install(SiloPart.RocketPad));
			Assert.IsFalse(Install(SiloPart.Missiles));
			StringAssert.Contains("core", Get<string>(LaunchBay(), "LockReason"));
			var bay = silo.transform.Find("Graphics/Building/Bay 2").GetComponent<SpriteRenderer>();
			Assert.AreEqual("BayFence", bay.sprite.name);
			Call(silo, "StartFire");
			Assert.IsFalse((bool)Call(silo, "TryUpgradeCore", game));
			Call(silo, "StopFire");
			Assert.IsTrue((bool)Call(silo, "TryUpgradeCore", game));
			Assert.IsFalse((bool)Call(silo, "TryUpgradeCore", game));
			Assert.AreEqual(points - PartCost - CoreUpgradeCost, Points);
			Assert.AreEqual("Bay", bay.sprite.name);
			Assert.IsTrue(Install(SiloPart.Missiles));
			Assert.AreEqual("Rocket pad + Missiles", Contents());
		}

		[UnityTest]
		public IEnumerator WithTooFewPoints_TheCoreStaysAsItIs()
		{
			yield return Build(made => silo = made);
			Call(game, "SpendGamePoint", Points - (CoreUpgradeCost - 1));
			Assert.IsFalse((bool)Call(silo, "TryUpgradeCore", game));
			Assert.AreEqual(CoreUpgradeCost - 1, Points);
		}

		[UnityTest]
		public IEnumerator WithTooFewPointsOrAFire_NothingIsInstalled()
		{
			Call(silo, "StartFire");
			Assert.IsFalse(Install(SiloPart.Missiles));
			Call(silo, "StopFire");
			Call(game, "SpendGamePoint", Points - (PartCost - 1));
			Assert.IsFalse(Install(SiloPart.Missiles));
			Assert.AreEqual(PartCost - 1, Points);
			yield return null;
		}

		[UnityTest]
		public IEnumerator ALauncherAddedDuringAnAttack_FiresAtTheFallingMeteor()
		{
			var meteor = SpawnMeteor();
			yield return null;
			Install(SiloPart.Missiles);
			Assert.AreEqual(meteor, Get<Component>(Missiles().Single(), "target"));
		}

		[UnityTest]
		public IEnumerator EachLauncherAllowsFourMissiles_AndLaunchersTakeTurns()
		{
			Install(SiloPart.Missiles);
			var meteor = SpawnMeteor();
			for (int i = 0; i < 10; i++)
				Call(silo, "DispatchMissile", meteor.gameObject);
			Assert.AreEqual(4, Missiles().Length);
			Install(SiloPart.Missiles);
			for (int i = 0; i < 10; i++)
				Call(silo, "DispatchMissile", meteor.gameObject);
			var fired = Missiles();
			Assert.AreEqual(8, fired.Length);
			Assert.AreEqual(2, fired.Count(missile => silo.transform.InverseTransformPoint(missile.transform.position).x < 0), "Fired from the left bay");
			yield return null;
		}

		[UnityTest]
		public IEnumerator InAShower_MissilesTakeDifferentMeteors_AndSkipExplodedOnes()
		{
			Install(SiloPart.Missiles);
			var meteors = Enumerable.Range(0, 3).Select(_ => SpawnMeteor()).ToArray();
			yield return null;
			CollectionAssert.AreEquivalent(meteors, Missiles().Select(missile => Get<Component>(missile, "target")));

			var spare = SpawnMeteor();
			var last = Missiles().Single(missile => Get<Component>(missile, "target") == spare);
			spare.GetType().GetField("isDestroyed").SetValue(spare, true);
			var fresh = SpawnMeteor(announce: false);
			Call(last, "FindTarget");
			Assert.AreEqual(fresh, Get<Component>(last, "target"));
		}

		[UnityTest]
		public IEnumerator MissilesFiredTogetherFromTheHatch_ClimbStraightUp()
		{
			for (int i = 0; i < 3; i++)
				SpawnMeteor(announce: false);
			Install(SiloPart.Missiles);
			var missiles = Missiles();
			Assert.AreEqual(3, missiles.Length);
			yield return null;
			var start = missiles[0].transform.position;
			var heading = missiles[0].transform.rotation;
			float startSpeed = Get<float>(missiles[0], "speed");
			yield return new WaitUntil(() => Get<bool>(missiles[0], "launched"));
			yield return new WaitForSeconds(.5f);
			foreach (var missile in missiles)
			{
				var climb = Quaternion.Inverse(heading) * (missile.transform.position - start);
				Assert.AreEqual(0, climb.x, .005f, "Pushed sideways");
				float speed = Get<float>(missile, "speed");
				float flown = (speed - startSpeed) / Get<float>(missile, "speedIncrease");
				Assert.Greater(flown, .3f);
				Assert.AreEqual(flown * (startSpeed + speed) / 2, climb.y, .05f, "Thrown out of the shaft");
			}
		}

		[UnityTest]
		public IEnumerator OnlyTheFiringBayOpensItsDoors_AndShutsThemAgain()
		{
			Install(SiloPart.Missiles);
			Install(SiloPart.Missiles);
			var meteor = SpawnMeteor(announce: false);
			Call(silo, "DispatchMissile", meteor.gameObject);
			var missile = Missiles().Single();
			Assert.AreEqual(0f, Openness(1));
			yield return new WaitUntil(() => Get<bool>(missile, "launched"));
			Assert.AreEqual(1f, Openness(1), .01f, "Shut at launch");
			Assert.AreEqual(0f, Openness(2));
			yield return new WaitForSeconds(2f);
			Assert.AreEqual(0f, Openness(1), "Still open after the launch");
		}

		[UnityTest]
		public IEnumerator ASecondLaunch_KeepsTheDoorsOpen()
		{
			Install(SiloPart.Missiles);
			var meteor = SpawnMeteor(announce: false);
			Call(silo, "DispatchMissile", meteor.gameObject);
			var first = Missiles().Single();
			yield return new WaitForSeconds(1f);
			Call(silo, "DispatchMissile", meteor.gameObject);
			var second = Missiles().Single(missile => missile != first);
			yield return new WaitUntil(() => Get<bool>(first, "launched"));
			while (!Get<bool>(second, "launched"))
			{
				Assert.AreEqual(1f, Openness(1), .01f);
				yield return null;
			}
			Assert.AreEqual(1f, Openness(1), .01f);
		}

		[UnityTest]
		public IEnumerator AMissileFollowsItsShaft_WhenTheLayerChangesDuringTheCountdown()
		{
			Install(SiloPart.Missiles);
			var meteor = SpawnMeteor(announce: false);
			Call(silo, "DispatchMissile", meteor.gameObject);
			yield return null;
			var missile = Missiles().Single();
			var row = silo.GetComponent<RowDepthStyle>().Row;
			BuildRowSelection.Active.Select(SurfaceRows.FrontToBack.First(other => other != row));
			yield return null;
			yield return null;
			Assert.Less(Vector2.Distance((Vector2)Call(silo, "ShaftPoint", 0), missile.transform.position), .001f);
			Assert.AreEqual(RowDepth.SortingOrder(row, RowDepthKind.Building) - 1, missile.GetComponent<SpriteRenderer>().sortingOrder);
		}

		float Openness(int bay) =>
			Get<float>(silo.transform.Find($"Graphics/Building/Missiles {bay}").GetComponent("SiloDoors"), "Openness");

		[UnityTest]
		public IEnumerator TheLaunchBayUnlocksWithALauncher([Values] bool openedFirst)
		{
			if (openedFirst)
			{
				Assert.IsNotNull(Get<string>(LaunchBay(), "LockReason"));
				int points = Points;
				Assert.IsFalse((bool)Call(LaunchBay(), "TryUpgrade", game));
				Assert.AreEqual(points, Points);
			}
			Install(SiloPart.RocketPad);
			Assert.IsFalse((bool)Call(LaunchBay(), "TryUpgrade", game));
			Install(SiloPart.Missiles);
			Assert.IsTrue((bool)Call(LaunchBay(), "TryUpgrade", game));
			Call(LaunchBay(), "FinishWork");
			Assert.AreEqual(5, Get<int>(silo, "MaxWorkers"));
			yield return null;
		}

		[UnityTest]
		public IEnumerator Orbit_PrefersAPad_ThenAFreeSlot_OverANearerSilo()
		{
			Component other = null;
			yield return Build(made => other = made);
			float here = PlanetHost.Active.Planet.Frame.ToCoord(silo.transform.position).Arc;
			Assert.AreEqual(silo, Call(Orbit, "Nearest", here));
			Install(SiloPart.Missiles);
			Install(SiloPart.Missiles);
			Assert.AreEqual(other, Call(Orbit, "Nearest", here));
			Component third = null;
			yield return Build(made => third = made);
			Assert.IsTrue((bool)Call(third, "TryInstall", SiloPart.RocketPad, game));
			Assert.AreEqual(third, Call(Orbit, "Nearest", here));
		}
	}
}
#endif
