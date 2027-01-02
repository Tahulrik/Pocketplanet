#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using PocketPlanet.Planet;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class BunkerEntranceTests : TownTest
	{
		const string Entrance = "BunkerEntrance";
		const string OwnCamera = "Test camera";
		static object Network => District("Network");
		static object Entrances => District("Entrances");
		static object Emergency => District("Emergency");

		Component Bunker(float arc)
		{
			var bunker = (Component)Call(Network, "Build", arc);
			Assert.IsNotNull(bunker);
			return bunker;
		}

		static bool HasEntrance(Component bunker) => (bool)Call(Entrances, "HasEntrance", bunker);
		static int Leads(float arc) => ((ICollection)Call(Entrances, "LeadsFrom", arc)).Count;
		static object[] Stays(Component bunker) => Get<IEnumerable>(bunker, "Beds").Cast<object>().ToArray();

		Component Sheltered(Component bunker, Component entrance)
		{
			var person = People("Citizen_Civilian").First(one => !Stays(bunker).Any(stay => Get<Component>(stay, "Self") == one));
			if (Get<bool>(person, "inBuilding"))
				Call(ActionOf(person), "StopAction");
			Put(person, ArcOf(entrance));
			var visit = Make("SeekShelter", person, Entrances, Frame, entrance, bunker);
			Set(person, "CurrentAction", visit);
			Call(visit, "ExecuteAction");
			Assert.IsTrue(Get<bool>(visit, "Inside"));
			return person;
		}

		static void LookAt(Vector3 spot)
		{
			if (!Camera.main.name.Equals(OwnCamera))
				TakeOverCamera();
			Camera.main.transform.position = new Vector3(spot.x, spot.y, -15);
		}

		// The game keeps returning its own camera to the whole planet, where nobody notices who vanishes.
		static void TakeOverCamera()
		{
			Camera.main.tag = "Untagged";
			var own = new GameObject(OwnCamera) { tag = "MainCamera" }.AddComponent<Camera>();
			own.orthographic = true;
			own.orthographicSize = 1.5f;
		}

		[UnityTest]
		public IEnumerator EveryBunkerInRange_IsReached_AndANewOneCutsNoneOff()
		{
			float arc = Middle(Here);
			var far = Bunker(arc + 3.8f);
			yield return Build(Entrance, arc + 1.2f);
			Assert.IsTrue(HasEntrance(far));
			var near = Bunker(arc + 2.4f);
			Assert.IsTrue(HasEntrance(far));
			Assert.IsTrue(HasEntrance(near));
			Assert.AreEqual(0, Leads(arc - 1));
		}

		static bool SignHangs(Component entrance) => entrance.GetComponentsInChildren<Transform>(true)
			.Any(part => part.name == "Dead end sign" && part.gameObject.activeSelf);

		[UnityTest]
		public IEnumerator AnEntranceWithoutABunker_WaitsForOne()
		{
			float arc = Middle(Here) + 1.5f;
			yield return Build(Entrance, arc);
			yield return null;
			Assert.IsTrue(SignHangs(Made));
			yield return Until(() => People("Citizen_Civilian").Any(), 60);
			Call(Emergency, "Alert", 5f);
			yield return new WaitForSeconds(3);
			Assert.IsFalse(People("Citizen_Civilian").Any(one => ActionOf(one)?.GetType().Name == "SeekShelter"));
			var bunker = Bunker(arc);
			yield return null;
			yield return null;
			Assert.IsTrue(HasEntrance(bunker));
			Assert.IsFalse(SignHangs(Made));
			Call(Network, "Remove", bunker);
			yield return null;
			yield return null;
			Assert.IsTrue(SignHangs(Made));
		}

		[UnityTest]
		public IEnumerator LaunchShaftBetween_BlocksTheWay()
		{
			float arc = Middle(Here) - 3.5f;
			var bunker = Bunker(arc + 2.9f);
			Assert.AreEqual(1, Leads(arc));
			var silo = Resources.LoadAll<GameObject>("Buildings").First(one => one.GetComponent(GameType("Building_PublicService_MissileSilo")) != null);
			yield return Place(silo, arc + 1.4f);
			Assert.AreEqual(0, Leads(arc));
			Assert.IsFalse(HasEntrance(bunker));
		}

		[UnityTest]
		public IEnumerator JoinedBunkers_ShareAnEntrance_UntilTheTunnelIsSealed()
		{
			float arc = Middle(Here) - 3.5f;
			yield return Build(Entrance, arc);
			var first = Bunker(arc + 2.5f);
			var second = Bunker(arc + 4);
			Assert.IsFalse(HasEntrance(second));
			Assert.IsTrue((bool)Call(Network, "Link", first, second));
			Assert.IsTrue(HasEntrance(second));
			var tunnel = Get<IEnumerable>(Network, "Tunnels").Cast<Component>().Single();
			Call(tunnel, "Toggle");
			Assert.IsTrue(HasEntrance(first));
			Assert.IsFalse(HasEntrance(second));
		}

		[UnityTest]
		public IEnumerator BurningEntrance_LetsNobodyIn()
		{
			float arc = Middle(Here) + 1.5f;
			var bunker = Bunker(arc + 1);
			yield return Build(Entrance, arc);
			Assert.IsTrue(HasEntrance(bunker));
			Call(Made, "StartFire");
			Assert.IsFalse(HasEntrance(bunker));
			Assert.IsNotNull(Call(Entrances, "WayOut", bunker, null));
		}

		[UnityTest]
		public IEnumerator Drill_UsesTheChosenBunker_AndCanBeEnded()
		{
			float arc = Middle(Here) + 1.5f;
			var other = Bunker(arc);
			var chosen = Bunker(arc + 1.4f);
			yield return Build(Entrance, arc);
			yield return Until(() => People("Citizen_Civilian").Any(), 60);
			Call(Emergency, "CallDrill", chosen);
			yield return Until(() => Stays(chosen).Length > 0, 60);
			Assert.IsEmpty(Stays(other));
			Object.Destroy(Made.gameObject);
			yield return null;
			Call(Emergency, "AllClear");
			Assert.IsFalse(Get<bool>(Emergency, "Active"));
		}

		[UnityTest]
		public IEnumerator Drill_WithoutAnEntrance_SheltersNobody()
		{
			var bunker = Bunker(Middle(Here) + 1.5f);
			yield return Until(() => People("Citizen_Civilian").Any(), 60);
			Call(Emergency, "CallDrill", bunker);
			yield return new WaitForSeconds(2);
			Assert.IsEmpty(Stays(bunker));
		}

		[UnityTest]
		public IEnumerator Drill_FillsOverIntoJoinedBunkers()
		{
			float arc = Middle(Here) + 1.5f;
			var chosen = Bunker(arc);
			var joined = Bunker(arc + 1.4f);
			Assert.IsTrue((bool)Call(Network, "Link", chosen, joined));
			yield return Build(Entrance, arc);
			yield return Build("Building_Medium", Middle(Here) - 1.5f);
			yield return Build("Building_Medium", Middle(Here) - 3);
			yield return Until(() => People("Citizen_Civilian").Length >= 5, 90);
			Call(Emergency, "CallDrill", chosen);
			yield return Until(() => Stays(joined).Any(stay => Get<bool>(stay, "Inside")), 90);
			Assert.AreEqual(Get<int>(chosen, "Capacity"), Stays(chosen).Length);
			Assert.IsTrue(HasEntrance(joined));
		}

		[UnityTest]
		public IEnumerator RebuiltBunker_IsReachedAgain_ButItsOldDrillStaysOver()
		{
			float arc = Middle(Here) + 1.5f;
			var bunker = Bunker(arc);
			yield return Build(Entrance, arc);
			Call(Emergency, "CallDrill", bunker);
			Call(bunker, "TakeDamage", 1000f);
			Assert.IsFalse(HasEntrance(bunker));
			yield return null;
			yield return null;
			Assert.IsTrue((bool)Call(bunker, "Repair"));
			Assert.IsTrue(HasEntrance(bunker));
			Assert.IsFalse(Get<bool>(Emergency, "Active"));
		}

		[UnityTest]
		public IEnumerator EntranceLostOnTheWay_IsGivenUp()
		{
			float arc = Middle(Here) + 1.5f;
			var bunker = Bunker(arc);
			yield return Build(Entrance, arc);
			Component person = null;
			yield return Outside(arc - 3, one => person = one);
			Call(Emergency, "Alert", 60f);
			Set(Emergency, "nextScan", float.PositiveInfinity);
			Set(person, "CurrentAction", Make("SeekShelter", person, Entrances, Frame, Made, bunker));
			yield return null;
			Object.Destroy(Made.gameObject);
			yield return null;
			yield return null;
			Assert.IsEmpty(Stays(bunker));
			Assert.IsFalse(Get<bool>(person, "inBuilding"));
		}

		[UnityTest]
		public IEnumerator Trapped_StaysWhileWatched_ThenIsHome()
		{
			float arc = Middle(Here) + 1.5f;
			var bunker = Bunker(arc);
			yield return Build(Entrance, arc);
			yield return Until(() => People("Citizen_Civilian").Any(), 60);
			var person = Sheltered(bunker, Made);
			LookAt(bunker.transform.position);
			Object.Destroy(Made.gameObject);
			yield return null;
			float limit = Time.time + 4;
			while (Time.time < limit)
			{
				LookAt(bunker.transform.position);
				yield return null;
			}
			Assert.AreEqual(1, Stays(bunker).Length);
			limit = Time.time + 4;
			while (Time.time < limit && Stays(bunker).Length > 0)
			{
				LookAt(-bunker.transform.position);
				yield return null;
			}
			Assert.IsEmpty(Stays(bunker));
			Assert.IsTrue(Get<bool>(person, "inBuilding"));
			Assert.AreEqual("HomeVisit", ActionOf(person).GetType().Name);
			Assert.AreEqual(1, Get<List<GameObject>>(Home, "Inhabitants").Count(one => one == person.gameObject));
		}

		[UnityTest]
		public IEnumerator Trapped_WithoutAHome_AppearsOnTheStreetUnseen()
		{
			float arc = Middle(Here) + 1.5f;
			var bunker = Bunker(arc);
			yield return Build(Entrance, arc);
			yield return Until(() => People("Citizen_Civilian").Any(), 60);
			var person = Sheltered(bunker, Made);
			Set(person, "HomeBuilding", null);
			Object.Destroy(Made.gameObject);
			yield return null;
			float limit = Time.time + 4;
			while (Time.time < limit && Stays(bunker).Length > 0)
			{
				LookAt(-bunker.transform.position);
				yield return null;
			}
			Assert.IsEmpty(Stays(bunker));
			Assert.IsFalse(Get<bool>(person, "inBuilding"));
			Assert.AreEqual(arc, ArcOf(person), .5f);
		}

		[UnityTest]
		public IEnumerator Trapped_WalksOut_OnceANewEntranceStands()
		{
			float arc = Middle(Here) + 1.5f;
			var bunker = Bunker(arc);
			yield return Build(Entrance, arc);
			yield return Until(() => People("Citizen_Civilian").Any(), 60);
			var person = Sheltered(bunker, Made);
			LookAt(bunker.transform.position);
			Object.DestroyImmediate(Made.gameObject);
			yield return Build(Entrance, arc + 1);
			LookAt(bunker.transform.position);
			yield return Until(() => Stays(bunker).Length == 0, 3);
			Assert.IsFalse(Get<bool>(person, "inBuilding"));
			Assert.AreEqual(arc + 1, ArcOf(person), .5f);
		}
	}
}
#endif
