#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace PocketPlanet.PlayTests
{
	public class BuildingArtTests : TownTest
	{
		[UnityTest]
		public IEnumerator BuildingSignsDescribeTheServiceAndSkipTemporaryVisitors()
		{
			yield return null;
			var icons = GameType("BuildingIcons");
			void Check(string prefab, string category)
			{
				var sprite = Resources.Load<Sprite>("Signs/" + category);
				Assert.NotNull(sprite, category);
				Assert.AreSame(sprite, Call(icons, "Of", Prefab(prefab)), prefab);
			}

			Check("Building_Special_ItalianRestaurant", "Shop");
			Check("Resort", "Attraction");
			Check("RobotHangar", "Hero");
			Check("Generator", "Power");
			Check("Factory", "Office");
			Check("BunkerEntrance", "Bunker");
			Check("Airport", "Airport");
			Check("Harbor", "Harbor");
			Check("SubwayStation", "Subway");
			Check("Special_Building_Missile_Silo", "Military");
			foreach (var name in new[] { "Bridge", "Building_Small_Bank", "Vault", "Bunker", "Circus", "TimeMachine" })
				Assert.IsNull(Call(icons, "Of", Prefab(name)), name);
		}

		[UnityTest]
		public IEnumerator HomesStayUnsignedAndTheShopBillboardMeetsTheRoof()
		{
			Assert.IsNull(Get<SpriteRenderer>(Home, "Facade").transform.Find("Building type"));
			yield return Build(Shop, ArcOf(Home) + 2);
			var wall = Get<SpriteRenderer>(Made, "Facade");
			var sign = wall.transform.Find("Building type").GetComponent<SpriteRenderer>();
			var goods = wall.transform.Find("Shop sign");
			Assert.AreEqual("Shop", sign.sprite.name);
			Assert.Less(sign.transform.localPosition.y, goods.localPosition.y);
			Assert.Greater(sign.transform.localPosition.y + sign.sprite.bounds.max.y * sign.transform.localScale.y,
				goods.localPosition.y);
			Assert.Less(sign.transform.localPosition.x, goods.localPosition.x);
		}

		[UnityTest]
		public IEnumerator SmallStationKeepsItsSignAndGetsWindowShuttersWhenItGrows()
		{
			yield return Build("SubwayStation", Middle(Here) - 2);
			var wall = Get<SpriteRenderer>(Made, "Facade");
			var sign = wall.transform.Find("Building type");
			var icon = Resources.Load<Sprite>("Signs/Subway");
			Assert.NotNull(icon);
			Assert.AreSame(icon, sign.GetComponent<SpriteRenderer>().sprite);
			Assert.AreEqual(sign.localScale.x, sign.localScale.y, .0001f);
			Assert.Less(sign.localPosition.y, wall.sprite.bounds.max.y);
			var mood = Made.GetComponent(GameType("Buildings.WindowMood"));
			Assert.NotNull(mood);
			var city = Get<object>(Game, "Mood");
			city.GetType().GetProperty("Fixed", Members).SetValue(city, -90);
			yield return new WaitForSeconds(2.2f);
			Assert.IsEmpty(Get<Rect[]>(mood, "windows"));
			Assert.Greater(wall.transform.Find("Window mood").GetComponent<MeshFilter>().sharedMesh.vertexCount, 0);
			Set(Game, "gamePoints", 100);
			Assert.IsTrue((bool)Call(Get<object>(Made, "Growth"), "TryGrow", Game));
			FinishWork(Made);
			yield return null;
			yield return null;
			Assert.AreSame(sign, wall.transform.Find("Building type"));
			Assert.AreSame(icon, sign.GetComponent<SpriteRenderer>().sprite);
			Assert.AreEqual(sign.localScale.x, sign.localScale.y, .0001f);
			Assert.Less(sign.localPosition.y, wall.sprite.bounds.max.y);
			Assert.AreEqual(4, Get<Rect[]>(mood, "windows").Length);
			Assert.AreEqual(4, Get<int>(mood, "closed"));
		}

		[UnityTest]
		public IEnumerator SiloOnlyChargesForAConfirmedBayAtTheQuotedPrice()
		{
			yield return Build("Special_Building_Missile_Silo", Middle(Here) + 3);
			Set(Game, "gamePoints", 100);
			Assert.IsTrue((bool)Call(GameType("CityInterior"), "Open", Made.gameObject));
			var menu = Get<object>(Get<object>(GameType("HouseInterior"), "current"), "bays");
			void Ask() => Call(menu, "Ask", Get<object>(Made, "NextBay"), "Unlock bay 2");
			Ask();
			int price = Get<int>(Made, "CoreUpgradeCost");
			Set(menu, "quote", price - 1);
			Call(menu, "Pay");
			Assert.AreEqual(100, Get<int>(Game, "gamePoints"));
			Assert.IsFalse(Get<bool>(Made, "IsUnderWork"));
			Ask();
			Call(menu, "Pay");
			Assert.AreEqual(100 - price, Get<int>(Game, "gamePoints"));
			Assert.IsTrue(Get<bool>(Made, "IsUnderWork"));
		}
	}
}
#endif
