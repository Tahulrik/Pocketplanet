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
	public class RocketTests : SiloFixture
	{
		const int RocketCost = 3;
		const string SatelliteName = "Communications satellite";

		RocketYard Yard => Get<RocketYard>(silo, "Rockets");
		int InSpace => Get<int>(Orbit, "Count");
		int Happiness => 3 * Get<int>(Orbit, "Satellites");
		bool Order() => (bool)Call(silo, "TryBuildRocket", game);
		bool Launch() => (bool)Call(Orbit, "Launch", silo);
		void Construct(float seconds) => Call(Get<object>(silo, "Pads"), "Advance", seconds);
		void Fly(float seconds) => Call(Orbit, "Move", seconds);
		static Transform Standing(Component at, int pad) => at.transform.Find($"Graphics/Building/Rocket {pad}");

		void OrderFinished()
		{
			Assert.IsTrue(Order());
			Construct(RocketYard.BuildSeconds);
		}

		void SendUp(int count)
		{
			for (int i = 0; i < count; i++)
			{
				OrderFinished();
				Assert.IsTrue(Launch());
				Fly(4.1f);
			}
		}

		[UnityTest]
		public IEnumerator ARocketNeedsAPad_CostsThreePoints_AndFillsThePad()
		{
			int points = Points;
			Assert.IsFalse(Order());
			Install(SiloPart.RocketPad);
			points -= PartCost;
			Assert.IsTrue(Order());
			Assert.IsFalse(Order(), "One rocket per pad");
			Assert.AreEqual(points - RocketCost, Points);
			Install(SiloPart.RocketPad);
			Assert.IsTrue(Order());
			Assert.IsNotNull(Standing(silo, 1));
			Assert.IsNotNull(Standing(silo, 2));
			yield return null;
		}

		[UnityTest]
		public IEnumerator WithTooFewPoints_NoRocketIsOrdered()
		{
			Install(SiloPart.RocketPad);
			Call(game, "SpendGamePoint", Points - (RocketCost - 1));
			Assert.IsFalse(Order());
			Assert.AreEqual(RocketCost - 1, Points);
			yield return null;
		}

		[UnityTest]
		public IEnumerator SectionsArriveOneAfterAnother_InPlayTime()
		{
			Install(SiloPart.RocketPad);
			Order();
			yield return new WaitForSeconds(.5f);
			Assert.That(Yard.ProgressAt(0).Value, Is.InRange(.02f, .06f));
			Assert.AreEqual(1, Sections());
			Construct(8f);
			Assert.AreEqual(2, Sections());
			Construct(6f);
			Assert.AreEqual(3, Sections());
			Construct(20f);
			var parts = Standing(silo, 1).GetComponentsInChildren<SpriteRenderer>();
			for (int i = 1; i < parts.Length; i++)
				Assert.AreEqual(parts[i - 1].transform.localPosition.y + parts[i - 1].sprite.bounds.size.y,
					parts[i].transform.localPosition.y, .001f, "Sections touch");
		}

		int Sections() => Standing(silo, 1).GetComponentsInChildren<SpriteRenderer>().Count(part => part.enabled);

		[UnityTest]
		public IEnumerator AFirePausesConstruction_AndTheRocketSurvivesIt()
		{
			Install(SiloPart.RocketPad);
			Install(SiloPart.RocketPad);
			OrderFinished();
			Assert.IsTrue(Order());
			Call(silo, "StartFire");
			float paused = Yard.ProgressAt(1).Value;
			yield return new WaitForSeconds(.4f);
			Assert.AreEqual(paused, Yard.ProgressAt(1).Value);
			Assert.IsFalse(Launch());
			Call(silo, "StopFire");
			yield return new WaitForSeconds(.2f);
			Assert.Greater(Yard.ProgressAt(1).Value, paused);
			Assert.IsTrue(Launch());
		}

		[UnityTest]
		public IEnumerator ARepairPausesConstruction_AndBlocksLaunching()
		{
			Install(SiloPart.RocketPad);
			Install(SiloPart.RocketPad);
			OrderFinished();
			Assert.IsTrue(Order());
			Call(silo, "TakeDamage", 10f);
			Assert.IsTrue((bool)Call(silo, "TryRepair", game));
			float paused = Yard.ProgressAt(1).Value;
			yield return new WaitForSeconds(.4f);
			Assert.IsTrue(Get<bool>(silo, "IsUnderRepair"));
			Assert.AreEqual(paused, Yard.ProgressAt(1).Value);
			Assert.IsFalse(Launch());
		}

		[UnityTest]
		public IEnumerator AnOutageBlocksLaunching_ButNotConstruction()
		{
			Install(SiloPart.RocketPad);
			Install(SiloPart.RocketPad);
			OrderFinished();
			GameObject.Find("PowerPlant").SetActive(false);
			yield return null;
			Assert.IsTrue(Order());
			yield return new WaitForSeconds(.3f);
			Assert.Greater(Yard.ProgressAt(1).Value, 0f);
			Assert.IsFalse(Launch());
		}

		[UnityTest]
		public IEnumerator ADestroyedSiloStopsBuilding_AndTakesItsRocketsWithIt()
		{
			Install(SiloPart.RocketPad);
			Install(SiloPart.RocketPad);
			OrderFinished();
			Order();
			Call(silo, "StartFire");
			var rocket = Standing(silo, 1);
			Call(silo, "Kill");
			float left = Yard.ProgressAt(1).Value;
			yield return new WaitForSeconds(.5f);
			Assert.AreEqual(left, Yard.ProgressAt(1).Value);
			Assert.IsFalse(Launch());
			yield return new WaitForSeconds(5f);
			Assert.IsTrue(rocket == null);
		}

		[UnityTest]
		public IEnumerator EachRocketLiftsOffFromItsOwnPad_AtItsOwnSize()
		{
			Install(SiloPart.RocketPad);
			Install(SiloPart.RocketPad);
			OrderFinished();
			OrderFinished();
			for (int pad = 1; pad <= 2; pad++)
			{
				var rocket = Standing(silo, pad);
				var place = rocket.position;
				var size = rocket.lossyScale;
				Assert.IsTrue(Launch());
				Assert.IsNull(Standing(silo, pad));
				Fly(0f);
				Assert.Less(Vector2.Distance(place, rocket.position), .005f);
				Assert.AreEqual(size.x, rocket.lossyScale.x, .001f);
			}
			Assert.IsTrue(Yard.HasFreePad);
			yield return null;
		}

		[UnityTest]
		public IEnumerator SeparationSoundsOnlyWhenTheLoadIsReleased()
		{
			var sound = GameObject.Find("AudioManager").GetComponents<AudioSource>()
				.Single(source => source.clip && source.clip.name == "Separation");
			Install(SiloPart.RocketPad);
			OrderFinished();
			Assert.IsTrue(Launch());
			Fly(3.9f);
			Assert.AreEqual(0, sound.volume);
			Fly(.2f);
			Assert.Greater(sound.volume, 0);
			Assert.IsFalse(sound.loop);
			yield return null;
		}

		[UnityTest]
		public IEnumerator HappinessStartsAtRelease_AndTheRocketDisappears()
		{
			Install(SiloPart.RocketPad);
			OrderFinished();
			var rocket = Standing(silo, 1);
			Assert.IsTrue(Launch());
			Fly(3.9f);
			Assert.AreEqual(1, InSpace);
			Assert.AreEqual(0, Happiness);
			Assert.IsNull(GameObject.Find(SatelliteName));
			Fly(.2f);
			Assert.AreEqual(1, InSpace);
			Assert.AreEqual(3, Happiness);
			Assert.IsNotNull(GameObject.Find(SatelliteName));
			Fly(1f);
			yield return null;
			Assert.IsTrue(rocket == null);
		}

		[UnityTest]
		public IEnumerator TheFifthRocketWaits_UntilASatelliteIsLost()
		{
			Install(SiloPart.RocketPad);
			SendUp(3);
			OrderFinished();
			Assert.IsTrue(Launch());
			OrderFinished();
			Assert.IsFalse(Launch(), "A climbing rocket counts");
			for (int i = 0; i < 60; i++)
			{
				Fly(.1f);
				Assert.AreEqual(4, InSpace);
			}
			Assert.AreEqual(12, Happiness);
			Assert.IsFalse(Launch());
			var point = (Vector2)GameObject.Find(SatelliteName).transform.position;
			Assert.IsTrue((bool)Call(Orbit, "Intercept", point, point, .1f));
			Assert.AreEqual(9, Happiness);
			Assert.IsTrue(Launch());
			yield return null;
		}

		[UnityTest]
		public IEnumerator AMeteorDestroysAClimbingRocket_ButPassesAnEmptyOne()
		{
			Install(SiloPart.RocketPad);
			OrderFinished();
			var rocket = Standing(silo, 1);
			Launch();
			Fly(2f);
			var centre = Centre(rocket);
			Assert.IsTrue((bool)Call(Orbit, "Intercept", centre + Vector2.up, centre + Vector2.down, .1f));
			Assert.AreEqual(0, InSpace);
			Fly(4f);
			Assert.AreEqual(0, Happiness);

			OrderFinished();
			rocket = Standing(silo, 1);
			Launch();
			Fly(4.1f);
			var satellite = (Vector2)GameObject.Find(SatelliteName).transform.position;
			Assert.IsTrue((bool)Call(Orbit, "Intercept", satellite, satellite, .1f));
			Assert.IsTrue(rocket.gameObject.activeSelf);
			centre = Centre(rocket);
			Assert.IsFalse((bool)Call(Orbit, "Intercept", centre, centre, .1f));
			yield return null;
		}

		static Vector2 Centre(Transform rocket) => rocket.TransformPoint(Vector3.up * .138f);

		[UnityTest]
		public IEnumerator Orbit_FindsASpareInAFartherSilo([Values] bool outage)
		{
			Install(SiloPart.RocketPad);
			SendUp(outage ? 1 : 4);
			OrderFinished();
			Component near = null;
			yield return Build(made => near = made);
			Assert.IsTrue(InstallAt(near, SiloPart.RocketPad));
			if (outage)
				GameObject.Find("PowerPlant").SetActive(false);
			yield return null;
			float arc = PlanetHost.Active.Planet.Frame.ToCoord(near.transform.position).Arc;
			Assert.AreEqual(silo, Call(Orbit, "Nearest", arc));
		}
	}
}
#endif
