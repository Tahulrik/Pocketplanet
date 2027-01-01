#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class HomeRoomWealthTests : TownTest
	{
		Component office;
		Component resident;

		object Rooms => Get<object>(Home, "Rooms");
		object Room => Get<IEnumerable>(Rooms, "All").Cast<object>().First();
		object Wealth => Get<object>(resident, "Wealth");
		int Level => Get<int>(Room, "Level");
		int Points => Get<int>(Game, "gamePoints");
		int Places => Get<int>(Home, "Places");

		[TearDown]
		public void NeedNoStaff() => StaffingOffDuringTests.Switch(false);

		IEnumerator GiveOfficeWork()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30, "Nobody moved in");
			resident = People("Citizen_Civilian")[0];
			yield return Build("Office", ArcOf(Home) + 1.6f);
			office = Made;
			StaffingOffDuringTests.Switch(true);
			((Behaviour)Game.GetComponent(GameType("Citizens.Jobs.LabourMarket"))).enabled = false;
			((Behaviour)Game.GetComponent(GameType("Buildings.WealthGrowth"))).enabled = false;
			Set(Game, "gamePoints", 5);
			Set(resident, "<Job>k__BackingField", null);
			Set(resident, "<LastWorkplace>k__BackingField", office);
		}

		bool Upgrade(string pick)
		{
			var type = GameType("Buildings.RoomPick");
			return (bool)Room.GetType().GetMethod("TryUpgrade", new[] { GameType("GameHandler"), type }).Invoke(Room, new[] { Game, Enum.Parse(type, pick) });
		}

		void Buy(string pick)
		{
			Assert.IsTrue(Upgrade(pick));
			Call(Room, "FinishWork");
		}

		void LookAround() => Call(Game.GetComponent(GameType("Buildings.WealthGrowth")), "Advance", 1f);

		void LoseTheJob()
		{
			Set(resident, "<LastWorkplace>k__BackingField", null);
			LookAround();
		}

		[UnityTest]
		public IEnumerator EachRoomLevelNeedsAJobOfThatLevel()
		{
			yield return GiveOfficeWork();
			Assert.IsFalse(Upgrade("Happiness"));
			Assert.AreEqual("Needs a level 2 job", Get<string>(Room, "UpgradeLock"));
			Call(office, "Grow");
			Buy("Happiness");
			Assert.IsFalse(Upgrade("Happiness"));
			Assert.AreEqual("Needs a level 3 job", Get<string>(Room, "UpgradeLock"));
			Call(office, "Grow");
			Assert.IsTrue(Upgrade("Happiness"));
		}

		[UnityTest]
		public IEnumerator EveryPickAddsToTheOneBefore()
		{
			yield return GiveOfficeWork();
			Call(office, "Grow");
			Call(office, "Grow");
			int before = Places;
			Buy("People");
			Assert.AreEqual(before + 1, Places);
			Assert.AreEqual(0, Get<int>(Room, "Bonus"));
			Buy("Happiness");
			Assert.AreEqual(before + 1, Places);
			Assert.AreEqual(2, Get<int>(Room, "Bonus"));
		}

		[UnityTest]
		public IEnumerator ALostJobTakesTheRoomsAtOnce_AndTheyHaveToBePaidAgain()
		{
			yield return GiveOfficeWork();
			Call(office, "Grow");
			Call(office, "Grow");
			int places = Places;
			Buy("People");
			Buy("Happiness");
			LookAround();
			LoseTheJob();
			Assert.AreEqual(1, Level);
			Assert.AreEqual(places, Places);
			Set(resident, "<LastWorkplace>k__BackingField", office);
			LookAround();
			Assert.AreEqual(1, Level, "It doesn't come back by itself");
			int before = Points;
			Buy("Happiness");
			Assert.AreEqual(before - 1, Points);
			Assert.AreEqual(2, Get<int>(Room, "Bonus"));
			Assert.AreEqual(places, Places);
		}

		[UnityTest]
		public IEnumerator TheEndOfAShiftChangesNothing_AndNobodyIsSentToWorkThatCostsTheirRooms()
		{
			yield return GiveOfficeWork();
			Call(office, "Grow");
			Buy("People");
			LookAround();
			Assert.AreEqual(2, Get<int>(Wealth, "Level"), "They have no shift right now");
			Assert.AreEqual(2, Get<int>(Wealth, "LeastWork"));
			Call(office, "Grow");
			Assert.AreEqual(2, Get<int>(Wealth, "LeastWork"), "The room needs no more");
		}

		[UnityTest]
		public IEnumerator RoomsFromBeforeThePicks_GetWhatSuitsThem()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30);
			int places = Places;
			foreach (var room in Get<IEnumerable>(Rooms, "All"))
				Call(room, "RaiseTo", 3);
			Assert.AreEqual(places + 2, Places, "The bedroom has more people");
			Assert.AreEqual(4, Get<int>(Get<IEnumerable>(Rooms, "All").Cast<object>().ElementAt(2), "Bonus"), "The living room makes happier");
		}

		[UnityTest]
		public IEnumerator WorkThatIsNoLongerAllowed_IsPaidBack()
		{
			yield return GiveOfficeWork();
			Call(office, "Grow");
			int before = Points;
			Assert.IsTrue(Upgrade("People"));
			Assert.AreEqual(before - 1, Points);
			LookAround();
			LoseTheJob();
			Assert.IsFalse(Get<bool>(Room, "IsUnderConstruction"));
			Assert.AreEqual(1, Level);
			Assert.AreEqual(before, Points);
		}
	}
}
#endif
