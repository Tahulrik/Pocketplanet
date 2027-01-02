#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace PocketPlanet.PlayTests
{
	/// <summary>Looking inside a building that is still being built.</summary>
	public class SitePlanTests : TownTest
	{
		static bool IsOpen => Get<bool>(GameType("HouseInterior"), "IsOpen");

		[UnityTest]
		public IEnumerator ASiteShowsItsRoomsAndTheTimeLeft_AndClosesWhenItIsDone()
		{
			int buildings = Object.FindObjectsByType(GameType("Buildings.Building")).Length;
			Assert.IsTrue((bool)Call(Get<object>(Game, "ConstructionHandler"), "TryBuildAtRandom", Get<GameObject[]>(Game, "SmallHouses")[0]));
			var site = (Component)Object.FindAnyObjectByType(GameType("Buildings.Building_ConstructionSite"));
			yield return null;
			Set(site, "BuildingProgress", 50f);
			Assert.AreEqual(10f, Get<float>(site, "SecondsLeft"), .5f);
			Time.timeScale = 0;
			Assert.IsTrue((bool)Call(GameType("CityInterior"), "Open", site.gameObject));
			for (float end = Time.unscaledTime + 1; Time.unscaledTime < end;)
				yield return null;
			Assert.IsTrue(IsOpen);
			Assert.AreEqual(buildings, Object.FindObjectsByType(GameType("Buildings.Building")).Length, "The plan is not a building of the city");
			var interior = Object.FindAnyObjectByType(GameType("HouseInterior"));
			var rooms = Get<IEnumerable>(Get<object>(Get<object>(interior, "plan"), "Building"), "InteriorRooms").Cast<object>().ToArray();
			Assert.AreEqual(2, rooms.Length);
			Assert.AreEqual(1, rooms.Count(room => Get<bool>(room, "IsUnderConstruction")), "Half of it is done");
			Time.timeScale = 1;
			Set(site, "BuildingProgress", 100f);
			yield return Until(() => !IsOpen, 5);
		}
	}
}
#endif
