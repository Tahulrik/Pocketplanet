#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class HomeRoomWealthTests : TownTest
	{
		object Room => Get<IEnumerable>(Get<object>(Home, "Rooms"), "All").Cast<object>().First();
		object Wealth => Get<object>(Home, "Wealth");
		int Level => Get<int>(Room, "Level");
		int Points => Get<int>(Game, "gamePoints");
		bool Upgrade() => (bool)Call(Room, "TryUpgrade", Game);

		void Prepare()
		{
			((Behaviour)Game.GetComponent(GameType("Buildings.WealthGrowth"))).enabled = false;
			Set(Game, "gamePoints", 5);
		}

		void GetPoorer()
		{
			Call(Wealth, "Lower");
			for (int second = 0; second < 31; second++)
				Call(Game.GetComponent(GameType("Buildings.WealthGrowth")), "Advance", 1f);
		}

		[UnityTest]
		public IEnumerator EachRoomLevelNeedsRicherPeople()
		{
			Prepare();
			Call(Wealth, "Set", 19f);
			Assert.IsFalse(Upgrade());
			Assert.AreEqual("Needs Comfortable", Get<string>(Room, "UpgradeLock"));
			Call(Wealth, "Set", 20f);
			Assert.IsTrue(Upgrade());
			Call(Room, "FinishWork");
			Assert.IsFalse(Upgrade());
			Assert.AreEqual("Needs Wealthy", Get<string>(Room, "UpgradeLock"));
			Call(Wealth, "Set", 60f);
			Assert.IsTrue(Upgrade());
			yield break;
		}

		[UnityTest]
		public IEnumerator PeopleWhoGetPoorer_LoseOneRoomLevelAtATime()
		{
			Prepare();
			Call(Room, "RaiseTo", 3);
			Call(Wealth, "Set", 90f);
			GetPoorer();
			Assert.AreEqual(2, Level);
			GetPoorer();
			Assert.AreEqual(1, Level);
			yield break;
		}

		[UnityTest]
		public IEnumerator RoomsFromBeforeTheRule_StayUntilWealthFalls()
		{
			Prepare();
			Call(Room, "RaiseTo", 3);
			Call(Game.GetComponent(GameType("Buildings.WealthGrowth")), "Advance", 5f);
			Assert.AreEqual(3, Level);
			GetPoorer();
			Assert.AreEqual(1, Level);
			yield break;
		}

		[UnityTest]
		public IEnumerator WorkThatIsNoLongerAffordable_IsPaidBack()
		{
			Prepare();
			Set(Game, "gamePoints", 30);
			Call(Wealth, "Set", 30f);
			int before = Points;
			Assert.IsTrue(Upgrade());
			Assert.AreEqual(before - 1, Points);
			GetPoorer();
			Assert.IsFalse(Get<bool>(Room, "IsUnderConstruction"));
			Assert.AreEqual(1, Level);
			Assert.AreEqual(before, Points);
			yield break;
		}
	}
}
#endif
