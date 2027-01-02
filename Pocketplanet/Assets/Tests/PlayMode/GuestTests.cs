#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class GuestTests : TownTest
	{
		const string Buyer = "Tronald Dump";
		const string Ninja = "Ninja_01";

		Component box;

		static object Visitors => GameType("CityGuests").GetProperty("Current", Members).GetValue(null);
		static int Rewinds => Get<int>(Visitors, "Rewinds");
		static Component[] Artists => People("Citizen_Guest").Where(guest => guest.name.StartsWith("Circus_")).ToArray();
		static int Felt(Component person) => Get<int>(Get<object>(person, "mood"), "Happiness");
		static Component Traveler => People("Citizen_Guest").FirstOrDefault(guest => Get<bool>(Get<object>(guest, "Profile"), "TurnsBackTime"));

		IEnumerator BringTraveler()
		{
			yield return Build("TimeMachine", Middle(Here) + 2f);
			box = Made;
			yield return null;
			yield return null;
		}

		Component Bring(string key)
		{
			object profile = Call(GameType("GuestProfile"), "Of", key);
			var guest = (Component)Call(GameType("Citizens.Citizen_Guest"), "Create", key, profile, box);
			Call(guest, "BeginStay");
			return guest;
		}

		static void Destroy(Component building) => Call(building, "TakeDamage", Get<float>(building, "MaxHealth") * 20f);

		[UnityTest]
		public IEnumerator TheTravelerComesWithTheBox_AndNeedsNoSupply()
		{
			yield return BringTraveler();
			Assert.IsNotNull(Traveler);
			Assert.IsEmpty((ICollection)Call(GameType("Buildings.BuildingNeeds"), "Of", box));
		}

		[UnityTest]
		public IEnumerator OneDestroyedBuildingStandsAgain_NotTwo()
		{
			yield return BringTraveler();
			Destroy(Home);
			yield return null;
			Assert.IsTrue(Home != null);
			Assert.AreEqual(Get<float>(Home, "MaxHealth"), Get<float>(Home, "Health"));
			Assert.AreEqual(0, Rewinds);
			Destroy(Home);
			yield return Until(() => Home == null, 30);
		}

		[UnityTest]
		public IEnumerator SendingTheBoxAway_TakesTheTravelerAndTheRewindAlong()
		{
			yield return BringTraveler();
			Assert.AreEqual(1, Rewinds);
			Call(box, "SendAway");
			Call(box, "SendAway");
			yield return null;
			Assert.IsNull(Traveler);
			Assert.AreEqual(0, Rewinds);
			yield return Until(() => box == null, 10);
		}

		[UnityTest]
		public IEnumerator AShopHeBuysLosesALevelAWhileLater_AndIsAbandonedAfterTheLast()
		{
			yield return BringTraveler();
			yield return Build("Building_Normal_Store_Donut", ArcOf(Home) + 2f);
			var shop = Made;
			foreach (string type in new[] { "Market", "Supermarket" })
			{
				var next = Call(GameType("Buildings.ShopType"), "Named", type);
				Call(Get<object>(shop, "past"), "Add", next);
				Call(shop, "ChangeTo", next);
			}
			foreach (int level in new[] { 2, 1, 0 })
			{
				Call(Bring(Buyer), "See", shop);
				yield return null;
				Assert.AreEqual(level + 1, ShopLevel(shop), "It takes a while");
				Set(Get<object>(shop, "Sale"), "untilDecline", .01f);
				yield return new WaitForSeconds(.2f);
				Assert.AreEqual(level == 0, Get<bool>(shop, "IsAbandoned"));
				if (level > 0)
					Assert.AreEqual(level, ShopLevel(shop));
			}
		}

		[UnityTest]
		public IEnumerator BuyingAShopIsAnnouncedOnce_WithHowHeDidIt()
		{
			yield return BringTraveler();
			yield return Build("Building_Normal_Store_Donut", ArcOf(Home) + 2f);
			var buyer = Bring(Buyer);
			Call(buyer, "Buy", Made);
			Call(buyer, "Buy", Made);
			yield return null;
			Assert.AreEqual(1, Object.FindObjectsByType<UnityEngine.UI.Text>().Count(text =>
				text.text == "The Greatest business president used \"The state of the art of the deal\""));
		}

		static int ShopLevel(Component shop) => Get<int>(Get<object>(shop, "Type"), "Level");

		[UnityTest]
		public IEnumerator TheNinjaTeleportsToACrime_AndStopsIt()
		{
			yield return BringTraveler();
			var ninja = Bring(Ninja);
			yield return null;
			var robber = (Component)Call(Home, "SpawnRobber");
			yield return null;
			Put(robber, ArcOf(Home) - 2f);
			Set(robber, "committedCrime", true);
			yield return new WaitForSeconds(1.2f);
			Assert.Less(Vector2.Distance(ninja.transform.position, robber.transform.position), 1f);
			yield return Until(() => robber == null, 5);
		}

		[UnityTest]
		public IEnumerator AnAttractionLengthensTheStayOnce()
		{
			yield return BringTraveler();
			yield return Build("Casino", Middle(Here) - 3f);
			var traveler = Traveler;
			float before = Get<float>(traveler, "SecondsLeft");
			Call(traveler, "Enjoy", Made);
			Call(traveler, "Enjoy", Made);
			Assert.AreEqual(before + 90f, Get<float>(traveler, "SecondsLeft"), .1f);
			Assert.AreEqual(2, Rewinds);
		}

		[UnityTest]
		public IEnumerator BenefitsEndWithTheStay_AlsoForSomebodyWhoIsFollowed()
		{
			yield return BringTraveler();
			var architect = Bring("Guest_Archie");
			Call(Get<object>(Game, "CameraController"), "Follow", architect.transform);
			LeaveIn(architect, .01f);
			yield return new WaitForSeconds(2);
			Assert.IsTrue(architect != null);
			Assert.AreEqual(25, PriceOfLevelTwo);
		}

		[UnityTest]
		public IEnumerator TheBoxWaitsForATravelerWhoIsStillOut()
		{
			yield return BringTraveler();
			var traveler = Traveler;
			Call(Get<object>(Game, "CameraController"), "Follow", traveler.transform);
			box.transform.position = -box.transform.position;
			LeaveIn(traveler, .01f);
			yield return new WaitForSeconds(2);
			Assert.IsTrue(traveler != null && box != null);
		}

		[UnityTest]
		public IEnumerator MeetingSomebodyChangesTheirHappinessOnce_AndItStaysAfterTheVisit()
		{
			yield return BringTraveler();
			Component person = null;
			yield return Outside(ArcOf(Home) + 1f, one => person = one);
			((Behaviour)Get<object>(person, "mood")).enabled = false;
			var singer = Bring("Guest_Stella");
			int before = Felt(person);
			Call(singer, "Meet", person);
			Call(singer, "Meet", person);
			Assert.AreEqual(before + 6, Felt(person));
			LeaveIn(singer, .01f);
			yield return null;
			yield return null;
			Assert.AreEqual(before + 6, Felt(person));
		}

		[UnityTest]
		public IEnumerator AnArtistLeavesAfterTheLastMeeting_AndTheCircusWaitsForAllOfThem()
		{
			yield return Build("Circus", Middle(Here) - 3f);
			var circus = Made;
			yield return Until(() => Artists.Length == 6, 5, "The artists did not come");
			var artist = Artists[0];
			Assert.AreSame(circus, Get<object>(artist, "Home"));
			Set(Get<object>(artist, "Stay"), "<Meetings>k__BackingField", 7);
			Component person = null;
			yield return Outside(ArcOf(Home) + 1f, one => person = one);
			Assert.IsTrue(Get<bool>(artist, "IsStaying"));
			Call(artist, "Meet", person);
			Assert.IsFalse(Get<bool>(artist, "IsStaying"));
			Set(circus, "secondsLeft", .01f);
			yield return Until(() => circus == null || Artists.Length == 0, 120);
			Assert.IsEmpty(Artists, "The circus left without them");
		}

		[UnityTest]
		public IEnumerator ABuildingTheRoyalsVisitGetsWealthier_OncePerPresent()
		{
			yield return BringTraveler();
			var king = Bring("Guest_Pingu");
			Bring("Guest_Kanguu");
			Assert.AreEqual(1, Get<int>(Get<object>(king, "Stay"), "Presents"));
			Call(king, "See", Home);
			Assert.AreEqual(0, Get<int>(Get<object>(king, "Stay"), "Presents"));
			Assert.IsTrue(Get<bool>(Get<object>(Home, "Wealth"), "IsRising"));
		}

		[UnityTest]
		public IEnumerator TheArchitectMakesUpgradesCheaper_UntilTheStayIsOver()
		{
			yield return BringTraveler();
			Assert.AreEqual(25, PriceOfLevelTwo);
			var architect = Bring("Guest_Archie");
			Assert.AreEqual(20, PriceOfLevelTwo);
			LeaveIn(architect, .01f);
			yield return null;
			yield return null;
			Assert.AreEqual(25, PriceOfLevelTwo);
		}

		[UnityTest]
		public IEnumerator AnExplainedPlanCallsOffOneAttack_AndNothingElse()
		{
			yield return BringTraveler();
			Bring("Guest_Baroness");
			Assert.AreNotEqual(CalledOff, Play("None"));
			Assert.AreEqual(CalledOff, Play("Meteor"));
			Assert.AreEqual(0, Get<int>(Visitors, "FoiledAttacks"));
		}

		[UnityTest]
		public IEnumerator EachHomeGivesPointsOnce()
		{
			yield return BringTraveler();
			NoPoints();
			var gamer = Bring("Guest_PlayerOne");
			Call(gamer, "FindPoints", Home);
			Call(gamer, "FindPoints", Home);
			Assert.AreEqual(1, Get<int>(Game, "gamePoints"));
		}

		[UnityTest]
		public IEnumerator SomebodyOfTheOldTeamGivesPointsNowAndThen()
		{
			yield return BringTraveler();
			NoPoints();
			var maker = Bring("Special_Charector_Kim");
			Assert.AreEqual(0, Get<int>(Game, "gamePoints"));
			LeaveIn(maker, 180.01f);
			yield return new WaitForSeconds(1);
			Assert.AreEqual(1, Get<int>(Game, "gamePoints"));
		}

		[UnityTest]
		public IEnumerator APairSharesOneStay_AndCountsEachSightOnce()
		{
			yield return BringTraveler();
			yield return Build("Casino", Middle(Here) - 3f);
			var king = Bring("Guest_Pingu");
			var queen = Bring("Guest_Kanguu");
			float before = Get<float>(king, "SecondsLeft");
			Call(king, "Enjoy", Made);
			Call(queen, "Enjoy", Made);
			Assert.AreEqual(before + 90f, Get<float>(king, "SecondsLeft"), .1f);
			Assert.AreEqual(Get<float>(king, "SecondsLeft"), Get<float>(queen, "SecondsLeft"));
			Assert.AreNotEqual(Get<float>(king, "SecondsLeft"), Get<float>(Traveler, "SecondsLeft"));
			LeaveIn(king, .01f);
			yield return null;
			yield return null;
			Assert.IsFalse(Get<bool>(queen, "IsStaying"));
		}

		[UnityTest]
		public IEnumerator AnAttractionIsClosedUntilSomebodyWorksThere()
		{
			yield return Build("Casino", Middle(Here) - 3f);
			Assert.IsTrue(Get<bool>(Made, "TakesVisitors"));
			Set(Made, "attendedUntil", 0f);
			StaffingOffDuringTests.Switch(true);
			try
			{
				Assert.IsFalse(Get<bool>(Made, "TakesVisitors"));
				Assert.AreEqual(1, Get<int>(Made, "Posts"));
			}
			finally
			{
				StaffingOffDuringTests.Switch(false);
			}
		}

		[UnityTest]
		public IEnumerator TheCircusMovesOn_OnlyWhenItsTimeIsUpAndNobodyIsLooking()
		{
			yield return Build("Circus", Middle(Here) - 3f);
			var circus = Made;
			Assert.IsTrue(Get<bool>(circus, "TakesVisitors"));
			Call(Get<object>(Game, "CameraController"), "Follow", circus.transform);
			yield return new WaitForSeconds(2);
			Set(circus, "secondsLeft", .01f);
			yield return new WaitForSeconds(1);
			Assert.IsTrue(circus != null);
			Assert.IsFalse(Get<bool>(circus, "TakesVisitors"));
			Call(Get<object>(Game, "CameraController"), "Follow", Home.transform);
			circus.transform.position = -circus.transform.position;
			// It waits for its artists, and those in view would not go.
			foreach (var artist in Artists)
				artist.transform.position = circus.transform.position;
			yield return Until(() => circus == null, 5);
		}

		const string CalledOff = "Attack called off";
		static int PriceOfLevelTwo => (int)Call(GameType("Buildings.LevelRules"), "PriceOf", 2);
		object Play(string happening) =>
			Call(GameType("BankEventHandler"), "Play", System.Enum.Parse(GameType("BudgetEvent"), happening), Game);

		static void LeaveIn(Component guest, float seconds) => Set(Get<object>(guest, "Stay"), "<SecondsLeft>k__BackingField", seconds);
		void NoPoints() => Set(Game, "gamePoints", 0);
	}
}
#endif
