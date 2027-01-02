#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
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

		void LoseTheJob() => Set(resident, "<LastWorkplace>k__BackingField", null);

		object Mood => Get<object>(resident, "mood");

		IEnumerator WaitForTrouble(string trouble) =>
			Until(() => Get<object>(Mood, "HomeTrouble").ToString() == trouble, 5, $"Not {trouble}");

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
		public IEnumerator ALostJobLeavesTheRooms_AndMakesThemUnhappyUntilItIsFixed()
		{
			yield return GiveOfficeWork();
			Call(office, "Grow");
			Buy("People");
			int places = Places;
			yield return WaitForTrouble("None");
			LoseTheJob();
			yield return WaitForTrouble("JobTooLow");
			Assert.AreEqual(2, Level);
			Assert.AreEqual(places, Places);
			Call(Mood, "LoseBuffs");
			Call(Mood, "MoveIntoNewHome");
			Assert.AreEqual(40, Get<int>(Mood, "HomeCost"), "Nothing else takes it away");
			Set(resident, "<LastWorkplace>k__BackingField", office);
			yield return WaitForTrouble("None");
			Assert.AreEqual(0, Get<int>(Mood, "HomeCost"));
		}

		[UnityTest]
		public IEnumerator WhoeverCannotComeBackToTheirPost_HasLostTheJob()
		{
			yield return GiveOfficeWork();
			Call(office, "Grow");
			Buy("People");
			Call(Game.GetComponent(GameType("Citizens.Jobs.LabourMarket")), "FindPosts");
			yield return WaitForTrouble("None");
			foreach (var post in Get<IEnumerable>(Get<object>(office, "Staff"), "Posts"))
				Call(post, "SetRule", Enum.Parse(GameType("Citizens.Jobs.SlotRule"), "Closed"));
			yield return WaitForTrouble("JobTooLow");
			Assert.AreEqual(0, Get<int>(Wealth, "LeastWork"), "They take any work");
		}

		[UnityTest]
		public IEnumerator TheLastWorkerOfAShop_OnlyLeavesForAPlaceWithoutAnybody()
		{
			yield return GiveOfficeWork();
			yield return PlaceHome(ArcOf(Home) - 1.6f);
			yield return Until(() => People("Citizen_Civilian").Any(person => person != resident), 30, "Nobody moved in");
			yield return Build(Shop, ArcOf(Home) + 3f);
			var market = Game.GetComponent(GameType("Citizens.Jobs.LabourMarket"));
			Call(market, "FindPosts");
			object shopPost = FirstPost(Made), officePost = FirstPost(office);
			Call(shopPost, "Hire", resident);
			Assert.IsFalse((bool)Call(market, "WouldCloseForExtraHand", shopPost, officePost));
			Call(officePost, "Hire", People("Citizen_Civilian").First(person => person != resident));
			Assert.IsTrue((bool)Call(market, "WouldCloseForExtraHand", shopPost, officePost));
		}

		static object FirstPost(Component place) => Get<IEnumerable>(Get<object>(place, "Staff"), "Posts").Cast<object>().First();

		[UnityTest]
		public IEnumerator ABetterJobThanTheHomeIsFine()
		{
			yield return GiveOfficeWork();
			Call(office, "Grow");
			Call(office, "Grow");
			yield return new WaitForSeconds(1.5f);
			yield return WaitForTrouble("None");
			Assert.AreEqual(1, Level);
		}

		[UnityTest]
		public IEnumerator TheEndOfAShiftChangesNothing_AndNobodyIsSentToWorkBelowTheirHome()
		{
			yield return GiveOfficeWork();
			Call(office, "Grow");
			Buy("People");
			Assert.AreEqual(2, Get<int>(Wealth, "Level"), "They have no shift right now");
			Assert.AreEqual(2, Get<int>(Wealth, "LeastWork"));
			Call(office, "Grow");
			Assert.AreEqual(2, Get<int>(Wealth, "LeastWork"), "The room needs no more");
		}

		[UnityTest]
		public IEnumerator WhoeverIsBelowTheirHome_GetsWorkOfItsLevel_BeforeALowEmergencyStation()
		{
			yield return GiveOfficeWork();
			Call(office, "Grow");
			Buy("People");
			LoseTheJob();
			yield return Build(FireStation, ArcOf(Home) - 2);
			var market = Game.GetComponent(GameType("Citizens.Jobs.LabourMarket"));
			Call(market, "FindPosts");
			Call(market, "FindSeekers");
			Assert.IsTrue((bool)Call(market, "Hire"));
			Assert.AreSame(office, Get<Component>(resident, "LastWorkplace"));
		}

		[UnityTest]
		public IEnumerator WhoeverIsBelowTheirHome_GetsWorkOfItsLevelFirst()
		{
			yield return GiveOfficeWork();
			Call(office, "Grow");
			Buy("People");
			LoseTheJob();
			var market = Game.GetComponent(GameType("Citizens.Jobs.LabourMarket"));
			Call(market, "FindPosts");
			Call(market, "FindSeekers");
			Assert.IsTrue((bool)Call(market, "Hire"));
			Assert.AreSame(office, Get<Component>(resident, "LastWorkplace"));
		}

		[UnityTest]
		public IEnumerator WhoeverLostABetterHome_IsVeryUnhappy_UntilTheyHaveOneLikeIt()
		{
			yield return GiveOfficeWork();
			Call(office, "Grow");
			Buy("Happiness");
			yield return PlaceHome(ArcOf(Home) - 1.6f);
			var other = Made;
			foreach (var body in Get<List<GameObject>>(other, "Inhabitants").ToArray())
				UnityEngine.Object.Destroy(body);
			yield return null;
			Get<List<GameObject>>(Home, "Inhabitants").Remove(resident.gameObject);
			GameType("Buildings.Rehousing").GetMethod("Displace", Members).Invoke(null, new object[] { resident });
			Assert.AreSame(other, Get<Component>(resident, "HomeBuilding"));
			yield return WaitForTrouble("HadBetterHome");
			Assert.AreEqual(40, Get<int>(Mood, "HomeCost"));
			Call(Get<IEnumerable>(Get<object>(other, "Rooms"), "All").Cast<object>().First(), "RaiseTo", 2);
			yield return WaitForTrouble("None");
		}

		[UnityTest]
		public IEnumerator RoomsFromBeforeThePicks_GetWhatSuitsThem()
		{
			yield return Until(() => People("Citizen_Civilian").Length > 0, 30);
			Call(Rooms, "GrowTo", 4);
			int places = Places;
			foreach (var room in Get<IEnumerable>(Rooms, "All"))
				Call(room, "RaiseTo", 3);
			Assert.AreEqual(places + 2, Places, "The bedroom has more people");
			Assert.AreEqual(4, Get<int>(Get<IEnumerable>(Rooms, "All").Cast<object>().ElementAt(2), "Bonus"), "The living room makes happier");
		}


	}
}
#endif
