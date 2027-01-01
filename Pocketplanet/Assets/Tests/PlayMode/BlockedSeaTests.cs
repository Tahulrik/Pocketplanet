#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	public class BlockedSeaTests : TownTest
	{
		[UnityTest]
		public IEnumerator Stroller_TurnsAtTheShore([Values(0, 1)] int side)
		{
			Component person = null;
			float shore = Shores(Here)[side];
			yield return Outside(shore, one => person = one);
			var stroll = SetAction(person, "IdleMovement", person, 60f);
			Set(stroll, "newDirectionTime", 99f);
			Set(stroll, "direction", Enum.Parse(GameType("Citizens.Actions.WalkDirection"), side == 0 ? "Right" : "Left"));
			for (float end = Time.time + 15; Time.time < end;)
			{
				Assert.IsTrue(OnLand(person, Here));
				yield return null;
			}
			Assert.Greater(Land.Walk(ArcOf(person), shore), 1f, "They should have turned around");
		}

		[UnityTest]
		public IEnumerator Errand_WalksAroundTheLandAndNotAcrossTheSea()
		{
			var shores = Shores(Here);
			yield return Build(Shop, shores[1] - 1.5f);
			Component person = null;
			yield return Outside(shores[0], one => person = one);
			SetAction(person, "BuyFromStore", person, Made);
			yield return UntilIndoors(person);
		}

		[UnityTest]
		public IEnumerator ErrandOverseas_EndsAndTheyCarryOn()
		{
			yield return Build(Shop, Middle(There));
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			var errand = SetAction(person, "BuyFromStore", person, Made);
			yield return Until(() => ActionOf(person) != errand, 5);
			yield return Until(() => ActionOf(person) != null, 60);
			Assert.IsTrue(OnLand(person, Here));
		}

		[UnityTest]
		public IEnumerator RobberCutOff_Disappears()
		{
			yield return Build(Shop, Middle(There));
			Set(Made, "moneyAmount", 200f);
			var robber = (Component)Call(Home, "SpawnRobber");
			SetAction(robber, "RobStoreAction", robber, Made);
			yield return Until(() => robber == null, 5);
		}

		[UnityTest]
		public IEnumerator CrewCutOff_GetsBackToTheStation([Values(FireStation, Hospital, Police)] string station)
		{
			// Far enough apart that a fire crew is still on its way when it is cut off, and not hosing already.
			yield return Build(station, Middle(Here) + 1.4f);
			yield return Build(Shop, Middle(Here) - 1.4f);
			Component person = null;
			yield return Outside(Middle(Here) - 1.5f, one => person = one);
			if (station == FireStation)
				Call(Made, "StartFire");
			else if (station == Hospital)
				Call(Stats(person), "TakeDamage", 1000f);
			else
			{
				person = (Component)Call(Home, "SpawnRobber");
				yield return null;
				Hold(person);
				Set(person, "committedCrime", true);
			}
			Component crew = null;
			yield return Until(() => (crew = People("Citizen_PublicServant").FirstOrDefault()) != null, 10);
			yield return null;
			crew.transform.position = Frame.ToWorld(new PlanetCoord(Middle(There), 0));
			float limit = Time.time + 10;
			while (!OnLand(crew, Here))
			{
				Assert.IsFalse(Land.IsSea(ArcOf(crew)), "They walked across the sea");
				Assert.Less(Time.time, limit);
				yield return null;
			}
		}

		[UnityTest]
		public IEnumerator BunkerOverseas_IsGivenUp()
		{
			var network = District("Network");
			var bunker = Call(network, "Build", Middle(There));
			yield return Build("BunkerEntrance", Middle(There));
			var entrance = Made;
			Component person = null;
			yield return Outside(Middle(Here), one => person = one);
			var emergency = District("Emergency");
			Set(emergency, "rally", bunker);
			Set(emergency, "nextScan", float.PositiveInfinity);
			var visit = Make("SeekShelter", person, District("Entrances"), Frame, entrance, bunker);
			Set(person, "CurrentAction", visit);
			yield return Until(() => ActionOf(person) != visit, 5);
			Assert.IsTrue(OnLand(person, Here));
		}

		[UnityTest]
		public IEnumerator SomeoneInTheSea_ComesAshoreFirst()
		{
			Component person = null;
			yield return Outside(Shores(Here)[1] + .8f, one => person = one);
			SetAction(person, "HomeVisit", person, Home);
			yield return Until(() => OnLand(person, Here), 20);
		}

		IEnumerator UntilIndoors(Component person)
		{
			float limit = Time.time + 90;
			while (!Get<bool>(person, "inBuilding"))
			{
				Assert.IsTrue(OnLand(person, Here), "They walked into the sea");
				Assert.Less(Time.time, limit);
				yield return null;
			}
		}
	}
}
#endif
